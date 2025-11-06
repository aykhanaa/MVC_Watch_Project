using AutoMapper;
using KarmaWatchFinalApp.Models;
using KarmaWatchFinalApp.ViewModels.BestWorker;
using KarmaWatchFinalApp.ViewModels.Blog;
using KarmaWatchFinalApp.ViewModels.Category;
using KarmaWatchFinalApp.ViewModels.Collection;
using KarmaWatchFinalApp.ViewModels.Contact;
using KarmaWatchFinalApp.ViewModels.Essence;
using KarmaWatchFinalApp.ViewModels.Product;
using KarmaWatchFinalApp.ViewModels.Reapir;
using KarmaWatchFinalApp.ViewModels.Setting;
using KarmaWatchFinalApp.ViewModels.Slider;
using KarmaWatchFinalApp.ViewModels.Subscribe;
using KarmaWatchFinalApp.ViewModels.Team;

namespace KarmaWatchFinalApp.Helpers.Mappings
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            CreateMap<Slider, SliderVM>();
            CreateMap<Collection, CollectionVM>();
            CreateMap<Essence, EssenceVM>();
            CreateMap<Blog, BlogVM>();
            CreateMap<Repair, RepairVM>();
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
            CreateMap<RepairVM, RepairEditVM>();
            CreateMap<RepairEditVM, Repair>();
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
