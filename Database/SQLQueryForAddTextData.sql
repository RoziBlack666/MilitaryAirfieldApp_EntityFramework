USE MilitaryAirfield;
GO

INSERT INTO Pilots
    (FullName, RankName, Address, Phone, Education)
VALUES
    (N'Иванов Иван Иванович', N'Капитан',
     N'Москва, ул. Гарнизонная, 10',
     N'+7-900-111-22-33', N'Высшее военное'),
    (N'Петров Алексей Сергеевич', N'Майор',
     N'Тверь, ул. Лётная, 5',
     N'+7-900-222-33-44', N'Высшее техническое'),
    (N'Сидоров Павел Андреевич', N'Старший лейтенант',
     N'Рязань, ул. Авиационная, 7',
     N'+7-900-333-44-55', N'Высшее военное');
GO

INSERT INTO Aircraft
    (AircraftNumber, AircraftModel, TakeoffWeight, MaxSpeed)
VALUES
    (N'А-101', N'Су-27', 30000, 2500),
    (N'А-102', N'МиГ-29', 18000, 2400),
    (N'А-103', N'Як-130', 10290, 1050);
GO

INSERT INTO Flights
    (FlightNumber, AircraftId, FlightDate, PilotId, FlightTime)
VALUES
    (N'В-001', 1, '2026-10-01', 1, 2.50),
    (N'В-002', 2, '2026-10-01', 2, 1.50),
    (N'В-003', 1, '2026-10-02', 1, 3.00),
    (N'В-004', 3, '2026-10-02', 3, 1.25),
    (N'В-005', 2, '2026-10-03', 2, 2.00);
GO
