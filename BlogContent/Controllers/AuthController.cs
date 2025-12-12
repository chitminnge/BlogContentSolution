using BlogContent.Models.ViewModels;

using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace BlogContent.Controllers
{
    
    public class AuthController : Controller
    {
        private readonly UserManager<IdentityUser> _userManager;
        private readonly RoleManager<IdentityRole> _roleManager;
        private readonly SignInManager<IdentityUser> _signInManager;
        public AuthController(UserManager<IdentityUser> userManager, RoleManager<IdentityRole> roleManager, SignInManager<IdentityUser> signInManager)
        {
            _userManager = userManager;
            _roleManager = roleManager;
            _signInManager = signInManager;
        }
        //Register
        //login
        //Logout
        [HttpGet]
        public IActionResult Register()
        {
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> Register(RegisterViewModel registerViewModel)
        {
            //check for validation
            if (ModelState.IsValid)
            {
                //create Identity user object
                var user = new IdentityUser
                {
                    //this UserName ka database users table ka UserName
                    UserName = registerViewModel.Email,
                    Email = registerViewModel.Email,

                };
                //User Create
                var result = await _userManager.CreateAsync(user, registerViewModel.Password);
                //If user create succesfully
                if (result.Succeeded)
                {
                    //if the User Role exist in database
                    if (!await _roleManager.RoleExistsAsync("User")) {
                        await _roleManager.CreateAsync(new IdentityRole("User"));


                    }
                    await _userManager.AddToRoleAsync(user, "User");
                    await _signInManager.SignInAsync(user, true);
                    return RedirectToAction("Index", "Post");
                }

            }
            return View(registerViewModel);
        }

        [HttpGet]
        public IActionResult login()
        {
            return View();
        }
        [HttpPost]
        [HttpPost]
        public async Task<IActionResult> Login(LoginViewModel loginViewModel)
        {
            if (ModelState.IsValid)
            {
                // 1. Find user by email
                var user = await _userManager.FindByEmailAsync(loginViewModel.Email);

                if (user == null)
                {
                    ModelState.AddModelError("", "Email or Password is incorrect");
                    return View(loginViewModel); // IMPORTANT: return here
                }

                // 2. Check password
                var signInResult = await _signInManager.PasswordSignInAsync(
                    user,
                    loginViewModel.Password,
                    false,
                    false
                );

                if (!signInResult.Succeeded)
                {
                    ModelState.AddModelError("", "Email or Password is incorrect");
                    return View(loginViewModel);
                }

                // 3. Login OK
                return RedirectToAction("Index", "Post");
            }

            return View(loginViewModel);
        }


        [HttpGet]
        public async Task<IActionResult> logout()
        {
            await _signInManager.SignOutAsync();
            return RedirectToAction("Index", "Post");
        }
        //this url solve https://localhost:7264/Account/AccessDenied?ReturnUrl=%2FPost%2FCreate
        [HttpGet]
        public IActionResult AccessDenied()
        {
            return View();
        }
  


    
    
    
    
    
    }

















}
