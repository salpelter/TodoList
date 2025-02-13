using Microsoft.AspNetCore.Mvc;

namespace WebApp.Components;

// TODO: likely needs to be replaced with a partial view
public class SidebarViewComponent : ViewComponent
{
    public async Task<IViewComponentResult> InvokeAsync()
    {
        return await Task.FromResult((IViewComponentResult)this.View()); // idk
    }
}
