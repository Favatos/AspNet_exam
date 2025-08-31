using Shop.Models;

namespace Shop.ViewModels;

public class RoleIndexViewModel
{
    public List<UserWithRole> Users { get; set; } = new();
    public List<string> Roles { get; set; }
}

public class UserWithRole
{
    public User User { get; set; }
    public string RoleName { get; set; }

    public UserWithRole(User user, string roleName)
    {
        User = user;
        RoleName = roleName;
    }
}
