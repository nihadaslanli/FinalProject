

using FinalProjectApp.ViewModels.Collection;
using FinalProjectApp.ViewModels.Essence;
using FinalProjectApp.ViewModels.Product;
using FinalProjectApp.ViewModels.Slider;

namespace FinalProjectApp.ViewModels.Home
{
    public class HomeVM
    {
        public List<SliderVM> Sliders { get; set; }
        public List<ProductVM> Products { get; set; }
        public List<EssenceVM> Essences { get; set; }
        public CollectionVM Collection { get; set; }
 
    }
}
