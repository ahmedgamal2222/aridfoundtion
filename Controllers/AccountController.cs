using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Identity;
using ARID.Models;
using ARID_Foundation_MVC.Models;
using ARID_Foundation_MVC.Services;
using Microsoft.AspNetCore.Authorization;

namespace ARID_Foundation_MVC.Controllers
{
    public class AccountController : Controller
    {
        private readonly UserManager<User> _userManager;
        private readonly SignInManager<User> _signInManager;
        private readonly IAuthService _authService;
        private readonly ILogger<AccountController> _logger;

        public AccountController(
            UserManager<User> userManager,
            SignInManager<User> signInManager,
            IAuthService authService,
            ILogger<AccountController> logger)
        {
            _userManager = userManager;
            _signInManager = signInManager;
            _authService = authService;
            _logger = logger;
        }

        [HttpGet]
        [AllowAnonymous]
        public IActionResult Login()
        {
            // إذا كان المستخدم مسجل دخول بالفعل، توجيه للصفحة الرئيسية
            if (User.Identity.IsAuthenticated)
            {
                return RedirectToAction("Index", "Home");
            }

            return View();
        }

        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(LoginViewModel model)
        {
            if (ModelState.IsValid)
            {
                var (success, error) = await _authService.LoginAsync(model.Username, model.Password, model.RememberMe);

                if (success)
                {
                    _logger.LogInformation("User {Username} logged in.", model.Username);
                    return RedirectToAction("Index", "Home");
                }
                else
                {
                    ModelState.AddModelError(string.Empty, error);
                }
            }

            return View(model);
        }

        [HttpGet]
        [AllowAnonymous]
        public IActionResult Register()
        {
            return View();
        }

        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Register(RegisterViewModel model)
        {
            if (ModelState.IsValid)
            {
                var (success, error) = await _authService.RegisterAsync(
                    model.Username,
                    model.Email,
                    model.Password,
                    model.FirstName,
                    model.LastName
                );

                if (success)
                {
                    // تسجيل الدخول تلقائياً بعد التسجيل الناجح
                    var loginResult = await _authService.LoginAsync(model.Username, model.Password, false);

                    if (loginResult.Success)
                    {
                        _logger.LogInformation("User {Username} registered and logged in successfully.", model.Username);
                        return RedirectToAction("Index", "Home");
                    }
                    else
                    {
                        // التسجيل ناجح ولكن تسجيل الدخول فشل، توجيه لصفحة تسجيل الدخول
                        return RedirectToAction("Login");
                    }
                }
                else
                {
                    ModelState.AddModelError(string.Empty, error);
                }
            }

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Logout()
        {
            await _authService.LogoutAsync();
            return RedirectToAction("Index", "Home");
        }

        [HttpGet]
        public IActionResult LogoutConfirmation()
        {
            return View();
        }

        [HttpGet]
        public IActionResult AccessDenied()
        {
            return View();
        }

        [HttpGet]
        [Authorize]
        public async Task<IActionResult> Profile()
        {
            var user = await _authService.GetCurrentUserAsync();
            if (user == null)
            {
                return RedirectToAction("Login");
            }

            var model = new ProfileViewModel
            {
                Username = user.UserName,
                Email = user.Email,
                FirstName = user.FirstName,
                LastName = user.LastName,
                CreatedAt = user.CreatedAt,
                LastLogin = user.LastLogin
            };

            return View(model);
        }
    }
}