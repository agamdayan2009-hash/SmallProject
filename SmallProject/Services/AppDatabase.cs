using SQLite;
using SmallProject.Models;

namespace SmallProject.Services;

public class AppDatabase
{
    private SQLiteAsyncConnection? _db;
    private Task? _initTask;
    public User? CurrentUser { get; set; }

    private Task InitAsync() => _initTask ??= CreateAsync();

    private async Task CreateAsync()
    {
        var dbPath = Path.Combine(FileSystem.AppDataDirectory, "smallproject.db3");
        _db = new SQLiteAsyncConnection(dbPath);

        await _db.CreateTableAsync<User>();
        await _db.CreateTableAsync<Category>();
        await _db.CreateTableAsync<HelpRequest>();

        if (await _db.Table<Category>().CountAsync() == 0)
        {
            await _db.InsertAllAsync(new[]
            {
                new Category { Name = "אוכל חם", Description = "ארוחות חמות ומנות מוכנות" },
                new Category { Name = "עזרה למשפחות מילואים", Description = "סיוע יומיומי, קניות ובייביסיטר" },
                new Category { Name = "עזרה לניצולי שואה", Description = "ביקור, ליווי והבאת תרופות" }
            });
        }

        if (await _db.Table<User>().CountAsync() == 0)
        {
            await _db.InsertAsync(new User
            {
                FullName = "מנהל מערכת",
                Email = "admin@smallproject.org",
                Password = "123",
                Role = "Admin",
                IsLocked = false
            });

            var today = DateTime.Today;
            await _db.InsertAllAsync(new[]
            {
                new HelpRequest
                {
                    Category = "אוכל חם",
                    Title = "חלוקת ארוחות חמות",
                    Notes = "איסוף ממרכז הקהילה",
                    ScheduledDate = today,
                    CreatorUserId = 1,
                    CreatorName = "מנהל מערכת",
                    Status = "פתוח"
                },
                new HelpRequest
                {
                    Category = "עזרה למשפחות מילואים",
                    Title = "עזרה בקניות לשבת",
                    Notes = "רשימת מצרכים קצרה",
                    ScheduledDate = today.AddDays(1),
                    CreatorUserId = 1,
                    CreatorName = "מנהל מערכת",
                    Status = "פתוח"
                },
                new HelpRequest
                {
                    Category = "עזרה לניצולי שואה",
                    Title = "ביקור והבאת תרופות",
                    Notes = "תיאום מראש",
                    ScheduledDate = today.AddDays(2),
                    CreatorUserId = 1,
                    CreatorName = "מנהל מערכת",
                    Status = "פתוח"
                }
            });
        }
    }

    public async Task<(bool Ok, string Error)> RegisterAsync(User user)
    {
        await InitAsync();
        var normalizedEmail = user.Email.Trim().ToLower();

        var existing = await _db!.Table<User>()
            .Where(u => u.Email == normalizedEmail)
            .FirstOrDefaultAsync();

        if (existing != null)
            return (false, "כתובת האימייל כבר קיימת במערכת.");

        user.Email = normalizedEmail;
        await _db.InsertAsync(user);
        return (true, string.Empty);
    }

    public async Task<User?> LoginAsync(string email, string password)
    {
        await InitAsync();
        var normalizedEmail = email.Trim().ToLower();
        return await _db!.Table<User>()
            .Where(u => u.Email == normalizedEmail && u.Password == password)
            .FirstOrDefaultAsync();
    }

    public async Task<List<User>> GetUsersAsync()
    {
        await InitAsync();
        return await _db!.Table<User>().OrderBy(u => u.Id).ToListAsync();
    }

    public async Task UpdateUserAsync(User user)
    {
        await InitAsync();
        await _db!.UpdateAsync(user);
    }

    public async Task DeleteUserAsync(User user)
    {
        await InitAsync();
        await _db!.DeleteAsync(user);
    }

    public async Task<List<Category>> GetCategoriesAsync()
    {
        await InitAsync();
        return await _db!.Table<Category>().OrderBy(c => c.Id).ToListAsync();
    }

    public async Task<List<HelpRequest>> GetRequestsByDateAsync(DateTime date)
    {
        await InitAsync();
        var start = date.Date;
        var end = start.AddDays(1);
        return await _db!.Table<HelpRequest>()
            .Where(r => r.ScheduledDate >= start && r.ScheduledDate < end)
            .OrderByDescending(r => r.Id)
            .ToListAsync();
    }

    public async Task<HashSet<DateTime>> GetDatesWithRequestsInMonthAsync(DateTime month)
    {
        await InitAsync();
        var start = new DateTime(month.Year, month.Month, 1);
        var end = start.AddMonths(1);
        var rows = await _db!.Table<HelpRequest>()
            .Where(r => r.ScheduledDate >= start && r.ScheduledDate < end)
            .ToListAsync();

        return rows.Select(r => r.ScheduledDate.Date).ToHashSet();
    }

    public async Task AddRequestAsync(HelpRequest request)
    {
        await InitAsync();
        request.ScheduledDate = request.ScheduledDate.Date;
        await _db!.InsertAsync(request);
    }

    public async Task UpdateRequestAsync(HelpRequest request)
    {
        await InitAsync();
        await _db!.UpdateAsync(request);
    }

    public async Task DeleteRequestAsync(HelpRequest request)
    {
        await InitAsync();
        await _db!.DeleteAsync(request);
    }
}
//