using AutoMapper;
using FinalProjectApp.Helpers.Extensions;
using FinalProjectApp.Services.Interfaces;
using FinalProjectApp.ViewModels.Parmufer;
using Microsoft.AspNetCore.Mvc;

namespace FinalProjectApp.Areas.Admin.Controllers
{
	public class ParfumerController : MainController
	{
		private readonly IParfumeService _parfumeService;
		private readonly IMapper _mapper;

		public ParfumerController(IParfumeService parfumeService,IMapper mapper )
		{
			
		    _parfumeService = parfumeService;
			_mapper = mapper;
		}
		public async Task<IActionResult> Index()
		{
			return View(await _parfumeService.GetDataAsync());
		}

		[HttpGet]
		public async Task<IActionResult> Detail(int? id)
		{
			if (id is null) return RedirectToAction("Index", "Error");

			ParfumerVM parfumer = await _parfumeService.GetByIdAsync((int)id);

			if (parfumer is null) return RedirectToAction("Index", "Error");

			return View(parfumer);
		}

		[HttpGet]
		public async Task<IActionResult> Edit(int? id)
		{
			if (id is null) return RedirectToAction("Index", "Error");
			ParfumerVM parfumer = await _parfumeService.GetByIdAsync((int)id);

			if (parfumer is null) return RedirectToAction("Index", "Error");

			ParfumerEditVM parfumerEditVM = _mapper.Map<ParfumerEditVM>(parfumer);

			return View(parfumerEditVM);
		}

		[HttpPost]
		[ValidateAntiForgeryToken]
		public async Task<IActionResult> Edit(int? id, ParfumerEditVM request)
		{
			if (id is null) return RedirectToAction("Index", "Error");

			ParfumerVM dbParfumer = await _parfumeService.GetByIdAsync((int)id);

			if (dbParfumer is null) return RedirectToAction("Index", "Error");


			request.Image = dbParfumer.Image;

			if (!ModelState.IsValid)
			{
				return View(request);

			}

			if (request.Photo is not null)
			{
				if (!request.Photo.CheckFileType("image/"))
				{
					ModelState.AddModelError("Photo", "File can be only image format");
					return View(request);
				}
				if (!request.Photo.CheckFileSize(2048))
				{
					ModelState.AddModelError("Photo", "File size can be max 2048 kb");
					return View(request);
				}
			}


			await _parfumeService.EditAsync(request);

			return RedirectToAction(nameof(Index));
		}
	}
}
