using SQLite;
using Models;
using CourtFinder;

namespace Services;

/// <summary>
/// מימוש שירות בסיס הנתונים באמצעות SQLite
/// </summary>
public class SQLiteDatabaseService : IDatabaseService
{
    private SQLiteAsyncConnection? _connection;
    private readonly string _databasePath;
    private readonly SQLiteOpenFlags _flags;

    public SQLiteDatabaseService() : this(Constants.DatabasePath, Constants.Flags)
    {
    }

    public SQLiteDatabaseService(string databasePath, SQLiteOpenFlags flags = Constants.Flags)
    {
        _databasePath = databasePath;
        _flags = flags;
    }

    /// <summary>
    /// אתחול בפנייה הראשונה: יוצר את החיבור והטבלאות, ומכניס נתוני פתיחה אם המסד ריק
    /// </summary>
    public async Task InitializeAsync()
    {
        if (_connection != null)
            return;

        _connection = new SQLiteAsyncConnection(_databasePath, _flags);

        // יצירת הטבלאות לפי המודלים (אם הטבלה קיימת, היא לא נמחקת)
        await _connection.CreateTableAsync<User>();
        await _connection.CreateTableAsync<Court>();
        await _connection.CreateTableAsync<CourtPrice>();
        await _connection.CreateTableAsync<Favorite>();

        await SeedInitialDataAsync();
    }

    private async Task SeedInitialDataAsync()
    {
        if (_connection == null) return;

        // משתמש מנהל ראשוני
        int usersCount = await _connection.Table<User>().CountAsync();
        if (usersCount == 0)
        {
            await _connection.InsertAsync(new User
            {
                Username = "admin",
                Password = "123",
                Email = "admin@courtfinder.com",
                Role = "Admin"
            });
        }

        // מגרשים ומחירים לדוגמה
        int courtsCount = await _connection.Table<Court>().CountAsync();
        if (courtsCount == 0)
        {
            var court1 = new Court { Name = "מגרש כדורגל קטן", Sport = "כדורגל", City = "רעננה", Address = "רחוב הדוגמה 5", SurfaceType = "דשא סינתטי", OpeningHours = "08:00 - 23:00" };
            var court2 = new Court { Name = "מגרש כדורגל סינתטי", Sport = "כדורגל", City = "כפר סבא", Address = "רחוב הספורט 12", SurfaceType = "דשא סינתטי", OpeningHours = "08:00 - 23:00" };
            var court3 = new Court { Name = "מגרש כדורסל פתוח", Sport = "כדורסל", City = "הוד השרון", Address = "שדרות הנוער 3", SurfaceType = "אספלט", OpeningHours = "07:00 - 22:00" };
            var court4 = new Court { Name = "מגרש פאדל", Sport = "פאדל", City = "הרצליה", Address = "רחוב המשחק 8", SurfaceType = "דשא סינתטי", OpeningHours = "09:00 - 23:00" };

            await _connection.InsertAsync(court1);
            await _connection.InsertAsync(court2);
            await _connection.InsertAsync(court3);
            await _connection.InsertAsync(court4);

            // אחרי ההוספה ל-Id של כל מגרש כבר יש ערך, ואפשר לקשר אליו את המחירים
            await _connection.InsertAsync(new CourtPrice { CourtId = court1.Id, Source = "GoPlay", PricePerHour = 220 });
            await _connection.InsertAsync(new CourtPrice { CourtId = court1.Id, Source = "LAZUZ", PricePerHour = 240 });
            await _connection.InsertAsync(new CourtPrice { CourtId = court2.Id, Source = "LAZUZ", PricePerHour = 200 });
            await _connection.InsertAsync(new CourtPrice { CourtId = court3.Id, Source = "Matchpointer", PricePerHour = 120 });
            await _connection.InsertAsync(new CourtPrice { CourtId = court4.Id, Source = "GoPlay", PricePerHour = 160 });
            await _connection.InsertAsync(new CourtPrice { CourtId = court4.Id, Source = "Matchpointer", PricePerHour = 175 });
        }
    }

    #region הרשאות

    // זורק שגיאה אם המשתמש המחובר אינו מנהל
    private static void CheckAdmin()
    {
        if (!AppSession.IsAdmin)
            throw new UnauthorizedAccessException("הפעולה מותרת למנהל בלבד");
    }

    // זורק שגיאה אם אורח או משתמש אחר מנסים לגשת לנתונים של המשתמש
    private static void CheckCurrentUser(int userId)
    {
        if (AppSession.CurrentUser == null || AppSession.CurrentUser.Id != userId)
            throw new UnauthorizedAccessException("אין הרשאה לבצע את הפעולה");
    }

    #endregion

    #region משתמשים

    public async Task<User?> GetUserAsync(string username)
    {
        CheckAdmin();
        await InitializeAsync();
        return await _connection!.Table<User>()
                                 .Where(u => u.Username.ToLower() == username.ToLower())
                                 .FirstOrDefaultAsync();
    }

    public async Task<AuthResult> ValidateUserAsync(string username, string password)
    {
        await InitializeAsync();

        // מחפש שורה שבה גם שם המשתמש וגם הסיסמה תואמים
        var user = await _connection!.Table<User>()
                                     .Where(u => u.Username.ToLower() == username.ToLower()
                                              && u.Password == password)
                                     .FirstOrDefaultAsync();

        if (user == null)
            return new AuthResult { ErrorMessage = "שם משתמש או סיסמה שגויים" };

        if (user.IsBlocked)
            return new AuthResult { ErrorMessage = "החשבון חסום, יש לפנות למנהל המערכת" };

        return new AuthResult { IsSuccess = true, AuthenticatedUser = user };
    }

    public async Task<bool> DoesUserExistAsync(string username)
    {
        await InitializeAsync();

        int count = await _connection!.Table<User>()
                                      .Where(u => u.Username.ToLower() == username.ToLower())
                                      .CountAsync();
        return count > 0;
    }

    public async Task<bool> RegisterUserAsync(User user)
    {
        await InitializeAsync();

        // בדיקה מקדימה כדי לא להיכשל בגלל האילוץ [Unique]
        bool exists = await DoesUserExistAsync(user.Username);
        if (exists)
            return false;

        // בהרשמה תמיד נוצר משתמש רגיל, אי אפשר להירשם כמנהל
        user.Role = "Customer";
        user.IsBlocked = false;

        int result = await _connection!.InsertAsync(user);
        return result > 0;
    }

    public async Task<bool> UpdateUserDetailsAsync(User user)
    {
        CheckCurrentUser(user.Id);
        await InitializeAsync();

        // בודקים שאף משתמש אחר לא משתמש כבר בשם החדש
        string username = user.Username.ToLower();
        var sameName = await _connection!.Table<User>()
                                         .Where(u => u.Username.ToLower() == username)
                                         .FirstOrDefaultAsync();
        if (sameName != null && sameName.Id != user.Id)
            return false;

        var savedUser = await _connection.FindAsync<User>(user.Id);
        if (savedUser == null)
            return false;

        // מעדכנים רק פרטים אישיים. התפקיד, החסימה והסיסמה נשארים כמו שהיו
        savedUser.Username = user.Username;
        savedUser.Email = user.Email;
        savedUser.FirstName = user.FirstName;
        savedUser.LastName = user.LastName;
        savedUser.Phone = user.Phone;

        return await _connection.UpdateAsync(savedUser) > 0;
    }

    public async Task<bool> ChangePasswordAsync(int userId, string currentPassword, string newPassword)
    {
        CheckCurrentUser(userId);
        await InitializeAsync();

        var savedUser = await _connection!.FindAsync<User>(userId);
        if (savedUser == null || savedUser.Password != currentPassword)
            return false;

        savedUser.Password = newPassword;
        return await _connection.UpdateAsync(savedUser) > 0;
    }

    #endregion

    #region ניהול משתמשים

    public async Task<List<User>> GetAllUsersAsync()
    {
        CheckAdmin();
        await InitializeAsync();
        return await _connection!.Table<User>().OrderBy(u => u.Username).ToListAsync();
    }

    public async Task<int> SetUserBlockedAsync(User user, bool isBlocked)
    {
        CheckAdmin();
        await InitializeAsync();

        // מנהל לא יכול לחסום את עצמו
        if (user.Id == AppSession.CurrentUser!.Id)
            return 0;

        user.IsBlocked = isBlocked;
        return await _connection!.UpdateAsync(user);
    }

    public async Task<int> SetUserRoleAsync(User user, string role)
    {
        CheckAdmin();
        await InitializeAsync();

        // מנהל לא יכול להסיר לעצמו את ההרשאה, וכך תמיד נשאר לפחות מנהל אחד
        if (user.Id == AppSession.CurrentUser!.Id)
            return 0;

        user.Role = role;
        return await _connection!.UpdateAsync(user);
    }

    public async Task<int> DeleteUserAsync(User user)
    {
        CheckAdmin();
        await InitializeAsync();

        if (user.Id == AppSession.CurrentUser!.Id)
            return 0;

        // קודם מוחקים את המועדפים של המשתמש
        await _connection!.Table<Favorite>().Where(f => f.UserId == user.Id).DeleteAsync();

        return await _connection.DeleteAsync(user);
    }

    #endregion

    #region מגרשים

    public async Task<List<Court>> GetCourtsAsync()
    {
        await InitializeAsync();
        return await _connection!.Table<Court>().OrderBy(c => c.Name).ToListAsync();
    }

    public async Task<Court?> GetCourtByIdAsync(int id)
    {
        await InitializeAsync();
        return await _connection!.Table<Court>()
                                 .Where(c => c.Id == id)
                                 .FirstOrDefaultAsync();
    }

    public async Task<int> SaveCourtAsync(Court court)
    {
        CheckAdmin();
        await InitializeAsync();
        if (court.Id != 0)
            return await _connection!.UpdateAsync(court);
        else
            return await _connection!.InsertAsync(court);
    }

    public async Task<int> DeleteCourtAsync(Court court)
    {
        CheckAdmin();
        await InitializeAsync();

        // קודם מוחקים את המחירים והמועדפים של המגרש, ואז את המגרש עצמו
        await _connection!.Table<CourtPrice>().Where(p => p.CourtId == court.Id).DeleteAsync();
        await _connection.Table<Favorite>().Where(f => f.CourtId == court.Id).DeleteAsync();

        return await _connection.DeleteAsync(court);
    }

    #endregion

    #region מחירים

    public async Task<List<CourtPrice>> GetPricesByCourtAsync(int courtId)
    {
        await InitializeAsync();
        return await _connection!.Table<CourtPrice>()
                                 .Where(p => p.CourtId == courtId)
                                 .OrderBy(p => p.PricePerHour)
                                 .ToListAsync();
    }

    public async Task<int> SavePriceAsync(CourtPrice price)
    {
        CheckAdmin();
        await InitializeAsync();
        if (price.Id != 0)
            return await _connection!.UpdateAsync(price);
        else
            return await _connection!.InsertAsync(price);
    }

    public async Task<int> DeletePriceAsync(CourtPrice price)
    {
        CheckAdmin();
        await InitializeAsync();
        return await _connection!.DeleteAsync(price);
    }

    #endregion

    #region חיפוש והשוואת מחירים

    public async Task<List<CourtPriceDisplay>> GetCourtPriceDisplaysAsync(CourtFilterCriteria? criteria = null)
    {
        await InitializeAsync();

        criteria ??= new CourtFilterCriteria();

        // חיבור בין טבלת המגרשים לטבלת המחירים
        var sql = new System.Text.StringBuilder(
            "SELECT c.Id AS CourtId, c.Name AS Name, c.Sport AS Sport, c.City AS City, " +
            "p.Source AS Source, p.PricePerHour AS Price " +
            "FROM Courts c JOIN CourtPrices p ON p.CourtId = c.Id WHERE 1 = 1");

        var parameters = new List<object>();

        if (!string.IsNullOrWhiteSpace(criteria.Sport))
        {
            sql.Append(" AND c.Sport = ?");
            parameters.Add(criteria.Sport);
        }

        if (!string.IsNullOrWhiteSpace(criteria.Location))
        {
            // מילוט תווים מיוחדים כדי שיחשבו כתווים רגילים בחיפוש
            string escaped = criteria.Location.Trim()
                .Replace("/", "//")
                .Replace("%", "/%")
                .Replace("_", "/_");

            sql.Append(" AND c.City LIKE ? ESCAPE '/'");
            parameters.Add($"%{escaped}%");
        }

        if (criteria.MaxPrice.HasValue)
        {
            sql.Append(" AND p.PricePerHour <= ?");
            parameters.Add(criteria.MaxPrice.Value);
        }

        string orderBy = criteria.SortBy switch
        {
            CourtSortOption.MostExpensiveFirst => " ORDER BY p.PricePerHour DESC",
            CourtSortOption.ByName => " ORDER BY c.Name COLLATE NOCASE ASC, p.PricePerHour ASC",
            CourtSortOption.ByCity => " ORDER BY c.City COLLATE NOCASE ASC, p.PricePerHour ASC",
            _ => " ORDER BY p.PricePerHour ASC"
        };
        sql.Append(orderBy);

        return await _connection!.QueryAsync<CourtPriceDisplay>(sql.ToString(), parameters.ToArray());
    }

    #endregion

    #region מועדפים

    public async Task<List<Court>> GetFavoriteCourtsAsync(int userId)
    {
        CheckCurrentUser(userId);
        await InitializeAsync();
        return await _connection!.QueryAsync<Court>(
            "SELECT c.* FROM Courts c JOIN Favorites f ON f.CourtId = c.Id WHERE f.UserId = ?", userId);
    }

    public async Task<int> AddFavoriteAsync(int userId, int courtId)
    {
        CheckCurrentUser(userId);
        await InitializeAsync();

        int exists = await _connection!.Table<Favorite>()
                                       .Where(f => f.UserId == userId && f.CourtId == courtId)
                                       .CountAsync();
        if (exists > 0)
            return 0;

        return await _connection.InsertAsync(new Favorite { UserId = userId, CourtId = courtId });
    }

    public async Task<int> RemoveFavoriteAsync(int userId, int courtId)
    {
        CheckCurrentUser(userId);
        await InitializeAsync();
        return await _connection!.Table<Favorite>()
                                 .Where(f => f.UserId == userId && f.CourtId == courtId)
                                 .DeleteAsync();
    }

    #endregion

    #region נתונים למסך הניהול

    public async Task<AdminStats> GetAdminStatsAsync()
    {
        CheckAdmin();
        await InitializeAsync();

        int users = await _connection!.Table<User>().CountAsync();
        int courts = await _connection.Table<Court>().CountAsync();
        int prices = await _connection.Table<CourtPrice>().CountAsync();
        double average = await _connection.ExecuteScalarAsync<double>(
            "SELECT COALESCE(AVG(PricePerHour), 0) FROM CourtPrices");

        return new AdminStats
        {
            TotalUsers = users,
            TotalCourts = courts,
            TotalPrices = prices,
            AveragePrice = average
        };
    }

    #endregion
}
