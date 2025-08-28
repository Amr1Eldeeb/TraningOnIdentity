using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using testMvc.viewModels;

namespace testMvc.Controllers
{
    public class AccountController : Controller
    {
        private readonly UserManager<ApplicationUser> userManager;
        private readonly SignInManager<ApplicationUser> signInManager;
        private readonly RoleManager<IdentityRole> roleManager;
        public AccountController
            (UserManager<ApplicationUser> userManager, SignInManager<ApplicationUser> signInManager
            ,RoleManager<IdentityRole>_rolemanger)
        {
            roleManager = _rolemanger;
            this.userManager = userManager;
            this.signInManager = signInManager;
        }
        [HttpGet]
        public IActionResult Register()
        {
            return View("Register");
        }
        [HttpPost]
        public async Task<IActionResult> Register(RegisterUserViewModel model)
        {
            ApplicationUser user = new ApplicationUser();
            user.UserName = model.UserName;
            user.Address = model.Address;
            user.PasswordHash = model.Password;

            var result  = await userManager.CreateAsync(user,model.Password);
            if (result.Succeeded)
            {
                await signInManager.SignInAsync(user, isPersistent: false);
                return RedirectToAction("Index", "Home");
            }
            return View(model);

        }
        [HttpGet]
        public IActionResult Login()
        {
            return View("Login");
        }
        [HttpPost]
        public async Task<IActionResult>login(LoginUserViewModel model)
        {
            ApplicationUser? user = await userManager.FindByNameAsync(model.Name)!;
            if(user != null)
            {
                bool found  = await userManager.CheckPasswordAsync(user, model.Password);
                if (found == true)
                {
                    List<Claim> Claims = new List<Claim>();
                    Claims.Add(new Claim("UserAddress", user.Address));

                    await signInManager.SignInWithClaimsAsync(user, model.RememberMe, Claims);
                    //await signInManager.SignInAsync(appUser, userViewModel.RememberMe);
                    return RedirectToAction("Index", "Home");
                }
            }
            return RedirectToAction("Index", "Home");


        }
        [HttpPost]
        public async Task<IActionResult> Logout()
        {
            await signInManager.SignOutAsync();
            return RedirectToAction("Index", "Home");
        }
        [HttpGet]
        public async Task<IActionResult> Role()
        {
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> Role(RoleVm role)
        {
            if (ModelState.IsValid)
            {
                IdentityRole identityRole = new IdentityRole();
                identityRole.Name = role.RoleName;
                IdentityResult result = await roleManager.CreateAsync(identityRole);
                if (result.Succeeded)
                {
                    return RedirectToAction("Index", "Home");
                }


            }

           

            return View("Role",role);
        }
        [HttpGet]
        public  IActionResult AssignToRole()
        {
            return View();
        }
        [HttpPost]
        public async Task<IActionResult>AssignToRole(AssignRoleVm model)
        {
            var user = await userManager.GetUserAsync(User);

            if (user == null)
            {
                ModelState.AddModelError("", "User not found");
                return View("AssignRole", model);
            }
            var result = await userManager.AddToRoleAsync(user, model.RoleName);

            if (result.Succeeded)
            {
                return RedirectToAction("Index", "Home");
            }

            foreach (var error in result.Errors)
            {
                ModelState.AddModelError("", error.Description);
            }
            return View("Index", "Home");
        }
    }
}
