using Microsoft.AspNetCore.Mvc;

namespace WebApp.Components;

public class SidebarViewComponent : ViewComponent
{
    public async Task<IViewComponentResult> InvokeAsync()
    {
        return await Task.FromResult((IViewComponentResult)View()); // idk
    }
}
