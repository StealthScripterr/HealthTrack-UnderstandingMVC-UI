using Microsoft.AspNetCore.Identity;

namespace HealthTrack_UnderstandingMVC_UI.Models;

public class AppRole : IdentityRole<Guid>
{
    public string? Description { get; set; }
    public bool IsActive { get; set; }
    //Audit Columns
    public DateTime? CreatedOn { get; set; }
    public DateTime? ModifiedOn { get; set; }
}
