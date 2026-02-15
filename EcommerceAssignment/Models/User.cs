using Microsoft.AspNetCore.Identity;

namespace EcommerceApi.Models
{
    public class User : IdentityUser
    {
        public string? FirstName { get; set; }
        public string? LastName { get; set; }
    }
}
