using Microsoft.AspNetCore.Identity;

namespace CMCS1.Models
{
    public class ApplicationUser : IdentityUser
    {
        public string FullName { get; set; }
    }
}
