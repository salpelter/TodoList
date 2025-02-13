using Microsoft.AspNetCore.Mvc;

namespace WebApp.Components;

// TODO: this is not supposed to be a viewcomponent
public class SidebarViewComponent : ViewComponent
{
    public async Task<IViewComponentResult> InvokeAsync()
    {
        return await Task.FromResult((IViewComponentResult)this.View()); // idk
    }
}
