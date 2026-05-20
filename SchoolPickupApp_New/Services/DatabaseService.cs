using SQLite;
using SchoolPickupApp_New.Models;

namespace SchoolPickupApp_New.Services;

public class DatabaseService
{
    private SQLiteAsyncConnection _database = null!;
    private static DatabaseService _instance = null!;
    private static readonly object _lock = new object();
    
    private DatabaseService() { }
    
    public static DatabaseService Instance
    {
        get
        {
            if (_instance == null)
            {
                lock (_lock)
                {
                    if (_instance == null)
                        _instance = new DatabaseService();
                }
            }
            return _instance;
        }
    }
    
    private async Task Init()
    {
        if (_database != null) return;
        
        var dbPath = Path.Combine(FileSystem.AppDataDirectory, "schoolpickup.db3");
        _database = new SQLiteAsyncConnection(dbPath);
        
        // Create tables with proper primary keys
        await _database.CreateTableAsync<User>();
        await _database.CreateTableAsync<Child>();
        await _database.CreateTableAsync<Trip>();
    }
    
    // ========== AUTHENTICATION METHODS ==========
    
    public async Task<User?> LoginAsync(string email, string password)
    {
        await Init();
        var user = await _database.Table<User>().Where(u => u.Email == email && u.Password == password).FirstOrDefaultAsync();
        if (user != null)
        {
            // Logout all users first
            var allUsers = await _database.Table<User>().ToListAsync();
            foreach (var u in allUsers)
            {
                u.IsLoggedIn = false;
                await _database.UpdateAsync(u);
            }
            user.IsLoggedIn = true;
            await _database.UpdateAsync(user);
        }
        return user;
    }
    
    public async Task<User?> RegisterAsync(string email, string fullName, string password, string phone = "")
    {
        await Init();
        var existing = await _database.Table<User>().Where(u => u.Email == email).FirstOrDefaultAsync();
        if (existing != null) return null;
        
        var user = new User
        {
            Email = email,  // Email is the Primary Key
            FullName = fullName,
            Password = password,
            Phone = phone,
            IsLoggedIn = true
        };
        await _database.InsertAsync(user);
        return user;
    }
    
    public async Task<User?> GetCurrentUserAsync()
    {
        await Init();
        return await _database.Table<User>().Where(u => u.IsLoggedIn).FirstOrDefaultAsync();
    }
    
    public async Task<bool> IsLoggedInAsync()
    {
        await Init();
        var user = await GetCurrentUserAsync();
        return user != null;
    }
    
    public async Task LogoutAsync()
    {
        await Init();
        var user = await GetCurrentUserAsync();
        if (user != null)
        {
            user.IsLoggedIn = false;
            await _database.UpdateAsync(user);
        }
    }
    
    public async Task<User?> GetUserByEmailAsync(string email)
    {
        await Init();
        return await _database.Table<User>().Where(u => u.Email == email).FirstOrDefaultAsync();
    }
    
    // ========== CHILD METHODS ==========
    
    public async Task<List<Child>> GetChildrenAsync()
    {
        await Init();
        var user = await GetCurrentUserAsync();
        if (user == null) return new List<Child>();
        return await _database.Table<Child>().Where(c => c.ParentEmail == user.Email).ToListAsync();
    }
    
    public async Task SaveChildAsync(Child child)
    {
        await Init();
        if (string.IsNullOrEmpty(child.Id)) child.Id = Guid.NewGuid().ToString();
        var user = await GetCurrentUserAsync();
        if (user != null) child.ParentEmail = user.Email;
        await _database.InsertOrReplaceAsync(child);
    }
    
    public async Task DeleteChildAsync(string childId)
    {
        await Init();
        await _database.DeleteAsync<Child>(childId);
    }
    
    // ========== TRIP METHODS ==========
    
    public async Task<List<Trip>> GetTripsAsync()
    {
        await Init();
        var user = await GetCurrentUserAsync();
        if (user == null) return new List<Trip>();
        return await _database.Table<Trip>().Where(t => t.ParentEmail == user.Email).ToListAsync();
    }
    
    public async Task SaveTripAsync(Trip trip)
    {
        await Init();
        if (string.IsNullOrEmpty(trip.Id)) trip.Id = Guid.NewGuid().ToString();
        var user = await GetCurrentUserAsync();
        if (user != null) trip.ParentEmail = user.Email;
        await _database.InsertAsync(trip);
    }
    
    public async Task UpdateTripStatusAsync(string tripId, string status)
    {
        await Init();
        var trip = await _database.Table<Trip>().Where(t => t.Id == tripId).FirstOrDefaultAsync();
        if (trip != null)
        {
            trip.Status = status;
            await _database.UpdateAsync(trip);
        }
    }
    
    public async Task DeleteTripAsync(string tripId)
    {
        await Init();
        await _database.DeleteAsync<Trip>(tripId);
    }
    
    public async Task<List<Trip>> GetUpcomingTripsAsync()
    {
        var trips = await GetTripsAsync();
        return trips.Where(t => t.Status != "Completed" && t.Status != "Cancelled")
                    .OrderBy(t => t.PickupTime).ToList();
    }
    
    public async Task<List<Trip>> GetTripHistoryAsync()
    {
        var trips = await GetTripsAsync();
        return trips.Where(t => t.Status == "Completed" || t.Status == "Cancelled")
                    .OrderByDescending(t => t.PickupTime).ToList();
    }
}


