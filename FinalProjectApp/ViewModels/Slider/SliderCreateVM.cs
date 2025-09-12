using System.ComponentModel.DataAnnotations;

namespace FinalProjectApp.ViewModels.Slider

{
    public class SliderCreateVM
    {
        [Required]
        public string Title { get; set; }
        [Required]
        public IFormFile Photo { get; set; }
    }
}
