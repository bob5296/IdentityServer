using System.ComponentModel.DataAnnotations;

namespace IdentityServer.Models.Admin.ViewModels;

public class UserViewModel
{
    public string Id { get; set; } = string.Empty;
    
    [Display(Name = "Username")]
    public string UserName { get; set; } = string.Empty;
    
    [Display(Name = "Email")]
    public string Email { get; set; } = string.Empty;
    
    [Display(Name = "First Name")]
    public string FirstName { get; set; } = string.Empty;
    
    [Display(Name = "Last Name")]
    public string LastName { get; set; } = string.Empty;
    
    [Display(Name = "Full Name")]
    public string FullName => $"{FirstName} {LastName}";
    
    [Display(Name = "Phone Number")]
    public string? PhoneNumber { get; set; }
    
    [Display(Name = "Email Confirmed")]
    public bool EmailConfirmed { get; set; }
    
    [Display(Name = "Lockout End")]
    public DateTimeOffset? LockoutEnd { get; set; }
    
    [Display(Name = "Is Locked")]
    public bool IsLocked => LockoutEnd.HasValue && LockoutEnd.Value > DateTimeOffset.UtcNow;
    
    [Display(Name = "Roles")]
    public List<string> Roles { get; set; } = new();
}

