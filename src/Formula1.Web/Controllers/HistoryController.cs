using Formula1.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Formula1.Web.Controllers;

public class HistoryController(Formula1DbContext context) : Controller
{
    public async Task<IActionResult> Index() => View(await context.HistoricalEvents.OrderBy(x => x.Year).AsNoTracking().ToListAsync());
}
