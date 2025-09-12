using System.ComponentModel.DataAnnotations;

namespace FinalProjectApp.ViewModels.Setting
{
    public class SettingEditVM
    {
        public int Id { get; set; }
        public string Key { get; set; }
     
        public string Value { get; set; }
        public IFormFile Photo { get; set; }
    }
}
