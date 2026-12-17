using SQLite;

namespace CourtFinder;

/// <summary>
/// קבועי תצורה למסד הנתונים SQLite
/// </summary>
public static class Constants
{
    // שם קובץ מסד הנתונים
    public const string DatabaseFilename = "CourtFinder.db3";

    // דגלי פתיחה: קריאה וכתיבה, יצירת הקובץ אם אינו קיים, ותמיכה בריבוי תהליכונים
    public const SQLiteOpenFlags Flags =
        SQLiteOpenFlags.ReadWrite |
        SQLiteOpenFlags.Create |
        SQLiteOpenFlags.SharedCache;

    // הנתיב המלא לקובץ, בתיקייה הפרטית של האפליקציה במכשיר
    public static string DatabasePath =>
        Path.Combine(FileSystem.AppDataDirectory, DatabaseFilename);
}
