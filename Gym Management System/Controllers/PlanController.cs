using Gym_Management_System.Entities;
using Gym_Management_System.Repositories;
using Gym_Management_System.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace Gym_Management_System.Controllers;

public class PlanController : Controller
{
    private readonly IPlanRepository _planRepo;
    private readonly IMembershipRepository _membershipRepo;

    public PlanController(IPlanRepository planRepo, IMembershipRepository membershipRepo)
    {
        _planRepo = planRepo;
        _membershipRepo = membershipRepo;
    }

    public async Task<IActionResult> Index(CancellationToken ct)
    {
        var plans = await _planRepo.GetAll(ct);
        var planViewModels = plans.Select(p => new PlanViewModel()
        {
            Id = p.Id,
            DurationDays = p.DurationDays,
            Description = p.Description,
            Price = p.Price,
            IsActive = p.IsActive
        });
        return View(planViewModels);
    }
    public async Task<IActionResult> Edit(int id, CancellationToken ct)
    {


        var plan = await _planRepo.GetById(id, ct);

        if (plan is null || !plan.IsActive)
        {
            TempData["ErrorMessage"] = "Plan not found or is inactive.";
            return RedirectToAction(nameof(Index));
        }
        var hasActiveOrUpcomingMemberships = await _membershipRepo.HasActiveOrUpcomingForPlan(m => m.PlanId == id && m.EndDate > DateTime.Now, ct);
        if (hasActiveOrUpcomingMemberships)
        {
            TempData["ErrorMessage"] = "Cannot edit this plan because there are active or upcoming memberships associated with it.";
            return RedirectToAction(nameof(Index));
        }

        ViewBag.MaxDays = 365;
        return View(new UpdatePlanViewModel
        {
            PlanName = plan.Name,
            DurationDays = plan.DurationDays,
            Description = plan.Description,
            Price = plan.Price
        });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit([FromRoute] int id, UpdatePlanViewModel updatedPlan , CancellationToken ct)
    {
        if (!ModelState.IsValid)
        {
            ViewBag.MaxDays = 365;
            return View(updatedPlan);
        }

        var existingPlan = await _planRepo.GetById(id, ct);
        if (existingPlan is null || !existingPlan.IsActive)
        {
            TempData["ErrorMessage"] = "Plan not found or is inactive.";
            return RedirectToAction(nameof(Index));
        }
        var hasActiveOrUpcomingMemberships = await _membershipRepo.HasActiveOrUpcomingForPlan(m => m.PlanId == id && m.EndDate > DateTime.Now, ct);
        if (hasActiveOrUpcomingMemberships)
        {
            TempData["ErrorMessage"] = "Cannot edit this plan because there are active or upcoming memberships associated with it.";
            return RedirectToAction(nameof(Index));
        }

        existingPlan.DurationDays = updatedPlan.DurationDays;
        existingPlan.Description = updatedPlan.Description;
        existingPlan.Price = updatedPlan.Price;
        existingPlan.UpdatedAt = DateTime.Now;

        var result = await _planRepo.Update(ct);
        if (result > 0)
        { TempData["SuccessMessage"] = "Plan updated successfully.";
            return RedirectToAction(nameof(Index));
        }
        else
        {
            ModelState.AddModelError(string.Empty, "An error occurred while updating the plan. Please try again.");
            return View(updatedPlan);
        }
    }
    }
 