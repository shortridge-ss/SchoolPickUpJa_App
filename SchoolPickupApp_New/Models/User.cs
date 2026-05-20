using SQLite;

namespace SchoolPickupApp_New.Models
{
    [Table("User")]
    public class User
    {
        [PrimaryKey]
        public string Email { get; set; } = string.Empty;
        
        public string Id { get; set; } = string.Empty;
        public string FullName { get; set; } = string.Empty;
        public string Phone { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
        public string UserType { get; set; } = "Parent";
        public bool IsLoggedIn { get; set; }
    }
}

