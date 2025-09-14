using AutoMapper;
using FinalProjectApp.Services.Interfaces;
using FinalProjectApp.ViewModels.BestWorker;
using Microsoft.AspNetCore.Mvc;

namespace FinalProjectApp.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class BestWorkerController : MainController
    {
        private readonly IBestWorkerService _bestWorkerService;
        private readonly IMapper _mapper;

        public BestWorkerController(IBestWorkerService bestWorkerService, IMapper mapper)
        {
            _bestWorkerService = bestWorkerService;
            _mapper = mapper;
        }

        public async Task<IActionResult> Index()
        {
            var workers = await _bestWorkerService.GetDataAsync();
            return View(workers);
        }

        public async Task<IActionResult> Detail(int? id)
        {
            if (id is null) return RedirectToAction("Index", "Error");

            var bestWorker = await _bestWorkerService.GetByIdAsync((int)id);
            if (bestWorker is null) return RedirectToAction("Index", "Error");

            return View(bestWorker);
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int? id)
        {
            if (id is null) return RedirectToAction("Index", "Error");

            var bestWorker = await _bestWorkerService.GetByIdAsync((int)id);
            if (bestWorker is null) return RedirectToAction("Index", "Error");

            var bestWorkerEditVM = _mapper.Map<BestWorkerEditVM>(bestWorker);
            return View(bestWorkerEditVM);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int? id, BestWorkerEditVM request)
        {
            if (id is null) return RedirectToAction("Index", "Error");

            var dbBestWorker = await _bestWorkerService.GetByIdAsync((int)id);
            if (dbBestWorker is null) return RedirectToAction("Index", "Error");

            if (!ModelState.IsValid)
            {
                return View(request);
            }

            await _bestWorkerService.EditAsync((int)id, request);

            return RedirectToAction(nameof(Index));
        }
    }
}
