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
    [EmailAddress(ErrorMessage = "Email is not valid")]
    [StringLength(256)]
    public required string Email { get; set; }

    [StringLength(256)]
    [DataType(DataType.Password)]
    public string? Password { get; set; }

    public string? PasswordHash { get; set; }
    
    [Required(ErrorMessage = "Role is required")]
    [AllowedValues("Admin", "User", ErrorMessage = "Role must be either 'Admin' or 'User'")]
    public required string Role { get; set; } // e.g., "Admin" or "User"
}