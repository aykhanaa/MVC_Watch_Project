using KarmaWatchFinalApp.Models;
using KarmaWatchFinalApp.ViewModels.Collection;
using KarmaWatchFinalApp.ViewModels.Essence;
using KarmaWatchFinalApp.ViewModels.Product;
using KarmaWatchFinalApp.ViewModels.Slider;

namespace KarmaWatchFinalApp.ViewModels.Home
{
    public class HomeVM
    {
        public List<SliderVM> Sliders { get; set; }
        public List<ProductVM> Products { get; set; }
        public List<EssenceVM> Essences { get; set; }
        public CollectionVM Collection { get; set; }
 
    }
}
