using Microsoft.AspNetCore.Mvc;
using MVC_S2.Interfaces;
using MVC_S2.Models;
using MVC_S2.ViewModels;

namespace MVC_S2.Controllers;

public class PlansController(IPlanRepository planRepository) : Controller
{
    [HttpGet]
    public async Task<IActionResult> Index()
    {
        List<Plan> plans = await planRepository.GetActiveAsync();
        return View(plans);
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        if (id <= 0)
        {
            return NotFound();
        }

        Plan? plan = await planRepository.GetByIdAsync(id);
        if (plan is null)
        {
            return NotFound();
        }

        ViewData["Title"] = "Edit Plan";
        ViewBag.MaxDays = 365;

        return View(new UpdatePlanViewModel
        {
            PlanName = plan.Name,
            Description = plan.Description,
            DurationDays = plan.DurationDays,
            Price = plan.Price
        });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, UpdatePlanViewModel model)
    {
        ViewData["Title"] = "Edit Plan";
        ViewBag.MaxDays = 365;

        if (!ModelState.IsValid)
        {
            return View(model);
        }

        Plan? plan = await planRepository.GetByIdAsync(id);
        if (plan is null)
        {
            return NotFound();
        }

        // Copy only fields that this form is allowed to change.
        plan.Description = model.Description;
        plan.DurationDays = model.DurationDays;
        plan.Price = model.Price;

        await planRepository.SaveChangesAsync();
        TempData["SuccessMessage"] = "Plan updated successfully.";

        return RedirectToAction(nameof(Index));
    }
}
