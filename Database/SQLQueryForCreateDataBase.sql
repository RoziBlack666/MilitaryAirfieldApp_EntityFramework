
CREATE DATABASE MilitaryAirfield;
GO

USE MilitaryAirfield;
GO

CREATE TABLE Pilots
(
    PilotID INT IDENTITY(1,1) PRIMARY KEY,
    FullName NVARCHAR(150) NOT NULL,
    RankName NVARCHAR(80) NOT NULL,
    Address NVARCHAR(200) NOT NULL,
    Phone NVARCHAR(30) NOT NULL,
    Education NVARCHAR(100) NOT NULL
);
GO

CREATE TABLE Aircraft
(
    AircraftID INT IDENTITY(1,1) PRIMARY KEY,
    AircraftNumber NVARCHAR(30) NOT NULL UNIQUE,
    AircraftModel NVARCHAR(100) NOT NULL,
    TakeoffWeight DECIMAL(12,2) NOT NULL,
    MaxSpeed INT NOT NULL
);
GO

CREATE TABLE Flights
(
    FlightID INT IDENTITY(1,1) PRIMARY KEY,
    FlightNumber NVARCHAR(30) NOT NULL,
    AircraftID INT NOT NULL,
    FlightDate DATE NOT NULL,
    PilotID INT NOT NULL,
    FlightTime DECIMAL(6,2) NOT NULL,

    CONSTRAINT FK_Flights_Aircraft
        FOREIGN KEY (AircraftID)
        REFERENCES Aircraft(AircraftID),

    CONSTRAINT FK_Flights_Pilots
        FOREIGN KEY (PilotID)
        REFERENCES Pilots(PilotID)
);
GO
