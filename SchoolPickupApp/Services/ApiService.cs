using System.Text.Json;

namespace SchoolPickupApp.Services;

public class ApiService
{
    private readonly HttpClient _httpClient = new();
    
    public async Task<DriverInfo?> GetDriverLocationAsync(string tripId)
    {
        try
        {
            // Simulate API call delay
            await Task.Delay(500);
            
            // Random driver data for demo
            var drivers = new[]
            {
                new DriverInfo { DriverName = "John Brown", VehicleModel = "Toyota Camry", LicensePlate = "ABC-1234", Rating = 4.9, MinutesAway = 3, Status = "En route" },
                new DriverInfo { DriverName = "Sarah Wilson", VehicleModel = "Honda Civic", LicensePlate = "DEF-5678", Rating = 4.8, MinutesAway = 5, Status = "Arriving soon" },
                new DriverInfo { DriverName = "Michael Clarke", VehicleModel = "Nissan X-Trail", LicensePlate = "GHI-9012", Rating = 5.0, MinutesAway = 2, Status = "Nearby" },
                new DriverInfo { DriverName = "Lisa Thompson", VehicleModel = "Hyundai Elantra", LicensePlate = "JKL-3456", Rating = 4.7, MinutesAway = 7, Status = "On the way" }
            };
            
            var random = new Random();
            return drivers[random.Next(drivers.Length)];
        }
        catch
        {
            return null;
        }
    }
    
    public async Task<bool> SendLocationToCloudAsync(double latitude, double longitude, string childName)
    {
        try
        {
            await Task.Delay(300);
            return true;
        }
        catch
        {
            return false;
        }
    }
}

public class DriverInfo
{
    public string DriverName { get; set; } = "";
    public string VehicleModel { get; set; } = "";
    public string LicensePlate { get; set; } = "";
    public double Rating { get; set; }
    public int MinutesAway { get; set; }
    public string Status { get; set; } = "";
}
