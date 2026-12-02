PRAGMA foreign_keys = ON;
CREATE TABLE IF NOT EXISTS Librarians (Id INTEGER PRIMARY KEY AUTOINCREMENT, Name TEXT NOT NULL, Email TEXT NOT NULL, PasswordHash TEXT NOT NULL);
CREATE UNIQUE INDEX IF NOT EXISTS IX_Librarians_Email ON Librarians(Email);
CREATE TABLE IF NOT EXISTS Books (Id INTEGER PRIMARY KEY AUTOINCREMENT, Title TEXT NOT NULL, Author TEXT NOT NULL, Status TEXT NOT NULL, LibrarianId INTEGER NULL REFERENCES Librarians(Id));
CREATE INDEX IF NOT EXISTS IX_Books_LibrarianId ON Books(LibrarianId);
CREATE TABLE IF NOT EXISTS BorrowRequests (Id INTEGER PRIMARY KEY AUTOINCREMENT, LibrarianId INTEGER NOT NULL REFERENCES Librarians(Id) ON DELETE CASCADE, BookId INTEGER NOT NULL REFERENCES Books(Id) ON DELETE CASCADE, RequestDate TEXT NOT NULL, Status TEXT NOT NULL);
CREATE INDEX IF NOT EXISTS IX_BorrowRequests_BookId ON BorrowRequests(BookId);
CREATE INDEX IF NOT EXISTS IX_BorrowRequests_LibrarianId ON BorrowRequests(LibrarianId);
INSERT INTO Books (Title,Author,Status) VALUES ('Кобзар','Тарас Шевченко','Available'),('Тигролови','Іван Багряний','Available');
-- Тестовий бібліотекар створюється застосунком з безпечним хешем пароля.
