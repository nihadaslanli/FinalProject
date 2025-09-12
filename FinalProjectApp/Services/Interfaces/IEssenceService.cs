using FinalProjectApp.ViewModels.Essence;

namespace FinalProjectApp.Services.Interfaces
{
	public interface IEssenceService
	{
		Task CreateAsync(EssenceCreateVM request);
		Task<List<EssenceVM>> GetAllAsync();
		Task<EssenceVM> GetByIdAsync(int id);
		Task EditAsync(EssenceEditVM request);
		Task DeleteAsync(int id);
	}
}
