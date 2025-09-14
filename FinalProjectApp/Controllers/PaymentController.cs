using FinalProjectApp.Data;
using FinalProjectApp.Helpers.Extensions;
using FinalProjectApp.ViewModels.Shop;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Stripe;
using Stripe.Checkout;

namespace FinalProjectApp.Controllers
{
    public class PaymentController : Controller
    {
        // Cart view-un göstərilməsi
        public IActionResult Cart()
        {
            var basket = HttpContext.Session.Get<List<BasketDetailVM>>("basket") ?? new List<BasketDetailVM>();
            return View(basket);
        }

        // Stripe Checkout session
        [HttpPost]
        [IgnoreAntiforgeryToken]
        public async Task<IActionResult> CreateCheckoutSession()
        {
            var basket = HttpContext.Session.Get<List<BasketDetailVM>>("basket");
            if (basket == null || !basket.Any())
                return BadRequest("Basket is empty");

            // Stripe line items
            var lineItems = basket.Select(item => new SessionLineItemOptions
            {
                PriceData = new SessionLineItemPriceDataOptions
                {
                    UnitAmountDecimal = item.Price * 100,
                    Currency = "usd",
                    ProductData = new SessionLineItemPriceDataProductDataOptions
                    {
                        Name = item.Name
                    }
                },
                Quantity = item.Count
            }).ToList();

            var options = new SessionCreateOptions
            {
                PaymentMethodTypes = new List<string> { "card" },
                Mode = "payment",
                LineItems = lineItems,
                SuccessUrl = Url.Action("PaymentSuccess", "Payment", null, Request.Scheme),
                CancelUrl = Url.Action("Cancel", "Payment", null, Request.Scheme)
            };

            try
            {
                var service = new SessionService();
                var session = await service.CreateAsync(options);

                // AJAX üçün URL-i qaytarır
                return Ok(session.Url);
            }
            catch (Exception ex)
            {
                return BadRequest($"Stripe error: {ex.Message}");
            }
        }

        public IActionResult PaymentSuccess()
        {
            // Basket-i təmizlə
            HttpContext.Session.Remove("basket");
            ViewBag.Message = "✅ Payment successful!";
            return RedirectToAction("Index", "Home");
        }

        public IActionResult Cancel()
        {
            ViewBag.Message = "❌ Payment canceled!";
            return View();
        }
    }
}
