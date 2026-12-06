using Microsoft.AspNetCore.Mvc;
using MVC_S2.Interfaces;
using MVC_S2.Models;
using MVC_S2.Services;
using MVC_S2.ViewModels;

namespace MVC_S2.Controllers;

public class TrainerController(ITrainerService trainerService) : Controller
{
    [HttpGet]
    public async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        return View(await trainerService.GetAllAsync(cancellationToken));
    }

    [HttpGet]
    public async Task<IActionResult> Details(int id, CancellationToken cancellationToken)
    {
        TrainerDetailsViewModel? trainer = await trainerService.GetDetailsAsync(id, cancellationToken);
        if (trainer is null)
        {
            TempData["ErrorMessage"] = "Trainer was not found.";
            return RedirectToAction(nameof(Index));
        }

        return View(trainer);
    }

    [HttpGet]
    public IActionResult Create() => View(new CreateTrainerViewModel());

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(CreateTrainerViewModel model, CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        OperationResult result = await trainerService.CreateAsync(model, cancellationToken);
        if (AddBusinessError(result))
        {
            return View(model);
        }

        TempData["SuccessMessage"] = "Trainer created successfully.";
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id, CancellationToken cancellationToken)
    {
        UpdateTrainerViewModel? model = await trainerService.GetForEditAsync(id, cancellationToken);
        return model is null ? NotFound() : View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, UpdateTrainerViewModel model, CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        OperationResult result = await trainerService.UpdateAsync(id, model, cancellationToken);
        if (result == OperationResult.NotFound)
        {
            return NotFound();
        }

        if (AddBusinessError(result))
        {
            return View(model);
        }

        TempData["SuccessMessage"] = "Trainer updated successfully.";
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
    {
        TrainerDetailsViewModel? trainer = await trainerService.GetDetailsAsync(id, cancellationToken);
        return trainer is null ? NotFound() : View(trainer);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id, CancellationToken cancellationToken)
    {
        OperationResult result = await trainerService.DeleteAsync(id, cancellationToken);
        if (result == OperationResult.NotFound)
        {
            return NotFound();
        }

        TempData[result == OperationResult.Blocked ? "ErrorMessage" : "SuccessMessage"] =
            result == OperationResult.Blocked
                ? "A trainer with future sessions cannot be deleted."
                : "Trainer deleted successfully.";

        return RedirectToAction(nameof(Index));
    }

    private bool AddBusinessError(OperationResult result)
    {
        string? message = result switch
        {
            OperationResult.DuplicateEmail => "This email is already registered.",
            OperationResult.DuplicatePhone => "This phone number is already registered.",
            _ => null
        };

        if (message is null)
        {
            return false;
        }

        ModelState.AddModelError(string.Empty, message);
        return true;
    }
}
