using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MVC_S2.Data;
using MVC_S2.Models;

namespace MVC_S2.Controllers;

public class PlansController(GymDbContext context) : Controller
{
    [HttpGet]
    public async Task<IActionResult> Index()
    {
        // Keep the query as IQueryable while it is being built so SQL Server
        // performs the filtering and sorting before data reaches the app.
        IQueryable<Plan> plansQuery = context.Plans
            .AsNoTracking()
            .Where(plan => plan.IsActive)
            .OrderBy(plan => plan.Price);

        // Materialize once, after the complete query has been built.
        List<Plan> plans = await plansQuery.ToListAsync();

        return View(plans);
    }
}
