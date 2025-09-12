using FinalProjectApp.ViewModels.BestWorker;

namespace FinalProjectApp.Services.Interfaces
{
	public interface IBestWorkerService
	{
		Task<BestWorkerVM> GetDataAsync();
		Task<BestWorkerVM> GetByIdAsync(int id);
		Task EditAsync(BestWorkerEditVM request);
	}
}
