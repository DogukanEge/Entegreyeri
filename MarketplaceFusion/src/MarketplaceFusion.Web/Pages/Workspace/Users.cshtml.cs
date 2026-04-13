using MarketplaceFusion.Application.Services;
using MarketplaceFusion.Domain.Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace MarketplaceFusion.Web.Pages.Workspace;

public class UsersModel : PageModel
{
    private readonly WorkspaceService _workspaceService;

    public UsersModel(WorkspaceService workspaceService)
    {
        _workspaceService = workspaceService;
    }

    [TempData]
    public string? Message { get; set; }

    [BindProperty]
    public string DisplayName { get; set; } = string.Empty;

    [BindProperty]
    public string? CompanyName { get; set; }

    [BindProperty]
    public string? ContactEmail { get; set; }

    public Guid? ActiveUserId { get; private set; }
    public List<WorkspaceUser> Users { get; private set; } = [];

    public async Task OnGetAsync()
    {
        await LoadAsync();
    }

    public async Task<IActionResult> OnPostCreateAsync()
    {
        if (string.IsNullOrWhiteSpace(DisplayName))
        {
            Message = "Workspace adi bos olamaz.";
            return RedirectToPage();
        }

        await _workspaceService.CreateAsync(DisplayName, CompanyName, ContactEmail);
        Message = "Yeni workspace olusturuldu ve aktif edildi.";
        return RedirectToPage();
    }

    public async Task<IActionResult> OnPostActivateAsync(Guid userId)
    {
        await _workspaceService.SetActiveAsync(userId);
        Message = "Aktif workspace guncellendi.";
        return RedirectToPage();
    }

    private async Task LoadAsync()
    {
        Users = await _workspaceService.GetUsersAsync();
        ActiveUserId = (await _workspaceService.GetActiveAsync())?.Id;
    }
}
