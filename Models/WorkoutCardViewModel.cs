using System.ComponentModel.DataAnnotations;

namespace HealthTrack_UnderstandingMVC_UI.Models;

public class WorkoutCardViewModel
{
    [Required]
    public string WorkoutName { get; set; } = string.Empty;
    public int DurationMins { get; set; }
    public int CaloriesBurned { get; set; }
    public DifficultyLevel Difficulty { get; set; }
    public bool IsCompleted { get; set; }
    public string ImageUrl { get; set; } = string.Empty;
}
public enum DifficultyLevel
{
    Easy,
    Medium,
    Hard
}