using SQLite;

namespace CetContact.Models;

[Table("PhoneEntry")]
public class PhoneEntry
{
    [PrimaryKey, AutoIncrement]
    public int Id { get; set; }

    [Indexed]
    public int ContactId { get; set; }

    [MaxLength(20)]
    public string Number { get; set; } = "";
}