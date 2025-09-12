using FinalProjectApp.Models;
using FinalProjectApp.ViewModels.Setting;

namespace FinalProjectApp.Services.Interfaces
{
	public interface ISettingService
	{
		Dictionary<string, string> GetSettings();
		Task<List<Setting>> GetAllAsync();

		Task<Setting> GetByIdAsync(int id);
		Task EditAsync(SettingEditVM setting);
	}
}
