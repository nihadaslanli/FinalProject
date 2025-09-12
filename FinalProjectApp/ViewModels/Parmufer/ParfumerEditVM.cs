using System.ComponentModel.DataAnnotations;

namespace FinalProjectApp.ViewModels.Parmufer
{
	public class ParfumerEditVM
	{
		public int Id { get; set; }
		
		public string Title { get; set; }
		
		public string Description { get; set; }
		public IFormFile Photo { get; set; }
		public string Image { get; set; }
	}
}
