using Formula1.Core.Models;
using Formula1.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Formula1.Web.Controllers;

public class CircuitsController(Formula1DbContext context) : Controller
{
    public async Task<IActionResult> Index(string? search, bool currentOnly = false)
    {
        var query = context.Circuits.AsNoTracking().AsQueryable();
        if (!string.IsNullOrWhiteSpace(search)) query = query.Where(x => x.Name.Contains(search) || x.Country.Contains(search));
        if (currentOnly) query = query.Where(x => x.IsCurrent);
        ViewBag.Search = search;
        ViewBag.CurrentOnly = currentOnly;
        return View(await query.OrderByDescending(x => x.IsCurrent).ThenBy(x => x.Name).ToListAsync());
    }

    public async Task<IActionResult> Details(int id)
    {
        var circuit = await context.Circuits.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id);
        return circuit is null ? NotFound() : View(circuit);
    }

    public IActionResult Create() => View(new Circuit { IsCurrent = true, CalendarYears = "2026-", LayoutPath = "M25,75 L80,30 145,55 210,25 285,60 245,110 180,135 105,95 45,125 Z" });

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Circuit circuit)
    {
        if (!ModelState.IsValid) return View(circuit);
        context.Circuits.Add(circuit);
        await context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int id)
    {
        var circuit = await context.Circuits.FindAsync(id);
        return circuit is null ? NotFound() : View(circuit);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, Circuit circuit)
    {
        if (id != circuit.Id) return BadRequest();
        if (!ModelState.IsValid) return View(circuit);
        context.Update(circuit);
        await context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Delete(int id)
    {
        var circuit = await context.Circuits.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id);
        return circuit is null ? NotFound() : View(circuit);
    }

    [HttpPost, ActionName("Delete"), ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var circuit = await context.Circuits.FindAsync(id);
        if (circuit is not null) { context.Remove(circuit); await context.SaveChangesAsync(); }
        return RedirectToAction(nameof(Index));
    }
}
