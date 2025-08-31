using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;

namespace Shop.ViewModels
{
    public class SetRoleViewModel
    {

        public string UserId { get; set; } = null!;
        public string Email { get; set; } = null!;

        public string? SelectedRole {  get; set; }

        public List<string> Roles { get; set; } = new();
    }
}
