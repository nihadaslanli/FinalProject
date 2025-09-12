using FinalProjectApp.Services.Interfaces;
using FinalProjectApp.ViewModels.Contact;
using Microsoft.AspNetCore.Mvc;

namespace FinalProjectApp.Controllers
{
    public class ContactController : Controller
    {
        private readonly ISettingService _settingService;
        private readonly IContactService _contactService;

        public ContactController(ISettingService settingService, IContactService contactService)
        {
            _settingService = settingService;
            _contactService = contactService;
        }

        public IActionResult Index()
        {
            Dictionary<string, string> settingDatas = _settingService.GetSettings();

            // Dictionary-dən təhlükəsiz oxumaq üçün TryGetValue istifadə edirik
            settingDatas.TryGetValue("MailOne", out var mailOne);
            settingDatas.TryGetValue("MailTwo", out var mailTwo);
            settingDatas.TryGetValue("PhoneOne", out var phoneOne);
            settingDatas.TryGetValue("PhoneTwo", out var phoneTwo);
            settingDatas.TryGetValue("WeekDays", out var weekDays);
            settingDatas.TryGetValue("Weekends", out var weekEnds);
            settingDatas.TryGetValue("Address", out var address);
            settingDatas.TryGetValue("ContactBanner", out var contactBanner);

            ContactVM model = new()
            {
                MailOne = mailOne ?? "default@mail.com",
                MailTwo = mailTwo ?? "default@mail.com",
                PhoneOne = phoneOne ?? "+0000000000",
                PhoneTwo = phoneTwo ?? "+0000000000",
                WeekDays = weekDays ?? "Mon-Fri 9:00-18:00",
                Weekends = weekEnds ?? "Sat-Sun 10:00-16:00",
                Address = address ?? "Default Address",
                ContactBanner = contactBanner ?? "default-banner.jpg"
            };

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateMessage(ContactMessageCreateVM request)
        {
            if (!ModelState.IsValid)
            {
                return View("Index", request); // Əgər form validation xətası varsa geri qaytarır
            }

            await _contactService.CreateAsync(request);

            TempData["SuccessMessage"] = "Your message has been sent successfully!";
            return RedirectToAction("Index", "Contact");
        }
    }
}
