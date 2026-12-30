# MilitaryAirfieldContext.cs

`MilitaryAirfieldContext` — основной контекст Entity Framework Core. Он связывает классы C# из `Models` с таблицами Microsoft SQL Server.

## 1. Где указать свою базу данных

Найдите в классе поле `ConnectionString` и замените его значение:

```csharp
private static readonly string ConnectionString =
    @"Server=(localdb)\MSSQLLocalDB;Database=MilitaryAirfieldDb;Integrated Security=True;TrustServerCertificate=True;";
```

Например, для SQL Server Express:

```csharp
private static readonly string ConnectionString =
    @"Server=.\SQLEXPRESS;Database=MyAirfieldDatabase;Integrated Security=True;TrustServerCertificate=True;";
```

`Server` — имя сервера или экземпляра SQL Server; `Database` — имя существующей базы. Для SQL-аутентификации можно указать `User Id` и `Password` вместо `Integrated Security=True`. Не храните реальные пароли в публичном репозитории.

## 2. DbSet — таблицы базы данных

```csharp
public virtual DbSet<Aircraft> Aircraft { get; set; }
public virtual DbSet<Flight> Flights { get; set; }
public virtual DbSet<Pilot> Pilots { get; set; }
```

Эти свойства предоставляют EF Core доступ к таблицам воздушных судов, полётов и пилотов. Поля каждой сущности описаны в соответствующем классе папки `Models`.

## 3. Настройка провайдера

Метод `OnConfiguring` настраивает EF Core для SQL Server, если параметры не были заданы ранее:

```csharp
protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
{
    if (!optionsBuilder.IsConfigured)
        optionsBuilder.UseSqlServer(ConnectionString);
}
```

Конструктор `MilitaryAirfieldContext(DbContextOptions<MilitaryAirfieldContext> options)` позволяет в дальнейшем передавать настройки извне, например через Dependency Injection.

## 4. Связи таблиц

В `OnModelCreating` настроена связь «многие ко многим» между `Pilot` и `Aircraft` через промежуточную таблицу `PilotAircraft`. Её составной ключ — `PilotId` и `AircraftId`.

Сущность `Flight` связана с пилотом и самолётом через `PilotID` и `AircraftID`. Эти внешние ключи должны существовать в таблице `Flights` и ссылаться на первичные ключи таблиц пилотов и воздушных судов.

## 5. Требования к структуре БД

База должна содержать таблицы `Pilots`, `Aircraft`, `Flights` и `PilotAircraft`. Столбцы и типы должны соответствовать свойствам классов `Pilot`, `Aircraft` и `Flight` (например, C# `int` — SQL `int`, `decimal` — SQL `decimal`, `DateTime` — `date`/`datetime`, `string` — `nvarchar`).

Если в вашей базе имена таблиц или столбцов отличаются, добавьте явные сопоставления в `OnModelCreating`. Простого изменения строки подключения недостаточно для адаптации к произвольной схеме.

Изменение подключения не создаёт таблицы. Не запускайте `EnsureCreated()` или миграции на существующей базе, не проверив последствия.

## 6. Проверка

После сохранения строки подключения запустите приложение и откройте список пилотов или самолётов. Ошибки подключения часто связаны с неверным именем сервера, отсутствующей базой или настройкой аутентификации. Ошибки `Invalid object name` и `Invalid column name` указывают на несовпадение схемы базы с моделью EF Core.
