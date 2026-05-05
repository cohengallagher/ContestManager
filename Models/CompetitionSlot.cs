using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ContestManager.Models;

// One time block on the schedule (used by the live board page).
public class CompetitionSlot
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public int CompetitionSlotId { get; set; }

    [Required]
    [StringLength(120)]
    public string Title { get; set; } = string.Empty;

    [Required]
    [StringLength(80)]
    [Display(Name = "Division or event")]
    public string DivisionEvent { get; set; } = string.Empty;

    [Required]
    [StringLength(80)]
    [Display(Name = "Board or room")]
    public string BoardLabel { get; set; } = string.Empty;

    [Display(Name = "Starts at")]
    public DateTime StartsAt { get; set; }

    [Display(Name = "Ends at")]
    public DateTime EndsAt { get; set; }

    public int DisplayOrder { get; set; }
}
