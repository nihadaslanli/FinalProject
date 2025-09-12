using FinalProjectApp.Services.Interfaces;
using FinalProjectApp.ViewModels.Shop;
using Microsoft.AspNetCore.Mvc;

namespace FinalProjectApp.Controllers
{
    public class WishlistController : Controller
    {
        private readonly ISettingService _settingService;
        private readonly IWishlistService _wishlistService;

        public WishlistController(ISettingService settingService, IWishlistService wishlistService)
        {
            _settingService = settingService;
            _wishlistService = wishlistService;
        }

        public async Task<IActionResult> Index()
        {
            // Dictionary-dən təhlükəsiz oxuma
            Dictionary<string, string> settings = _settingService.GetSettings();
            settings.TryGetValue("WishlistBanner", out var wishlistBanner);

            // Əgər açar yoxdursa, default şəkil göstər
            ViewBag.WishlistBanner = wishlistBanner ?? "default-wishlist-banner.jpg";

            // İstifadəçinin wishlist məlumatlarını al
            var wishlistDatas = await _wishlistService.GetWishlistDatasAsync();

            return View(wishlistDatas);
        }

        [HttpPost]
        public IActionResult Delete(int id)
        {
            _wishlistService.DeleteItem(id);
            List<WishlistVM> wishlist = _wishlistService.GetDatasFromCoockies();

            return Ok(wishlist.Count);
        }
    }
}
