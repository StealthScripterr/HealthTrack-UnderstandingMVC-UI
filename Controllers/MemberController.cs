using HealthTrack_UnderstandingMVC_UI.Models;
using Microsoft.AspNetCore.Mvc;

namespace HealthTrack_UnderstandingMVC_UI.Controllers
{
    public class MemberController : Controller
    {
        public IActionResult Dashboard()
        {
            var cards = new[]
            {
               new WorkoutCardViewModel()
               {
                   WorkoutName = "Morning Run",
                   DurationMins = 30,
                   CaloriesBurned = 300,
                   Difficulty = DifficultyLevel.Medium,
                   IsCompleted = true,
                   ImageUrl = "https://wallpapercave.com/wp/wp7014267.jpg"
               },
                new WorkoutCardViewModel()
                {
                     WorkoutName = "Yoga Session",
                     DurationMins = 45,
                     CaloriesBurned = 200,
                     Difficulty = DifficultyLevel.Easy,
                     IsCompleted = false,
                     ImageUrl = "https://res.cloudinary.com/peloton-cycle/image/fetch/f_auto,c_limit,w_3840,q_90/https://images.ctfassets.net/6ilvqec50fal/4RWFJ692Ls5l8jkiUaxa93/315d5152fc7c84fa3a0634f9b4be688d/Lotus-pose.jpg"
                },
                new WorkoutCardViewModel()
                {
                     WorkoutName = "Swimming",
                     DurationMins = 45,
                     CaloriesBurned = 350,
                     Difficulty = DifficultyLevel.Medium,
                     IsCompleted = false,
                     ImageUrl = "https://images.pexels.com/photos/1263348/pexels-photo-1263348.jpeg?cs=srgb&dl=pexels-jim-de-ramos-395808-1263348.jpg&fm=jpg"
                },
                new WorkoutCardViewModel()
                {
                     WorkoutName = "Calesthenics",
                     DurationMins = 45,
                     CaloriesBurned = 400,
                     Difficulty = DifficultyLevel.Hard,
                     IsCompleted = true,
                     ImageUrl = "https://cdn.mos.cms.futurecdn.net/YwmMceyxm7TKPwjJRq6iS6.jpg"
                }
            };
            return View(cards);
        }
    }
}
