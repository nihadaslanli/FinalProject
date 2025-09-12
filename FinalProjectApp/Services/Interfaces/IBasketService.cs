using FinalProjectApp.Helpers.Responses;
using FinalProjectApp.Models;
using FinalProjectApp.ViewModels.Product;
using FinalProjectApp.ViewModels.Shop;

namespace FinalProjectApp.Services.Interfaces
{
	public interface IBasketService
	{
		void AddBasket(int id, ProductVM product);
		int GetCount();
		Task<List<BasketDetailVM>> GetBasketDatasAsync();
		Task<CountPlusAndMinus> PlusIcon(int id);
		Task<CountPlusAndMinus> MinusIcon(int id);
		Task<DeleteBasketItemResponse> DeleteItem(int id);
		List<BasketVM> GetDatasFromCoockies();
		Task<Basket> GetByUserIdAsync(string userId);
		Task<List<BasketProduct>> GetAllByBasketIdAsync(int? basketId);
	}
}
