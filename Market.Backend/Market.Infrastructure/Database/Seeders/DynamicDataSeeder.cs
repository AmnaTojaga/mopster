namespace Market.Infrastructure.Database.Seeders;

/// <summary>
/// Demo data for Development and Testing. It runs at application startup, after the migrations,
/// and is never used in Production (see DatabaseInitializer).
/// </summary>
public static class DynamicDataSeeder
{
    public static async Task SeedAsync(DatabaseContext context)
    {
        await SeedUsersAsync(context);
    }

    /// <summary>
    /// Creates demo users when the database has no users yet.
    /// </summary>
    private static async Task SeedUsersAsync(DatabaseContext context)
    {
        if (await context.Users.AnyAsync())
            return;

        context.Users.AddRange(
            CreateUser("Admin", "Market", "admin@market.local", "Admin123!", "Maršala Tita 1", "Sarajevo", isAdmin: true),
            CreateUser("Manager", "Market", "manager@market.local", "Manager123!", "Ferhadija 12", "Sarajevo", isManager: true),
            CreateUser("Employee", "Market", "employee@market.local", "Employee123!", "Kralja Tvrtka 5", "Zenica", isEmployee: true),

            // Short credentials for Swagger and tests
            CreateUser("Swagger", "Demo", "string", "string", "Zmaja od Bosne 8", "Sarajevo", isEmployee: true),
            CreateUser("Test", "User", "test", "test123", "Titova 3", "Tuzla", isEmployee: true),

            // Clients (no role flag)
            CreateUser("Nina", "Bijedić", "nina.bijedic@email.com", "Customer123!", "Bulevar Meše Selimovića 15", "Sarajevo"),
            CreateUser("Iris", "Memić", "iris.memic@email.com", "Customer123!", "Kneza Domagoja 22", "Mostar"),
            CreateUser("Azra", "Smajić", "azra.smajic@email.com", "Customer123!", "Trg slobode 4", "Tuzla"));

        await context.SaveChangesAsync();
    }

    private static MarketUserEntity CreateUser(
        string firstname,
        string lastname,
        string email,
        string password,
        string address,
        string city,
        bool isAdmin = false,
        bool isManager = false,
        bool isEmployee = false)
    {
        var hasher = new PasswordHasher<MarketUserEntity>();

        return new MarketUserEntity
        {
            Firstname = firstname,
            Lastname = lastname,
            Email = email,
            PasswordHash = hasher.HashPassword(null!, password),
            Address = address,
            City = city,
            IsAdmin = isAdmin,
            IsManager = isManager,
            IsEmployee = isEmployee,
            IsEnabled = true
        };
    }
}