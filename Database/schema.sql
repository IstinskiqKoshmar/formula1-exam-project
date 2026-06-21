PRAGMA foreign_keys = ON;

CREATE TABLE Teams (
    Id INTEGER PRIMARY KEY AUTOINCREMENT,
    Name TEXT NOT NULL,
    FullName TEXT NOT NULL,
    BaseCountry TEXT NOT NULL,
    TeamPrincipal TEXT NOT NULL,
    EngineSupplier TEXT NOT NULL,
    FirstSeason INTEGER NOT NULL,
    ConstructorsTitles INTEGER NOT NULL,
    IsCurrent INTEGER NOT NULL,
    ColorHex TEXT NOT NULL
);

CREATE TABLE Drivers (
    Id INTEGER PRIMARY KEY AUTOINCREMENT,
    FirstName TEXT NOT NULL,
    LastName TEXT NOT NULL,
    Nationality TEXT NOT NULL,
    DateOfBirth TEXT NOT NULL,
    BirthPlace TEXT NOT NULL,
    CarNumber INTEGER NOT NULL,
    Championships INTEGER NOT NULL,
    Wins INTEGER NOT NULL,
    Podiums INTEGER NOT NULL,
    Biography TEXT NOT NULL,
    InterestingFact TEXT NOT NULL,
    IsCurrent INTEGER NOT NULL,
    TeamId INTEGER NOT NULL,
    FOREIGN KEY (TeamId) REFERENCES Teams(Id) ON DELETE RESTRICT
);

CREATE TABLE Circuits (
    Id INTEGER PRIMARY KEY AUTOINCREMENT,
    Name TEXT NOT NULL,
    Country TEXT NOT NULL,
    City TEXT NOT NULL,
    LengthKm REAL NOT NULL,
    Laps INTEGER NOT NULL,
    FirstGrandPrixYear INTEGER NOT NULL,
    LapRecord TEXT NOT NULL,
    LapRecordHolder TEXT NOT NULL,
    InterestingFact TEXT NOT NULL,
    IsCurrent INTEGER NOT NULL,
    LayoutPath TEXT NOT NULL,
    CalendarYears TEXT NOT NULL
);

CREATE TABLE HistoricalEvents (
    Id INTEGER PRIMARY KEY AUTOINCREMENT,
    Year INTEGER NOT NULL,
    Title TEXT NOT NULL,
    Description TEXT NOT NULL,
    Category TEXT NOT NULL,
    KeyPerson TEXT NOT NULL,
    Location TEXT NOT NULL,
    Impact TEXT NOT NULL
);

CREATE INDEX IX_Drivers_TeamId ON Drivers(TeamId);
CREATE INDEX IX_Drivers_LastName ON Drivers(LastName);
CREATE INDEX IX_Circuits_Country ON Circuits(Country);
