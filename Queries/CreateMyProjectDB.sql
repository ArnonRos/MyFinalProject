-- ============================================================
-- CourtFinder - סקריפט ליצירת טבלאות מסד הנתונים (SQLite)
-- הטבלאות תואמות למחלקות בתיקיית Models:
-- User, Court, CourtPrice, Favorite
-- ============================================================

-- טבלת משתמשים (User.cs)
-- Role: 'Admin' למנהל, 'Customer' למשתמש רשום. אורח לא נשמר בטבלה.
-- IsBlocked: 1 אם המנהל חסם את המשתמש, אחרת 0
CREATE TABLE Users (
    Id           INTEGER PRIMARY KEY,
    Username     TEXT NOT NULL UNIQUE,
    Password     TEXT NOT NULL,
    Email        TEXT NOT NULL,
    FirstName    TEXT,
    LastName     TEXT,
    Phone        TEXT,
    Role         TEXT NOT NULL DEFAULT 'Customer',
    IsBlocked    INTEGER DEFAULT 0
);

-- טבלת מגרשים (Court.cs)
CREATE TABLE Courts (
    Id           INTEGER PRIMARY KEY,
    Name         TEXT NOT NULL,
    Sport        TEXT NOT NULL,
    City         TEXT NOT NULL,
    Address      TEXT,
    SurfaceType  TEXT,
    OpeningHours TEXT
);

-- טבלת מחירים (CourtPrice.cs)
-- לכל מגרש יכולים להיות כמה מחירים, אחד בכל אפליקציית הזמנות
CREATE TABLE CourtPrices (
    Id           INTEGER PRIMARY KEY,
    CourtId      INTEGER NOT NULL,
    Source       TEXT NOT NULL,
    PricePerHour INTEGER NOT NULL,
    BookingUrl   TEXT,
    FOREIGN KEY (CourtId) REFERENCES Courts(Id)
);

-- טבלת מועדפים (Favorite.cs)
CREATE TABLE Favorites (
    Id           INTEGER PRIMARY KEY,
    UserId       INTEGER NOT NULL,
    CourtId      INTEGER NOT NULL,
    FOREIGN KEY (UserId)  REFERENCES Users(Id),
    FOREIGN KEY (CourtId) REFERENCES Courts(Id)
);

-- אינדקסים לחיפוש מהיר (התואמים ל-[Indexed] במחלקות)
CREATE INDEX idx_courts_sport      ON Courts(Sport);
CREATE INDEX idx_courts_city       ON Courts(City);
CREATE INDEX idx_courtprices_court ON CourtPrices(CourtId);
CREATE INDEX idx_favorites_user    ON Favorites(UserId);
CREATE INDEX idx_favorites_court   ON Favorites(CourtId);
