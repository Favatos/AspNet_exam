using Microsoft.AspNetCore.Identity;

namespace Shop.Models;

public class User : IdentityUser
{
    public string FullName { get; set; } = null!;
    public string Address { get; set; } = null!;
}
