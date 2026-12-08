using Gym_Management_System.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Gym_Management_System.Controllers;

public class PlanController : Controller
{
    private readonly GymDbContext _context;

    public PlanController(GymDbContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index()
    {
        var plans = await _context.Plans
                                  .AsNoTracking()
                                  .ToListAsync ();

        return View(plans);
    }
}