using Microsoft.AspNetCore.Mvc;

namespace HealthTrack_UnderstandingMVC_UI.ViewComponents;

public class TestViewComponent : ViewComponent
{
    public IViewComponentResult Invoke()
    {
        return Content("TEST VC WORKS");
    }
}