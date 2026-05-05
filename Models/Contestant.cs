using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ContestManager.Models;

// One row in the Contestants table. The attributes are for validation and labels on forms.
public class Contestant
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public int ContestantId { get; set; }

    [Required(ErrorMessage = "First name is required.")]
    [StringLength(80, MinimumLength = 1, ErrorMessage = "First name must be between 1 and 80 characters.")]
    [Display(Name = "First name")]
    public string FirstName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Last name is required.")]
    [StringLength(80, MinimumLength = 1, ErrorMessage = "Last name must be between 1 and 80 characters.")]
    [Display(Name = "Last name")]
    public string LastName { get; set; } = string.Empty;

    [Required(ErrorMessage = "School is required.")]
    [StringLength(120, MinimumLength = 1, ErrorMessage = "School must be between 1 and 120 characters.")]
    [Display(Name = "School")]
    public string School { get; set; } = string.Empty;

    [Required(ErrorMessage = "Email is required.")]
    [EmailAddress(ErrorMessage = "Enter a valid email address.")]
    [StringLength(160)]
    [Display(Name = "Email")]
    public string Email { get; set; } = string.Empty;

    [Required(ErrorMessage = "Division or event is required.")]
    [StringLength(80, MinimumLength = 1)]
    [Display(Name = "Division or event")]
    public string DivisionEvent { get; set; } = string.Empty;

    [Display(Name = "Checked in")]
    public bool CheckedInStatus { get; set; }

    [Display(Name = "Registration date")]
    [DataType(DataType.DateTime)]
    public DateTime RegistrationDate { get; set; } = DateTime.UtcNow;

    // Not in the DB, just for showing "First Last" on pages.
    [NotMapped]
    public string FullName => $"{FirstName} {LastName}".Trim();
}
