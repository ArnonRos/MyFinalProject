using Models;

namespace Services;

/// <summary>
/// חוזה שירות בסיס הנתונים: מגדיר מה האפליקציה יכולה לעשות עם הנתונים
/// </summary>
public interface IDatabaseService
{
    // אתחול
    Task InitializeAsync();

    // משתמשים
    Task<User?> GetUserAsync(string username);
    Task<bool> RegisterUserAsync(User user);
    Task<User?> ValidateUserAsync(string username, string password);
    Task<bool> DoesUserExistAsync(string username);

    // מגרשים
    Task<List<Court>> GetCourtsAsync();
    Task<Court?> GetCourtByIdAsync(int id);
    Task<int> SaveCourtAsync(Court court);
    Task<int> DeleteCourtAsync(Court court);

    // מחירים
    Task<List<CourtPrice>> GetPricesByCourtAsync(int courtId);
    Task<int> SavePriceAsync(CourtPrice price);
    Task<int> DeletePriceAsync(CourtPrice price);

    // חיפוש והשוואת מחירים (מגרש + מחיר, עם סינון ומיון)
    Task<List<CourtPriceDisplay>> GetCourtPriceDisplaysAsync(CourtFilterCriteria? criteria = null);

    // מועדפים
    Task<List<Court>> GetFavoriteCourtsAsync(int userId);
    Task<int> AddFavoriteAsync(int userId, int courtId);
    Task<int> RemoveFavoriteAsync(int userId, int courtId);

    // נתונים למסך הניהול
    Task<AdminStats> GetAdminStatsAsync();
}
