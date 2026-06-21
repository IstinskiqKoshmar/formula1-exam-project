using Formula1.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Formula1.Web.Controllers;

public class TeamsController(Formula1DbContext context) : Controller
{
    public async Task<IActionResult> Index() => View(await context.Teams.Include(x => x.Drivers).OrderByDescending(x => x.IsCurrent).ThenBy(x => x.Name).AsNoTracking().ToListAsync());
}
