using AutoMapper;
using KarmaWatchFinalApp.Helpers.Extensions;
using KarmaWatchFinalApp.Services;
using KarmaWatchFinalApp.Services.Interfaces;
using KarmaWatchFinalApp.ViewModels.Blog;
using KarmaWatchFinalApp.ViewModels.Essence;
using Microsoft.AspNetCore.Mvc;


namespace KarmaWatchFinalApp.Areas.Admin.Controllers
{
    public class EssenceController : MainController
    {
        private readonly IEssenceService _essenceService;
		private readonly IMapper _mapper;
		public EssenceController(IEssenceService essenceService, IMapper mapper)
        {
            _essenceService = essenceService;
            _mapper = mapper;
        }

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            return View(await _essenceService.GetAllAsync());
        }


        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(EssenceCreateVM request)

        {
            if (!ModelState.IsValid)
            {
                return View(request);
            }

            if (!request.Photo.CheckFileType("image/"))
            {
                ModelState.AddModelError("Photo", "File can be only image format");
                return View();
            }

            if (!request.Photo.CheckFileSize(2048))
            {
                ModelState.AddModelError("Photo", "File size can be max 2048 kb");
                return View();
            }

            await _essenceService.CreateAsync(request);

            return RedirectToAction(nameof(Index));
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            await _essenceService.DeleteAsync(id);
            return RedirectToAction(nameof(Index));
        }


        [HttpGet]
        public async Task<IActionResult> Detail(int? id)
        {
            if (id is null) return RedirectToAction("Index", "Error");

            EssenceVM essence = await _essenceService.GetByIdAsync((int)id);

            if (essence is null) return RedirectToAction("Index", "Error");

            return View(essence);
        }

		[HttpGet]
		public async Task<IActionResult> Edit(int? id)
		{
			if (id is null) return RedirectToAction("Index", "Error");

			EssenceVM essence = await _essenceService.GetByIdAsync((int)id);

			if (essence is null) return RedirectToAction("Index", "Error");

			EssenceEditVM essenceEditVM = _mapper.Map<EssenceEditVM>(essence);

			return View(essenceEditVM);
		}

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int? id, EssenceEditVM request)
        {
            if (id is null) return RedirectToAction("Index", "Error");

            EssenceVM dbEssence = await _essenceService.GetByIdAsync((int)id);

            if (dbEssence is null) return RedirectToAction("Index", "Error");


            request.Image = dbEssence.Image;

            if (!ModelState.IsValid)
            {
                return View(request);

            }

            if (request.Photo is not null)
            {
                if (!request.Photo.CheckFileType("image/"))
                {
                    ModelState.AddModelError("Photo", "File can be only image format");
                    return View(request);
                }
                if (!request.Photo.CheckFileSize(2048))
                {
                    ModelState.AddModelError("Photo", "File size can be max 2048 kb");
                    return View(request);
                }
            }


            await _essenceService.EditAsync(request);

            return RedirectToAction(nameof(Index));
        }
    }
}
