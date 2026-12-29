USE MilitaryAirfield;
GO

-- 1. Вылеты в заданную дату
CREATE OR ALTER PROCEDURE GetFlightsByDate
    @FlightDate DATE
AS
BEGIN
    SET NOCOUNT ON;

    SELECT f.FlightID, f.FlightNumber, 
        a.AircraftNumber AS AircraftNumber,
        f.FlightDate, 
        p.FullName AS PilotName,
        f.FlightTime              
    FROM Flights f
    INNER JOIN Pilots p ON p.PilotID = f.PilotId
    INNER JOIN Aircraft a ON a.AircraftID = f.AircraftId
    WHERE f.FlightDate = @FlightDate
    ORDER BY f.FlightNumber;
END;
GO

-- 2. Пилоты по заданному званию
CREATE OR ALTER PROCEDURE GetPilotsByRank
    @Rank NVARCHAR(80)
AS
BEGIN
    SET NOCOUNT ON;

    SELECT PilotID, FullName, RankName, Address, Phone, Education
    FROM Pilots
    WHERE RankName LIKE @Rank
    ORDER BY FullName;
END;
GO

-- 3. Самолеты, у которых суммарное время полетов
-- не меньше заданного значения
CREATE OR ALTER PROCEDURE GetAircraftByFlightHours
    @MinimumHours DECIMAL(8,2)
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        a.AircraftNumber,
        a.AircraftModel
    FROM Aircraft a
    INNER JOIN Flights f ON f.AircraftId = a.AircraftID
    GROUP BY a.AircraftID, a.AircraftNumber, a.AircraftModel
    HAVING SUM(f.FlightTime) >= @MinimumHours;
END;
GO

-- 4. Пилоты, вылетавшие в заданную дату,
-- с адресами и телефонами
CREATE OR ALTER PROCEDURE GetPilotsByFlightDate
    @FlightDate DATE
AS
BEGIN
    SET NOCOUNT ON;

    SELECT DISTINCT
        p.FullName,
        p.RankName,
        p.Address,
        p.Phone
    FROM Pilots p
    INNER JOIN Flights f ON f.PilotId = p.PilotID
    WHERE f.FlightDate = @FlightDate
    ORDER BY p.FullName;
END;
GO

-- 5. Количество вылетов каждого пилота по месяцам
CREATE OR ALTER PROCEDURE GetMonthlyPilotFlights
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        p.FullName,
        YEAR(f.FlightDate) AS FlightYear,
        MONTH(f.FlightDate) AS FlightMonth,
        COUNT(*) AS FlightsCount
    FROM Pilots p
    INNER JOIN Flights f ON f.PilotId = p.PilotID
    GROUP BY
        p.PilotID, p.FullName,
        YEAR(f.FlightDate), MONTH(f.FlightDate)
    ORDER BY
        FlightYear, FlightMonth, p.FullName;
END;
GO

-- Итоговый отчет: количество вылетов по каждому пилоту
-- за все даты и общий итог по всем пилотам
CREATE OR ALTER PROCEDURE GetPilotFlightTotals
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        P.PilotID,
        P.FullName,
        COUNT(F.FlightID) AS FlightCount
    FROM Pilots P
    LEFT JOIN Flights F ON P.PilotID = F.PilotID
    GROUP BY P.PilotID, P.FullName
    ORDER BY P.FullName;
END;
GO