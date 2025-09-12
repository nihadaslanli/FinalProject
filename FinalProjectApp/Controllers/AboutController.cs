using FinalProjectApp.Services.Interfaces;
using FinalProjectApp.ViewModels.About;
using FinalProjectApp.ViewModels.BestWorker;
using FinalProjectApp.ViewModels.Team;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace FinalProjectApp.Controllers
{
    public class AboutController : Controller
    {
        private readonly ISettingService _settingService;
        private readonly ITeamService _teamService;
        private readonly IBestWorkerService _bestWorkerService;

        public AboutController(
            ISettingService settingService,
            ITeamService teamService,
            IBestWorkerService bestWorkerService)
        {
            _settingService = settingService;
            _teamService = teamService;
            _bestWorkerService = bestWorkerService;
        }

        public async Task<IActionResult> Index()
        {
            // Məlumatları təhlükəsiz şəkildə al
            List<TeamVM> teams = await _teamService.GetAllAsync() ?? new List<TeamVM>();
            BestWorkerVM best = await _bestWorkerService.GetDataAsync() ?? new BestWorkerVM();

            // Banner üçün təhlükəsiz oxuma
            Dictionary<string, string> settings = _settingService.GetSettings();
            settings.TryGetValue("AboutBanner", out var aboutBanner);
            ViewBag.AboutBanner = aboutBanner ?? "default-about-banner.jpg";

            AboutVM model = new AboutVM
            {
                Teams = teams,
                Best = best
            };

            return View(model);
        }
    }
}
