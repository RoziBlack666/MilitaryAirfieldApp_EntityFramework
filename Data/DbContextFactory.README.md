# DbContextFactory.cs

`DbContextFactory` — статическая фабрика, создающая экземпляры `MilitaryAirfieldContext`.

```csharp
public static class DbContextFactory
{
    public static MilitaryAirfieldContext Create() => new MilitaryAirfieldContext();
}
```

## Назначение

Фабрика предоставляет единый метод создания контекста. Формы и репозитории могут получать контекст, не создавая его напрямую в каждом месте программы.

```csharp
using var context = DbContextFactory.Create();
var repository = new PilotRepository(context);
var pilots = repository.GetAll();
```

## Подключение собственной базы данных

В `DbContextFactory.cs` менять ничего не нужно. Метод `Create()` создаёт `MilitaryAirfieldContext`, а строка подключения задаётся в `Data/MilitaryAirfieldContext.cs` в поле `ConnectionString`.

1. Откройте `MilitaryAirfieldContext.cs`.
2. Найдите поле `ConnectionString`.
3. Укажите имя своего SQL Server и базы данных.
4. Убедитесь, что схема базы соответствует моделям приложения.

Например:

```csharp
private static readonly string ConnectionString =
    @"Server=.\SQLEXPRESS;Database=MyAirfieldDatabase;Integrated Security=True;TrustServerCertificate=True;";
```

## Важные замечания

- Фабрика не создаёт базу данных и не проверяет её структуру.
- Каждый вызов `Create()` возвращает новый контекст.
- Контекст следует освобождать после использования с помощью `using`.
- `DbContext` не предназначен для одновременного использования из нескольких потоков.
- Не храните пароли в исходном коде и не публикуйте их в Git.

Подробнее о таблицах, связях и строке подключения см. [`README.md`](README.md) в этой папке.
