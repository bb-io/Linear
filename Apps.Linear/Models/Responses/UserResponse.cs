using Apps.Linear.Models.Dtos;
using Blackbird.Applications.Sdk.Common;

namespace Apps.Linear.Models.Responses;

public class UserResponse
{
    public UserResponse()
    {
    }

    public UserResponse(UserDetailsDto user)
    {
        UserId = user.Id;
        Name = user.Name;
        DisplayName = user.DisplayName;
        Email = user.Email;
        Active = user.Active;
        Admin = user.Admin;
        CreatedAt = user.CreatedAt;
    }

    [Display("User ID")]
    public string UserId { get; set; } = string.Empty;

    [Display("Name", Description = "The full name of the user.")]
    public string Name { get; set; } = string.Empty;

    [Display("Display name")]
    public string DisplayName { get; set; } = string.Empty;

    [Display("Email")]
    public string Email { get; set; } = string.Empty;

    [Display("Active", Description = "False when the user is deactivated.")]
    public bool Active { get; set; }

    [Display("Admin")]
    public bool Admin { get; set; }

    [Display("Created at")]
    public DateTime CreatedAt { get; set; }
}
