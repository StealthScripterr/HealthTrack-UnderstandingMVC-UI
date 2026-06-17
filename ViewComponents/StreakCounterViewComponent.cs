using HealthTrack_UnderstandingMVC_UI.Models;
using Microsoft.AspNetCore.Mvc;

namespace HealthTrack_UnderstandingMVC_UI.ViewComponents;

public class StreakCounterViewComponent : ViewComponent
{
    // ✅ No async — no awaitable operations
    public IViewComponentResult Invoke(bool showFlame = true)
    {
        var currentStreak = int.TryParse(
            HttpContext.Session.GetString("CurrentStreak"),
            out int c) ? c : 0;

        return View(new StreakCounterViewModel
        {
            Count = currentStreak,
            ShowFlame = showFlame,
            Description = currentStreak == 0 ? "Start your streak today!" : ""
        });
    }
}