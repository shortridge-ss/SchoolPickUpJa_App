using SQLite;

namespace SchoolPickupApp_New.Models
{
    [Table("Trip")]
    public class Trip
    {
        [PrimaryKey]
        public string Id { get; set; } = Guid.NewGuid().ToString();
        
        public string ChildId { get; set; } = string.Empty;
        public string ChildName { get; set; } = string.Empty;
        public string ParentEmail { get; set; } = string.Empty;
        public DateTime PickupTime { get; set; }
        public string PickupLocation { get; set; } = string.Empty;
        public string DropoffLocation { get; set; } = string.Empty;
        public string Status { get; set; } = "Pending";
        public decimal Fare { get; set; }
        public string Notes { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; } = DateTime.Now;
    }
}

