using FinalProjectApp.ViewModels.Parmufer;

namespace FinalProjectApp.Services.Interfaces
{
	public interface IParfumeService
	{
		Task<ParfumerVM> GetDataAsync();
		Task<ParfumerVM> GetByIdAsync(int id);
		Task EditAsync(ParfumerEditVM request);
	}
}
