using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore.Migrations.Operations;

namespace testMvc.viewModels
{
    public class ApplicationUser :IdentityUser
    {
        public string   Address { get; set; }
    }
}
