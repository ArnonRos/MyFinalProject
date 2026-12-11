-- ============================================================
-- CourtFinder - סקריפט ליצירת טבלאות מסד הנתונים (SQLite)
-- הטבלאות תואמות למחלקות בתיקיית Models:
-- User, Court, CourtPrice, Favorite
-- ============================================================

-- טבלת משתמשים (User.cs)
-- Role: 'Admin' למנהל, 'Customer' למשתמש רשום. אורח לא נשמר בטבלה.
CREATE TABLE IF NOT EXISTS Users (
    Id        INTEGER PRIMARY KEY AUTOINCREMENT,
    Username  TEXT NOT NULL UNIQUE,
    Password  TEXT NOT NULL,
    Email     TEXT NOT NULL,
    FirstName TEXT,
    LastName  TEXT,
    Phone     TEXT,
    Role      TEXT NOT NULL DEFAULT 'Customer'
);

-- טבלת מגרשים (Court.cs)
CREATE TABLE IF NOT EXISTS Courts (
    Id           INTEGER PRIMARY KEY AUTOINCREMENT,
    Name         TEXT NOT NULL,
    Sport        TEXT NOT NULL,
    City         TEXT NOT NULL,
    Address      TEXT,
    SurfaceType  TEXT,
    OpeningHours TEXT
);

-- טבלת מחירים (CourtPrice.cs)
-- לכל מגרש יכולים להיות כמה מחירים, אחד בכל אפליקציית הזמנות
CREATE TABLE IF NOT EXISTS CourtPrices (
    Id           INTEGER PRIMARY KEY AUTOINCREMENT,
    CourtId      INTEGER NOT NULL,
    Source       TEXT NOT NULL,
    PricePerHour INTEGER NOT NULL,
    BookingUrl   TEXT,
    FOREIGN KEY (CourtId) REFERENCES Courts(Id)
);

-- טבלת מועדפים (Favorite.cs)
CREATE TABLE IF NOT EXISTS Favorites (
    Id      INTEGER PRIMARY KEY AUTOINCREMENT,
    UserId  INTEGER NOT NULL,
    CourtId INTEGER NOT NULL,
    FOREIGN KEY (UserId)  REFERENCES Users(Id),
    FOREIGN KEY (CourtId) REFERENCES Courts(Id)
);

-- אינדקסים לחיפוש מהיר (התואמים ל-[Indexed] במחלקות)
CREATE INDEX IF NOT EXISTS idx_courts_sport       ON Courts(Sport);
CREATE INDEX IF NOT EXISTS idx_courts_city        ON Courts(City);
CREATE INDEX IF NOT EXISTS idx_courtprices_court  ON CourtPrices(CourtId);
CREATE INDEX IF NOT EXISTS idx_favorites_user     ON Favorites(UserId);
CREATE INDEX IF NOT EXISTS idx_favorites_court    ON Favorites(CourtId);
