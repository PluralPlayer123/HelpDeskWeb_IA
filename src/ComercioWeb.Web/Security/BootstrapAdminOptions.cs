using System.ComponentModel.DataAnnotations;

namespace ComercioWeb.Web.Security;

public sealed class BootstrapAdminOptions
{
    public const string SectionName = "Identity:BootstrapAdmin";

    [Required]
    public string UserName { get; set; } = string.Empty;

    [Required]
    [EmailAddress]
    public string Email { get; set; } = string.Empty;

}
