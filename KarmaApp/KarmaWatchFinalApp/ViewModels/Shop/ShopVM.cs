using KarmaWatchFinalApp.Helpers;
using KarmaWatchFinalApp.ViewModels.Category;
using KarmaWatchFinalApp.ViewModels.Product;

namespace KarmaWatchFinalApp.ViewModels.Shop
{
    public class ShopVM
    {
        public List<CategoryVM> Categories { get; set; }
        public Paginate<ProductVM> Paginate { get; set; }
        public int CategoryId { get; set; }
        public string SearchText { get; set; }
        public string SortValue { get; set; }
        public int Count { get; set; }
    }
}
