using System.ComponentModel.DataAnnotations;

namespace SafeVault.Models;

public class User
{
    public int UserID { get; set; }

    [Required(ErrorMessage = "User name is required")]
    [StringLength(100)]
    // only letters, digits, underscore, hyphen and space are allowed
    [RegularExpression(@"^[a-zA-Z0-9_\-\s]+$", ErrorMessage = "User name contains invalid characters")]
    public required string UserName { get; set; }

    [Required(ErrorMessage = "Email is required")]
    [EmailAddress]
    [StringLength(256)]
    public required string Email { get; set; }
}