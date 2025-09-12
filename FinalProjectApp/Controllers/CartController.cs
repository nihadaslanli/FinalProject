using FinalProjectApp.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;
using FinalProjectApp.Helpers.Extensions;

namespace FinalProjectApp.Controllers
{
    public class CartController : Controller
    {
        private readonly ISettingService _settingService;
        private readonly IBasketService _basketService;

        public CartController(ISettingService settingService, IBasketService basketService)
        {
            _settingService = settingService;
            _basketService = basketService;
        }

        // Cart page
        public async Task<IActionResult> Index()
        {
            // Basket məlumatlarını al
            var basketItems = await _basketService.GetBasketDatasAsync();

            // Basket-i session-a yaz ki, PaymentController oxuya bilsin
            HttpContext.Session.Set("basket", basketItems);

            // Banner
            Dictionary<string, string> cartBanner = _settingService.GetSettings();
            if (!cartBanner.TryGetValue("CartBanner", out string cartBannerValue))
            {
                cartBannerValue = "default-cart-banner.jpg"; // default şəkil
            }
            ViewBag.CartBanner = cartBannerValue;

            return View(basketItems);
        }

        // Plus icon click
        [HttpPost]
        public async Task<IActionResult> PlusIcon(int id)
        {
            var data = await _basketService.PlusIcon(id);
            return Ok(data);
        }

        // Minus icon click
        [HttpPost]
        public async Task<IActionResult> MinusIcon(int id)
        {
            var data = await _basketService.MinusIcon(id);
            return Ok(data);
        }

        // Delete item click
        [HttpPost]
        public async Task<IActionResult> Delete(int id)
        {
            var data = await _basketService.DeleteItem(id);
            return Ok(data);
        }

        // Ödəniş uğurlu olduqda yönləndirmə
        public IActionResult Success()
        {
            // Session-dan basket-i təmizlə (isteğe bağlı)
            HttpContext.Session.Remove("basket");

            ViewBag.Message = "✅ Payment successful! Thank you for your purchase.";
            return View();
        }
    }
}
