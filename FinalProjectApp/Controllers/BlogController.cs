using FinalProjectApp.Data;
using FinalProjectApp.Helpers;
using FinalProjectApp.Services.Interfaces;
using FinalProjectApp.ViewModels.Blog;
using Microsoft.AspNetCore.Mvc;

namespace FinalProjectApp.Controllers
{
    public class BlogController : Controller
    {

        private readonly AppDbContext _context;
        private readonly IBlogService _blogService;
        private readonly ISettingService _settingService;

        public BlogController(AppDbContext context,
                              IBlogService blogService,
                              ISettingService settingService)
        {
            _context = context;
            _blogService = blogService;
            _settingService = settingService;
        }

        [HttpGet]
        public async Task<IActionResult> Index(int page = 1, int take = 2)
        {
            // Paginated datas
            List<BlogVM> dbPaginatedDatas = await _blogService.GetPaginatedDatasAsync(page, take);

            // Latest 2 blogs
            List<BlogVM> blogs = await _blogService.GetAllAsync();
            ViewBag.Blogs = blogs.OrderByDescending(m => m.Id).Take(2);

            // Settings dictionary
            Dictionary<string, string> settingDatas = _settingService.GetSettings();

            // Safe banner retrieval
            if (!settingDatas.TryGetValue("BlogBanner", out var blogBanner))
                blogBanner = "default-blog-banner.jpg"; // fallback
            ViewBag.BlogBanner = blogBanner;

            // Pagination
            int pageCount = await GetPageCountAsync(take);
            Paginate<BlogVM> paginatedDatas = new(dbPaginatedDatas, page, pageCount);

            return View(paginatedDatas);
        }

        private async Task<int> GetPageCountAsync(int take)
        {
            int blogCount = await _blogService.GetCountAsync();
            return (int)Math.Ceiling((decimal)blogCount / take);
        }

        public async Task<IActionResult> BlogDetail(int? id)
        {
            if (id is null)
                return RedirectToAction("Index", "Error");

            BlogVM existBlog = await _blogService.GetByIdAsync((int)id);
            if (existBlog == null)
                return RedirectToAction("Index", "Error");

            // Settings dictionary
            Dictionary<string, string> settingDatas = _settingService.GetSettings();

            // Safe banner retrieval
            if (!settingDatas.TryGetValue("BlogDetailBanner", out var blogDetailBanner))
                blogDetailBanner = "default-blog-detail-banner.jpg"; // fallback
            ViewBag.BlogDetailBanner = blogDetailBanner;

            return View(existBlog);
        }
    }
}
