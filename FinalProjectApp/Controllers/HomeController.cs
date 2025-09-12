using FinalProjectApp.Data;
using FinalProjectApp.Services.Interfaces;
using FinalProjectApp.ViewModels.Collection;
using FinalProjectApp.ViewModels.Essence;
using FinalProjectApp.ViewModels.Home;
using FinalProjectApp.ViewModels.Product;
using FinalProjectApp.ViewModels.Slider;

using Microsoft.AspNetCore.Mvc;

namespace FinalProjectApp.Controllers
{
    public class HomeController : Controller
    {
        private readonly AppDbContext _context;
        private readonly ISliderService _sliderService;
        private readonly IProductService _productService;
        private readonly ICollectionService _collectionService;
        private readonly IEssenceService _essenceService;




        public HomeController(AppDbContext context,
                                ISliderService sliderService,
                                IProductService productService,
                                ICollectionService collectionService,
                                IEssenceService essenceService
                               )
        {
            _context = context;
            _sliderService = sliderService;
            _productService = productService;
            _collectionService = collectionService;
            _essenceService = essenceService;


        }
        public async Task<IActionResult> Index()
        {
            List<SliderVM> sliders = await _sliderService.GetAllAsync();
            List<ProductVM> products = await _productService.GetAllAsync();
            CollectionVM collection = await _collectionService.GetDataAsync();
            List<EssenceVM> essences = await _essenceService.GetAllAsync();



            HomeVM model = new()
            {
                Sliders = sliders,
                Products = products,
                Collection = collection,
                Essences = essences,


            };

            return View(model);
        }
    }
}
