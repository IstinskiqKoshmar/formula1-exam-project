using System.Diagnostics;
using Formula1.Data;
using Formula1.Web.ViewModels;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Mvc;
using Formula1.Web.Models;

namespace Formula1.Web.Controllers;

public class HomeController(Formula1DbContext context) : Controller
{
    public async Task<IActionResult> Index()
    {
        var model = new HomeViewModel
        {
            CurrentDrivers = await context.Drivers.CountAsync(x => x.IsCurrent),
            CurrentTeams = await context.Teams.CountAsync(x => x.IsCurrent),
            CurrentCircuits = await context.Circuits.CountAsync(x => x.IsCurrent),
            FeaturedDrivers = await context.Drivers.Include(x => x.Team).OrderByDescending(x => x.Championships).ThenByDescending(x => x.Wins).Take(6).AsNoTracking().ToListAsync(),
            FeaturedCircuits = await context.Circuits.Where(x => x.IsCurrent).OrderBy(x => x.Name).Take(4).AsNoTracking().ToListAsync(),
            LatestHistory = await context.HistoricalEvents.OrderByDescending(x => x.Year).Take(4).AsNoTracking().ToListAsync()
        };
        return View(model);
    }

    public IActionResult Privacy()
    {
        return View();
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
