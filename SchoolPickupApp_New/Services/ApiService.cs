using System.Text.Json;

namespace SchoolPickupApp_New.Services;

public class ApiService
{
    private readonly HttpClient _httpClient = new();
    
    public async Task<DriverInfo?> GetDriverLocationAsync(string tripId)
    {
        try
        {
            // Simulate API call - in production, call your actual driver tracking API
            await Task.Delay(500);
            
            return new DriverInfo
            {
                DriverName = "John Driver",
                VehicleModel = "Toyota Camry",
                LicensePlate = "ABC-1234",
                Rating = 4.8,
                MinutesAway = new Random().Next(2, 15),
                Status = "En route",
                Latitude = 18.1096 + (new Random().NextDouble() * 0.1),
                Longitude = -77.2975 + (new Random().NextDouble() * 0.1)
            };
        }
        catch
        {
            return null;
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
    public double Latitude { get; set; }
    public double Longitude { get; set; }
}

