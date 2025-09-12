using FinalProjectApp.Data;
using FinalProjectApp.Helpers.Enums;
using FinalProjectApp.Models;
using FinalProjectApp.Services.Interfaces;
using FinalProjectApp.ViewModels.Account;
using FinalProjectApp.ViewModels.Shop;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;

namespace FinalProjectApp.Controllers
{
    public class AccountController : Controller
    {
        private readonly ISettingService _settingService;
        private readonly UserManager<AppUser> _userManager;
        private readonly SignInManager<AppUser> _signInManager;
        private readonly RoleManager<IdentityRole> _roleManager;
        private readonly IWishlistService _wishlistService;
        private readonly IBasketService _basketService;
        private readonly AppDbContext _context;
        private readonly IEmailService _emailService;

        public AccountController(ISettingService settingService,
                                UserManager<AppUser> userManager,
                                SignInManager<AppUser> signInManager,
                                RoleManager<IdentityRole> roleManager,
                                IWishlistService wishlistService,
                                AppDbContext context,
                                IBasketService basketService,
                                IEmailService emailService)
        {
            _settingService = settingService;
            _userManager = userManager;
            _signInManager = signInManager;
            _roleManager = roleManager;
            _wishlistService = wishlistService;
            _context = context;
            _basketService = basketService;
            _emailService = emailService;
        }

        #region Register
        [HttpGet]
        public IActionResult Register()
        {
            Dictionary<string, string> settingDatas = _settingService.GetSettings();
            settingDatas.TryGetValue("RegisterBanner", out var registerBanner);
            ViewBag.RegisterBanner = registerBanner ?? "default-register-banner.jpg";
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Register(RegisterVM request)
        {
            Dictionary<string, string> settingDatas = _settingService.GetSettings();
            settingDatas.TryGetValue("RegisterBanner", out var registerBanner);
            ViewBag.RegisterBanner = registerBanner ?? "default-register-banner.jpg";

            if (!ModelState.IsValid)
                return View(request);

            AppUser user = new()
            {
                FullName = request.FullName,
                Email = request.Email,
                UserName = request.UserName,
            };

            IdentityResult result = await _userManager.CreateAsync(user, request.Password);

            if (!result.Succeeded)
            {
                foreach (var error in result.Errors)
                    ModelState.AddModelError(string.Empty, error.Description);
                return View(request);
            }

            var createdUser = await _userManager.FindByNameAsync(user.UserName);

            // Role yoxdursa yaradılır
            if (!await _roleManager.RoleExistsAsync(Roles.Member.ToString()))
            {
                await _roleManager.CreateAsync(new IdentityRole(Roles.Member.ToString()));
            }

            await _userManager.AddToRoleAsync(createdUser, Roles.Member.ToString());

            // Email confirmation
            string token = await _userManager.GenerateEmailConfirmationTokenAsync(user);
            var url = Url.Action(nameof(ConfirmEmail), "Account", new { userId = user.Id, token }, Request.Scheme, Request.Host.ToString());

            string subject = "Welcome to KarmaWatch";
            string emailHtml = System.IO.File.ReadAllText("wwwroot/templates/register-confirm.html");
            emailHtml = emailHtml.Replace("{{link}}", url).Replace("{{fullName}}", user.FullName);

            _emailService.Send(user.Email, subject, emailHtml);

            return RedirectToAction(nameof(VerifyEmail));
        }

        public IActionResult VerifyEmail() => View();

        public async Task<IActionResult> ConfirmEmail(string userId, string token)
        {
            if (userId == null || token == null)
                return RedirectToAction("Index", "Error");

            AppUser user = await _userManager.FindByIdAsync(userId);
            if (user == null) return RedirectToAction("Index", "Error");

            await _userManager.ConfirmEmailAsync(user, token);
            await _signInManager.SignInAsync(user, false);

            return RedirectToAction("Index", "Home");
        }
        #endregion

        #region Login
        [HttpGet]
        public IActionResult Login()
        {
            Dictionary<string, string> settingDatas = _settingService.GetSettings();
            settingDatas.TryGetValue("LoginBanner", out var loginBanner);
            ViewBag.LoginBanner = loginBanner ?? "default-login-banner.jpg";
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(LoginVM request)
        {
            Dictionary<string, string> settingDatas = _settingService.GetSettings();
            settingDatas.TryGetValue("LoginBanner", out var loginBanner);
            ViewBag.LoginBanner = loginBanner ?? "default-login-banner.jpg";

            if (!ModelState.IsValid) return View();

            AppUser dbUser = await _userManager.FindByEmailAsync(request.EmailOrUsername)
                             ?? await _userManager.FindByNameAsync(request.EmailOrUsername);

            if (dbUser == null)
            {
                ModelState.AddModelError(string.Empty, "Login informations is wrong");
                return View();
            }

            var result = await _signInManager.PasswordSignInAsync(dbUser, request.Password, request.IsRememberMe, false);
            if (!result.Succeeded)
            {
                ModelState.AddModelError(string.Empty, "Login informations is wrong");
                return View();
            }

            // Basket & Wishlist
            List<WishlistVM> wishlist = new();
            Wishlist dbWishlist = await _wishlistService.GetByUserIdAsync(dbUser.Id);

            List<BasketVM> basket = new();
            Basket dbBasket = await _basketService.GetByUserIdAsync(dbUser.Id);

            if (dbBasket != null)
            {
                var basketProducts = await _basketService.GetAllByBasketIdAsync(dbBasket.Id);
                basket = basketProducts.Select(p => new BasketVM { Id = p.ProductId, Count = p.Count }).ToList();
                Response.Cookies.Append("basket", JsonConvert.SerializeObject(basket));
            }

            if (dbWishlist != null)
            {
                var wishlistProducts = await _wishlistService.GetAllByWishlistIdAsync(dbWishlist.Id);
                wishlist = wishlistProducts.Select(p => new WishlistVM { Id = p.ProductId }).ToList();
                Response.Cookies.Append("wishlist", JsonConvert.SerializeObject(wishlist));
            }

            return RedirectToAction("Index", "Home");
        }
        #endregion

        #region Forgot & Reset Password
        [HttpGet]
        public IActionResult ForgotPassword()
        {
            Dictionary<string, string> settingDatas = _settingService.GetSettings();
            settingDatas.TryGetValue("ForgotBanner", out var forgotBanner);
            ViewBag.ForgotBanner = forgotBanner ?? "default-forgot-banner.jpg";
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ForgotPassword(ForgotPasswordVM model)
        {
            Dictionary<string, string> settingDatas = _settingService.GetSettings();
            settingDatas.TryGetValue("ForgotBanner", out var forgotBanner);
            ViewBag.ForgotBanner = forgotBanner ?? "default-forgot-banner.jpg";

            if (!ModelState.IsValid) return View();

            AppUser existUser = await _userManager.FindByEmailAsync(model.Email);
            if (existUser == null || !existUser.EmailConfirmed)
            {
                ModelState.AddModelError("Email", "User is not found.");
                return View();
            }

            TempData["Email"] = existUser.Email;

            string token = await _userManager.GeneratePasswordResetTokenAsync(existUser);
            string link = Url.Action(nameof(ResetPassword), "Account", new { userId = existUser.Id, token }, Request.Scheme, Request.Host.ToString());
            string subject = "Reset Password";
            string html = System.IO.File.ReadAllText("wwwroot/templates/reset-password.html");

            html = html.Replace("{{fullName}}", existUser.FullName).Replace("{{link}}", link);
            _emailService.Send(existUser.Email, subject, html);

            return RedirectToAction(nameof(VerifyResetPassword));
        }

        [HttpGet]
        public IActionResult VerifyResetPassword() => View();

        [HttpGet]
        public IActionResult ResetPassword(string userId, string token)
        {
            return View(new ResetPasswordVM { Token = token, UserId = userId });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ResetPassword(ResetPasswordVM resetPassword)
        {
            if (!ModelState.IsValid) return View(resetPassword);

            AppUser existUser = await _userManager.FindByIdAsync(resetPassword.UserId);
            if (existUser == null) return RedirectToAction("Index", "Error");

            if (await _userManager.CheckPasswordAsync(existUser, resetPassword.Password))
            {
                ModelState.AddModelError("", "New password cant be same with old password");
                return View(resetPassword);
            }

            await _userManager.ResetPasswordAsync(existUser, resetPassword.Token, resetPassword.Password);
            return RedirectToAction(nameof(Login));
        }
        #endregion
    }
}
