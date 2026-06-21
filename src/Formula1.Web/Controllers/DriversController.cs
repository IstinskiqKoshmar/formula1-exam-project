using Formula1.Core.Models;
using Formula1.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace Formula1.Web.Controllers;

public class DriversController(Formula1DbContext context) : Controller
{
    public async Task<IActionResult> Index(string? search, bool currentOnly = false)
    {
        var query = context.Drivers.Include(x => x.Team).AsNoTracking().AsQueryable();
        if (!string.IsNullOrWhiteSpace(search))
            query = query.Where(x => (x.FirstName + " " + x.LastName).Contains(search) || x.Nationality.Contains(search));
        if (currentOnly) query = query.Where(x => x.IsCurrent);
        ViewBag.Search = search;
        ViewBag.CurrentOnly = currentOnly;
        return View(await query.OrderByDescending(x => x.IsCurrent).ThenBy(x => x.LastName).ToListAsync());
    }

    public async Task<IActionResult> Details(int id)
    {
        var driver = await context.Drivers.Include(x => x.Team).AsNoTracking().FirstOrDefaultAsync(x => x.Id == id);
        return driver is null ? NotFound() : View(driver);
    }

    public async Task<IActionResult> Create()
    {
        await LoadTeams();
        return View(new Driver { DateOfBirth = new DateTime(2000, 1, 1) });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Driver driver)
    {
        if (!ModelState.IsValid) { await LoadTeams(driver.TeamId); return View(driver); }
        context.Drivers.Add(driver);
        await context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int id)
    {
        var driver = await context.Drivers.FindAsync(id);
        if (driver is null) return NotFound();
        await LoadTeams(driver.TeamId);
        return View(driver);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, Driver driver)
    {
        if (id != driver.Id) return BadRequest();
        if (!ModelState.IsValid) { await LoadTeams(driver.TeamId); return View(driver); }
        context.Update(driver);
        await context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Delete(int id)
    {
        var driver = await context.Drivers.Include(x => x.Team).AsNoTracking().FirstOrDefaultAsync(x => x.Id == id);
        return driver is null ? NotFound() : View(driver);
    }

    [HttpPost, ActionName("Delete"), ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var driver = await context.Drivers.FindAsync(id);
        if (driver is not null) { context.Remove(driver); await context.SaveChangesAsync(); }
        return RedirectToAction(nameof(Index));
    }

    private async Task LoadTeams(int? selected = null) =>
        ViewBag.TeamId = new SelectList(await context.Teams.OrderBy(x => x.Name).AsNoTracking().ToListAsync(), "Id", "Name", selected);
}
