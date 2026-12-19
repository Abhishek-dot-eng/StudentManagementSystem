using Microsoft.AspNetCore.Identity;

namespace StudentManagement.Web.Models;

public class ApplicationUser : IdentityUser
{
    public string FullName { get; set; } = string.Empty;
}