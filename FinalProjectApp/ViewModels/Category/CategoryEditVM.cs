using System.ComponentModel.DataAnnotations;

namespace FinalProjectApp.ViewModels.Category
{
    public class CategoryEditVM
    {
        public int Id { get; set; }

        public string Name { get; set; }
        public IFormFile Photo { get; set; }
        public string Image { get; set; }
    }
}
