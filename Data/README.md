# Папка Data

В папке `Data` находятся классы, отвечающие за создание и настройку контекста Entity Framework Core — объекта, через который приложение обращается к Microsoft SQL Server.

| Файл | Назначение |
|---|---|
| `MilitaryAirfieldContext.cs` | Описывает контекст БД, наборы сущностей, строку подключения и связи между таблицами. |
| `DbContextFactory.cs` | Предоставляет метод создания экземпляра `MilitaryAirfieldContext`. |

## Как подключить собственную базу данных

Настройка подключения находится в `MilitaryAirfieldContext.cs`, в поле `ConnectionString`. Откройте файл и замените текущую строку, например:

```csharp
private static readonly string ConnectionString =
    @"Server=(localdb)\MSSQLLocalDB;Database=MilitaryAirfieldDb;Integrated Security=True;TrustServerCertificate=True;";
```

на строку подключения к своему SQL Server:

```csharp
private static readonly string ConnectionString =
    @"Server=YOUR_SERVER;Database=YOUR_DATABASE;Integrated Security=True;TrustServerCertificate=True;";
```

- `Server` — имя сервера или экземпляра SQL Server.
- `Database` — имя вашей базы данных.
- `Integrated Security=True` — Windows-аутентификация.
- `TrustServerCertificate=True` — доверие сертификату сервера. Для производственной среды настройте TLS и сертификаты в соответствии с политикой безопасности.

### Примеры строк подключения

```csharp
// SQL Server Express
@"Server=.\SQLEXPRESS;Database=MyAirfieldDatabase;Integrated Security=True;TrustServerCertificate=True;"

// LocalDB
@"Server=(localdb)\MSSQLLocalDB;Database=MyAirfieldDatabase;Integrated Security=True;TrustServerCertificate=True;"

// SQL-аутентификация
@"Server=localhost;Database=MyAirfieldDatabase;User Id=YOUR_LOGIN;Password=YOUR_PASSWORD;TrustServerCertificate=True;"
```

Замените примеры на свои реальные значения. Не сохраняйте пароль в открытом исходном коде и не публикуйте его в GitHub. Для реального проекта рекомендуется получать секреты из переменных окружения или защищённой конфигурации.

## MilitaryAirfieldContext.cs

`MilitaryAirfieldContext` наследуется от `Microsoft.EntityFrameworkCore.DbContext`. Он связывает классы C# из папки `Models` с таблицами SQL Server.

### Наборы сущностей

```csharp
public virtual DbSet<Aircraft> Aircraft { get; set; }
public virtual DbSet<Flight> Flights { get; set; }
public virtual DbSet<Pilot> Pilots { get; set; }
```

Эти свойства предоставляют доступ к данным воздушных судов, полётов и пилотов.

### Настройка SQL Server

Метод `OnConfiguring` выбирает SQL Server как провайдер EF Core, если настройки ещё не были переданы извне:

```csharp
protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
{
    if (!optionsBuilder.IsConfigured)
        optionsBuilder.UseSqlServer(ConnectionString);
}
```

### Связи сущностей

В `OnModelCreating` задана связь «многие ко многим» между `Pilot` и `Aircraft` через таблицу `PilotAircraft`. Составной ключ этой таблицы состоит из `PilotId` и `AircraftId`.

Сущность `Flight` содержит внешние ключи `PilotID` и `AircraftID`, а также навигационные свойства `Pilot` и `Aircraft`. В таблице `Flights` должны быть соответствующие внешние ключи на таблицы пилотов и самолётов.

### Ожидаемые таблицы и поля

Столбцы должны соответствовать свойствам классов из `Models`. Ниже приведены ориентировочные типы SQL Server; при наличии собственной схемы проверьте фактические типы и ограничения.

**Pilots**

| Поле | Тип SQL (ориентир) |
|---|---|
| `PilotID` | `int`, первичный ключ |
| `FullName` | `nvarchar` |
| `RankName` | `nvarchar` |
| `Address` | `nvarchar` |
| `Phone` | `nvarchar` |
| `Education` | `nvarchar` |

**Aircraft**

| Поле | Тип SQL (ориентир) |
|---|---|
| `AircraftID` | `int`, первичный ключ |
| `AircraftNumber` | `nvarchar` |
| `AircraftModel` | `nvarchar` |
| `TakeoffWeight` | `decimal` |
| `MaxSpeed` | `int` |

**Flights**

| Поле | Тип SQL (ориентир) |
|---|---|
| `FlightID` | `int`, первичный ключ |
| `FlightNumber` | `nvarchar` |
| `AircraftID` | `int`, внешний ключ на `Aircraft.AircraftID` |
| `FlightDate` | `date` или `datetime` |
| `PilotID` | `int`, внешний ключ на `Pilots.PilotID` |
| `FlightTime` | `decimal` |

**PilotAircraft**

| Поле | Назначение |
|---|---|
| `PilotId` | Внешний ключ на пилота и часть составного первичного ключа |
| `AircraftId` | Внешний ключ на самолёт и часть составного первичного ключа |

Имена таблиц и столбцов должны совпадать с соглашениями EF Core и настройками контекста. Если в вашей БД они отличаются, задайте явные сопоставления через `ToTable`, `HasColumnName` и `HasForeignKey` в `OnModelCreating`.

> Изменение строки подключения не создаёт таблицы и не преобразует структуру базы. Таблицы, ключи и связи должны уже существовать либо быть созданы отдельно. Не применяйте миграции или `EnsureCreated()` к существующей базе без предварительной проверки.

## DbContextFactory.cs

`DbContextFactory` — статический класс-фабрика. Метод `Create()` создаёт новый объект `MilitaryAirfieldContext`:

```csharp
public static class DbContextFactory
{
    public static MilitaryAirfieldContext Create() => new MilitaryAirfieldContext();
}
```

Фабрика не содержит отдельной строки подключения. Она создаёт контекст, а настройки подключения берутся из `MilitaryAirfieldContext`. Поэтому для переключения на другую БД обычно достаточно изменить `ConnectionString` в этом классе.

Пример использования:

```csharp
using var context = DbContextFactory.Create();
var repository = new PilotRepository(context);
var pilots = repository.GetAll();
```

Оператор `using` освобождает контекст после завершения работы. Не используйте один экземпляр `DbContext` одновременно из нескольких потоков: контекст не является потокобезопасным.

## Проверка подключения

1. Убедитесь, что SQL Server запущен.
2. Проверьте имя сервера и наличие базы данных.
3. Проверьте права пользователя на чтение и изменение таблиц.
4. Запустите приложение и откройте список пилотов или самолётов.
5. При ошибке подключения проверьте строку подключения; при `Invalid object name` или `Invalid column name` проверьте структуру БД и сопоставления EF Core.

## Дополнительная рекомендация

В текущем варианте строка подключения хранится в `MilitaryAirfieldContext.cs`, что удобно для учебного проекта. Для дальнейшего развития приложения лучше вынести её в конфигурацию и использовать конструктор `MilitaryAirfieldContext(DbContextOptions<MilitaryAirfieldContext> options)`, который уже предусмотрен в классе.
