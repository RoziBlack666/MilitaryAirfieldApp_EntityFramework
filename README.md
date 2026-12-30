# MilitaryAirfieldApp_EntityFramework

Десктопное приложение для учёта данных военного аэродрома. Проект разработан на **C#**, **Windows Forms**, **.NET 8** и **Entity Framework Core 8**. В качестве СУБД используется **Microsoft SQL Server**.

Приложение предназначено для работы с пилотами, воздушными судами и полётами. Доступ к данным вынесен в репозитории, модель данных и подключение к SQL Server определяются в папке `Data`.

## Возможности

- просмотр, добавление, редактирование и удаление пилотов;
- просмотр, добавление, редактирование и удаление воздушных судов;
- регистрация и редактирование полётов;
- поиск, фильтрация и сортировка записей;
- получение сводных данных о количестве полётов пилотов;
- формирование отчётов в формате Microsoft Word.

## Технологии

| Технология | Назначение |
|---|---|
| C# / .NET 8 | Язык и платформа разработки |
| Windows Forms | Пользовательский интерфейс |
| Entity Framework Core 8 | ORM для доступа к данным |
| Microsoft SQL Server | Реляционная база данных |
| Xceed.Words.NET | Создание документов Word |
| DocumentFormat.OpenXml | Работа с форматом Office Open XML |

## Структура проекта

```text
MilitaryAirfieldApp/
├── Data/
│   ├── DbContextFactory.cs
│   ├── MilitaryAirfieldContext.cs
│   └── README.md
├── Database/                 # SQL-скрипты
├── Forms/                    # Окна приложения
├── Models/                   # Модели сущностей
├── Repositories/             # Запросы и операции с данными
├── Services/                 # Сервисы, включая WordReportService
├── Program.cs                # Точка входа
└── MilitaryAirfieldApp.csproj
```

- **Data** — контекст EF Core и создание его экземпляров; здесь задаётся подключение к базе.
- **Database** — SQL-скрипты для выполнения в SQL Server.
- **Forms** — пользовательские окна и обработчики действий.
- **Models** — классы `Pilot`, `Aircraft`, `Flight` и модели представления.
- **Repositories** — получение, добавление, изменение, удаление, поиск и сортировка данных.
- **Services** — вспомогательные операции, в том числе создание документов Word.

## Требования

1. Windows, поскольку приложение использует Windows Forms.
2. .NET 8 SDK.
3. Visual Studio 2022 с компонентом разработки классических приложений .NET (или совместимая среда сборки).
4. Microsoft SQL Server, SQL Server Express или LocalDB.
5. База данных с таблицами и связями, соответствующими моделям приложения.

## Подключение собственной базы данных

Откройте `Data/MilitaryAirfieldContext.cs` и найдите поле `ConnectionString`. Замените значение на строку подключения к своему SQL Server:

```csharp
private static readonly string ConnectionString =
    @"Server=YOUR_SERVER;Database=YOUR_DATABASE;Integrated Security=True;TrustServerCertificate=True;";
```

Примеры:

```csharp
// SQL Server Express
@"Server=.\SQLEXPRESS;Database=MyAirfieldDatabase;Integrated Security=True;TrustServerCertificate=True;"

// LocalDB
@"Server=(localdb)\MSSQLLocalDB;Database=MyAirfieldDatabase;Integrated Security=True;TrustServerCertificate=True;"

// SQL-аутентификация
@"Server=localhost;Database=MyAirfieldDatabase;User Id=YOUR_LOGIN;Password=YOUR_PASSWORD;TrustServerCertificate=True;"
```

Замените `YOUR_SERVER`, `YOUR_DATABASE`, `YOUR_LOGIN` и `YOUR_PASSWORD` своими значениями. При Windows-аутентификации оставьте `Integrated Security=True`. Не публикуйте реальные пароли в открытом репозитории; для совместной и производственной разработки храните секреты вне исходного кода.

**Важно:** изменение строки подключения само по себе не создаёт таблицы и не адаптирует приложение к произвольной структуре БД. Схема должна соответствовать классам в `Models` и настройкам `OnModelCreating` в `MilitaryAirfieldContext`.

Ожидаются таблицы:

- `Pilots` — данные пилотов;
- `Aircraft` — данные воздушных судов;
- `Flights` — сведения о полётах;
- `PilotAircraft` — промежуточная таблица связи «многие ко многим» между пилотами и самолётами.

В таблице `Flights` должны быть внешние ключи `PilotID` и `AircraftID`. Для `PilotAircraft` настроен составной ключ `PilotId`, `AircraftId`. Если в вашей БД отличаются имена таблиц/столбцов или типы, добавьте явные сопоставления в `OnModelCreating` и проверьте модели. Не запускайте миграции на существующей базе без проверки их влияния.

Подробная инструкция находится в [`Data/README.md`](Data/README.md), а описание отдельных классов — в [`DbContextFactory.README.md`](Data/DbContextFactory.README.md) и [`MilitaryAirfieldContext.README.md`](Data/MilitaryAirfieldContext.README.md).

## Сборка и запуск

1. Откройте `MilitaryAirfieldApp.sln` в Visual Studio.
2. Настройте `ConnectionString` в `Data/MilitaryAirfieldContext.cs`.
3. Убедитесь, что SQL Server запущен, база существует и у пользователя есть необходимые права.
4. Восстановите NuGet-пакеты, соберите решение и запустите проект `MilitaryAirfieldApp`.

Из каталога проекта можно выполнить:

```powershell
dotnet restore
dotnet build
dotnet run
```

## Работа с данными

`MilitaryAirfieldContext` наследуется от `DbContext` и предоставляет `DbSet` для `Aircraft`, `Flights` и `Pilots`. Репозитории получают контекст через конструктор и выполняют LINQ-запросы EF Core. При добавлении, изменении или удалении записи вызывается `SaveChanges()`. Для запросов только на чтение применяется `AsNoTracking()`.

## SQL-скрипты

SQL-файлы из `Database` предназначены для выполнения в SQL Server Management Studio или другом клиенте SQL Server. Перед выполнением выберите нужную базу и убедитесь, что скрипт соответствует её текущей схеме.

## Устранение неполадок

| Ошибка / проблема | Что проверить |
|---|---|
| Не удаётся подключиться к SQL Server | Имя сервера и экземпляра, состояние службы, сетевой доступ, строку подключения |
| База не найдена | Значение `Database` и наличие базы на выбранном сервере |
| Login failed | Способ аутентификации и права пользователя |
| Invalid object name | Наличие и имена таблиц |
| Invalid column name | Имена столбцов и сопоставления EF Core |
| Ошибка преобразования типов | Совместимость типов SQL со свойствами C# |

## Лицензия

Лицензия проекта не указана. Уточните условия использования и распространения у правообладателей.
