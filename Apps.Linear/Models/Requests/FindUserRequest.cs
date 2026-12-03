using Blackbird.Applications.Sdk.Common;

namespace Apps.Linear.Models.Requests;

public class FindUserRequest
{
    [Display("Email", Description = "The exact email address, ignoring capitalization.")]
    public string? Email { get; set; }

    [Display("Name", Description = "The exact full name or display name, ignoring capitalization.")]
    public string? Name { get; set; }
}
