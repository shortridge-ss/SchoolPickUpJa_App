using SchoolPickupApp_New.Models;

namespace SchoolPickupApp_New.Services;

public static class DataService
{
    private static DatabaseService _db => DatabaseService.Instance;
    
    // Auth methods
    public static Task<User?> LoginAsync(string email, string password) => _db.LoginAsync(email, password);
    public static Task<User?> RegisterAsync(string email, string fullName, string password, string phone = "") => _db.RegisterAsync(email, fullName, password, phone);
    public static Task<User?> GetCurrentUserAsync() => _db.GetCurrentUserAsync();
    public static Task<bool> IsLoggedInAsync() => _db.IsLoggedInAsync();
    public static Task LogoutAsync() => _db.LogoutAsync();
    public static Task<User?> GetUserByEmailAsync(string email) => _db.GetUserByEmailAsync(email);
    
    // Child methods
    public static Task<List<Child>> GetChildrenAsync() => _db.GetChildrenAsync();
    public static Task SaveChildAsync(Child child) => _db.SaveChildAsync(child);
    public static Task DeleteChildAsync(string childId) => _db.DeleteChildAsync(childId);
    
    // Trip methods
    public static Task<List<Trip>> GetTripsAsync() => _db.GetTripsAsync();
    public static Task SaveTripAsync(Trip trip) => _db.SaveTripAsync(trip);
    public static Task UpdateTripStatusAsync(string tripId, string status) => _db.UpdateTripStatusAsync(tripId, status);
    public static Task DeleteTripAsync(string tripId) => _db.DeleteTripAsync(tripId);
    public static Task<List<Trip>> GetUpcomingTripsAsync() => _db.GetUpcomingTripsAsync();
    public static Task<List<Trip>> GetTripHistoryAsync() => _db.GetTripHistoryAsync();
}

