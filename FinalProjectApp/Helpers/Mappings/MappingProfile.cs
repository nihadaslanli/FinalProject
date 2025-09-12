using AutoMapper;
using FinalProjectApp.Models;
using FinalProjectApp.ViewModels.BestWorker;
using FinalProjectApp.ViewModels.Blog;
using FinalProjectApp.ViewModels.Category;
using FinalProjectApp.ViewModels.Collection;
using FinalProjectApp.ViewModels.Contact;
using FinalProjectApp.ViewModels.Essence;
using FinalProjectApp.ViewModels.Parmufer;
using FinalProjectApp.ViewModels.Product;
using FinalProjectApp.ViewModels.Setting;
using FinalProjectApp.ViewModels.Slider;
using FinalProjectApp.ViewModels.Subscribe;
using FinalProjectApp.ViewModels.Team;

namespace FinalProjectApp.Helpers.Mappings
{
	public class MappingProfile :Profile
	{
		public MappingProfile()
		{
			CreateMap<Slider, SliderVM>();
			CreateMap<Collection, CollectionVM>();
			CreateMap<Essence, EssenceVM>();
			CreateMap<Blog, BlogVM>();
			CreateMap<Parfumer, ParfumerVM>();
			CreateMap<Team, TeamVM>();
			CreateMap<BestWorker, BestWorkerVM>();
			CreateMap<Category, CategoryVM>();
			CreateMap<CategoryCreateVM, Category>();
			CreateMap<CategoryVM, CategoryEditVM>();
			CreateMap<CategoryEditVM, Category>();
			CreateMap<SubscribeCreateVM, Subscribe>();
			CreateMap<ContactMessageCreateVM, ContactMessage>();


			CreateMap<Product, ProductVM>().ForMember(dest => dest.CategoryName, opt => opt.MapFrom(src => src.Category.Name))
										   .ForMember(dest => dest.Image, opt => opt.MapFrom(src => src.Images.FirstOrDefault(m => m.IsMain).Image));
			CreateMap<Product, ProductDetailVM>().ForMember(dest => dest.CategoryName, opt => opt.MapFrom(src => src.Category.Name))
							  .ForMember(dest => dest.Images, opt => opt.MapFrom(src => src.Images));
			CreateMap<ProductCreateVM, Product>();
			CreateMap<ProductEditVM, Product>();
			CreateMap<SliderCreateVM, Slider>();
			CreateMap<SliderEditVM, Slider>();
			CreateMap<SliderVM, SliderEditVM>();
			CreateMap<EssenceCreateVM, Essence>();
			CreateMap<EssenceVM, EssenceEditVM>();
			CreateMap<EssenceEditVM, Essence>();

			CreateMap<CollectionVM, CollectionEditVM>();
			CreateMap<CollectionEditVM, Collection>();
			CreateMap<BlogCreateVM, Blog>();
			CreateMap<BlogVM, BlogEditVM>();
			CreateMap<BlogEditVM, Blog>();
			CreateMap<ParfumerVM, ParfumerEditVM>();
			CreateMap<ParfumerEditVM, Parfumer>();
			CreateMap<BestWorkerVM, BestWorkerEditVM>();
			CreateMap<BestWorkerEditVM, BestWorker>();
			CreateMap<TeamCreateVM, Team>();
			CreateMap<TeamVM, TeamEditVM>();
			CreateMap<TeamEditVM, Team>();
			CreateMap<SettingEditVM, Setting>();
			CreateMap<ContactMessage, ContactMessageVM>();
			CreateMap<Subscribe, SubscribeVM>();
		}
	}
}
