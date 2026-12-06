using Microsoft.AspNetCore.Mvc;
using MVC_S2.Interfaces;
using MVC_S2.Services;
using MVC_S2.ViewModels;

namespace MVC_S2.Controllers;

public class PlansController(IPlanService planService) : Controller
{
    [HttpGet]
    public async Task<IActionResult> Index()
    {
        List<PlanViewModel> plans = await planService.GetAllAsync();
        return View(plans);
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        if (id <= 0)
        {
            return NotFound();
        }

        UpdatePlanViewModel? model = await planService.GetForEditAsync(id);
        if (model is null)
        {
            return NotFound();
        }

        ViewData["Title"] = "Edit Plan";
        ViewBag.MaxDays = 365;

        return View(model);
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

        OperationResult result = await planService.UpdateAsync(id, model);
        if (result == OperationResult.NotFound)
        {
            return NotFound();
        }

        TempData["SuccessMessage"] = "Plan updated successfully.";

        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ToggleStatus(int id)
    {
        OperationResult result = await planService.ToggleStatusAsync(id);
        if (result == OperationResult.NotFound)
        {
            return NotFound();
        }

        TempData["SuccessMessage"] = "Plan status updated.";
        return RedirectToAction(nameof(Index));
    }
}
