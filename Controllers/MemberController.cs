using Microsoft.AspNetCore.Mvc;
using MVC_S2.Interfaces;
using MVC_S2.Services;
using MVC_S2.ViewModels;

namespace MVC_S2.Controllers;

public class MemberController(IMemberService memberService) : Controller
{
    [HttpGet]
    public async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        return View(await memberService.GetAllAsync(cancellationToken));
    }

    [HttpGet]
    public async Task<IActionResult> Details(int id, CancellationToken cancellationToken)
    {
        MemberDetailsViewModel? member = await memberService.GetDetailsAsync(id, cancellationToken);
        if (member is null)
        {
            TempData["ErrorMessage"] = "Member was not found.";
            return RedirectToAction(nameof(Index));
        }

        return View(member);
    }

    [HttpGet]
    public IActionResult Create() => View(new CreateMemberViewModel());

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(CreateMemberViewModel model, CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        OperationResult result = await memberService.CreateAsync(model, cancellationToken);
        if (AddBusinessError(result))
        {
            return View(model);
        }

        TempData["SuccessMessage"] = "Member created successfully.";
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id, CancellationToken cancellationToken)
    {
        UpdateMemberViewModel? model = await memberService.GetForEditAsync(id, cancellationToken);
        return model is null ? NotFound() : View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, UpdateMemberViewModel model, CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        OperationResult result = await memberService.UpdateAsync(id, model, cancellationToken);
        if (result == OperationResult.NotFound)
        {
            return NotFound();
        }

        if (AddBusinessError(result))
        {
            return View(model);
        }

        TempData["SuccessMessage"] = "Member updated successfully.";
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
    {
        MemberDetailsViewModel? member = await memberService.GetDetailsAsync(id, cancellationToken);
        return member is null ? NotFound() : View(member);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id, CancellationToken cancellationToken)
    {
        OperationResult result = await memberService.DeleteAsync(id, cancellationToken);
        if (result == OperationResult.NotFound)
        {
            return NotFound();
        }

        TempData[result == OperationResult.Blocked ? "ErrorMessage" : "SuccessMessage"] =
            result == OperationResult.Blocked
                ? "A member with an active membership cannot be deleted."
                : "Member deleted successfully.";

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
