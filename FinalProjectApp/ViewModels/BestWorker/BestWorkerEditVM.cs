using System.ComponentModel.DataAnnotations;

namespace FinalProjectApp.ViewModels.BestWorker
{
    public class BestWorkerEditVM
    {
        public int Id { get; set; }
        [Required]
        public string Title { get; set; }
        [Required]
        public string Description { get; set; }
    }
}
