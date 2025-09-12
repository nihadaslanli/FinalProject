using System.ComponentModel.DataAnnotations;

namespace FinalProjectApp.ViewModels.Subscribe
{
    public class SubscribeCreateVM
    {
        public int Id { get; set; }

        [Required]
        [DataType(DataType.EmailAddress)]
        public string Email { get; set; }
    }
}
