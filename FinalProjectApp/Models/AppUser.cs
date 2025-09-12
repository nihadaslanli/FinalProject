using Microsoft.AspNetCore.Identity;

namespace FinalProjectApp.Models
{
	public class AppUser : IdentityUser
	{
		public  string FullName { get; set; }
	}
}
