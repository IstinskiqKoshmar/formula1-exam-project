using Formula1.Core.Models;
using Formula1.Data;
using Formula1.Data.Repositories;
using Microsoft.EntityFrameworkCore;

namespace Formula1.Tests;

[TestFixture]
public class DriverRepositoryTests
{
    private Formula1DbContext _context = null!;
    private EfRepository<Driver> _repository = null!;

    [SetUp]
    public void SetUp()
    {
        var options = new DbContextOptionsBuilder<Formula1DbContext>()
            .UseInMemoryDatabase($"Formula1Tests-{Guid.NewGuid()}")
            .Options;
        _context = new Formula1DbContext(options);
        _repository = new EfRepository<Driver>(_context);
    }

    [TearDown]
    public void TearDown() => _context.Dispose();

    [Test]
    public async Task AddAsync_ValidDriver_CreatesRecord()
    {
        var driver = CreateDriver();
        await _repository.AddAsync(driver);
        Assert.That(driver.Id, Is.GreaterThan(0));
        Assert.That(await _context.Drivers.CountAsync(), Is.EqualTo(1));
    }

    [Test]
    public async Task GetByIdAsync_ExistingDriver_ReturnsRecord()
    {
        var driver = await _repository.AddAsync(CreateDriver());
        var result = await _repository.GetByIdAsync(driver.Id);
        Assert.That(result, Is.Not.Null);
        Assert.That(result!.LastName, Is.EqualTo("Testov"));
    }

    [Test]
    public async Task GetAllAsync_TwoDrivers_ReturnsBoth()
    {
        await _repository.AddAsync(CreateDriver());
        var second = CreateDriver();
        second.CarNumber = 98;
        second.LastName = "Vtori";
        await _repository.AddAsync(second);
        var result = await _repository.GetAllAsync();
        Assert.That(result, Has.Count.EqualTo(2));
    }

    [Test]
    public async Task UpdateAsync_ExistingDriver_ChangesValues()
    {
        var driver = await _repository.AddAsync(CreateDriver());
        driver.Wins = 3;
        driver.InterestingFact = "Обновен факт.";
        await _repository.UpdateAsync(driver);
        var result = await _context.Drivers.FindAsync(driver.Id);
        Assert.Multiple(() => { Assert.That(result!.Wins, Is.EqualTo(3)); Assert.That(result.InterestingFact, Is.EqualTo("Обновен факт.")); });
    }

    [Test]
    public async Task DeleteAsync_ExistingDriver_RemovesRecord()
    {
        var driver = await _repository.AddAsync(CreateDriver());
        await _repository.DeleteAsync(driver.Id);
        Assert.That(await _context.Drivers.FindAsync(driver.Id), Is.Null);
    }

    private static Driver CreateDriver() => new()
    {
        FirstName = "Ivan", LastName = "Testov", Nationality = "Българска",
        DateOfBirth = new DateTime(2000, 1, 1), BirthPlace = "Пловдив, България",
        CarNumber = 99, Championships = 0, Wins = 0, Podiums = 0,
        Biography = "Тестов пилот за проверка на CRUD операциите.",
        InterestingFact = "Използва се само в автоматизираните тестове.",
        IsCurrent = true, TeamId = 1
    };
}
