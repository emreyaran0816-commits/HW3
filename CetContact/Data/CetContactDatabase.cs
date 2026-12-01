using System.Diagnostics;
using CetContact.Models;
using SQLite;

namespace CetContact.Data;

public class CetContactDatabase
{
    private SQLiteConnection? _db;

    // Opens the database the first time it is needed.
    private SQLiteConnection GetConnection()
    {
        if (_db != null) return _db;

        SQLiteConnection? connection = null;
        try
        {
            var path = Path.Combine(FileSystem.AppDataDirectory, "contacts.db3");
            connection = new SQLiteConnection(path);
            connection.CreateTable<PhoneContact>();
            connection.CreateTable<PhoneEntry>();
            _db = connection;
            return connection;
        }
        catch (Exception ex)
        {
            connection?.Dispose();
            throw CreateError("The database could not be opened.", ex);
        }
    }

    public List<PhoneContact> GetAll()
    {
        try
        {
            var db = GetConnection();
            var contacts = db.Table<PhoneContact>().OrderBy(p => p.Name).ToList();
            var phones = db.Table<PhoneEntry>().ToList().ToLookup(p => p.ContactId);

            foreach (var contact in contacts)
                contact.Phones = phones[contact.Id].ToList();

            return contacts;
        }
        catch (Exception ex)
        {
            throw CreateError("Contacts could not be loaded.", ex);
        }
    }

    public void AddContact(PhoneContact contact)
    {
        try
        {
            var db = GetConnection();
            db.RunInTransaction(() =>
            {
                db.Insert(contact); // contact.Id is set here
                InsertPhones(db, contact);
            });
        }
        catch (Exception ex)
        {
            throw CreateError("The contact could not be added.", ex);
        }
    }

    public void Update(PhoneContact contact)
    {
        try
        {
            var db = GetConnection();
            db.RunInTransaction(() =>
            {
                db.Update(contact);
                DeletePhones(db, contact.Id);
                InsertPhones(db, contact);
            });
        }
        catch (Exception ex)
        {
            throw CreateError("The contact could not be updated.", ex);
        }
    }

    public void Delete(int id)
    {
        try
        {
            var db = GetConnection();
            db.RunInTransaction(() =>
            {
                DeletePhones(db, id);
                db.Delete<PhoneContact>(id);
            });
        }
        catch (Exception ex)
        {
            throw CreateError("The contact could not be deleted.", ex);
        }
    }

    // The two helpers below run inside the try-catch blocks above.
    private static void InsertPhones(SQLiteConnection db, PhoneContact contact)
    {
        foreach (var phone in contact.Phones)
            db.Insert(new PhoneEntry { ContactId = contact.Id, Number = phone.Number });
    }

    private static void DeletePhones(SQLiteConnection db, int contactId)
    {
        db.Execute("DELETE FROM PhoneEntry WHERE ContactId = ?", contactId);
    }

    private static InvalidOperationException CreateError(string message, Exception ex)
    {
        Debug.WriteLine($"{message} {ex}");
        return new InvalidOperationException(message, ex);
    }
}