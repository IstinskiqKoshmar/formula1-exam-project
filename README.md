# Formula 1 Archive

**Автори:** Богомил Иринчев и Даниел Ковачев, XI Е клас  
**Преподавател:** Росен Вълчев

Учебен проект по „Софтуерна разработка по тема“: информационно ASP.NET Core MVC приложение за пилоти, писти, отбори и историята на Formula 1.

## Технологии

- C# / .NET 8 / ASP.NET Core MVC
- Entity Framework Core (Code First ORM)
- SQLite и SQL
- NUnit 3 + EF Core InMemory

Приложението не използва JavaScript. Потребителският интерфейс е изграден с Razor изгледи и CSS, а цялата програмна логика е на C#.

## Структура

- `Formula1.Core` - модели и правила за валидация.
- `Formula1.Data` - EF Core контекст, начални данни и repository слой.
- `Formula1.Web` - MVC контролери и изгледи.
- `Formula1.Tests` - тестове за CRUD операциите.
- `Database/schema.sql` - SQL схема на базата.

Базата съдържа четири таблици: `Teams`, `Drivers`, `Circuits` и `HistoricalEvents`. Всяка има повече от пет задължителни полета и повече от пет начални записа. Реализирани са пълни CRUD операции за пилоти и писти.

## Стартиране

```text
dotnet restore
dotnet run --project src/Formula1.Web
```

След стартиране отворете адреса, показан в конзолата. SQLite базата се създава автоматично при първото стартиране.

## Тестове

```text
dotnet test
```

Пет NUnit теста проверяват Create, Read, Update и Delete върху обекта `Driver` с изолирана InMemory база.

## Източници на данни

- Официални отбори и пилоти за сезон 2026: https://www.formula1.com/en/teams
- Официален календар за сезон 2026: https://www.formula1.com/en/racing/2026
- История и регламенти: https://www.fia.com

Проектът е образователен и не е свързан с Formula One Group или FIA.
