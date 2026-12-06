using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using TravelPlaces11.Services.Contracts;
using TravelPlaces11.Services.DTOs.Places;
using TravelPlaces11.Services.DTOs.Lookups;
using TravelPlaces11.ViewModels.Places;
using AutoMapper;

namespace TravelPlaces11.Controllers
{
    public class PlaceController : Controller
    {
        private readonly IPlaceService _placeService;
        private readonly ILookupService _lookupService;
        private readonly IMapper _mapper;

        public PlaceController(
            IPlaceService placeService,
            ILookupService lookupService,
            IMapper mapper)
        {
            _placeService = placeService;
            _lookupService = lookupService;
            _mapper = mapper;
        }

        public async Task<IActionResult> Index(string? searchName, int? placeTypeId)
        {
            var model = new PlacesIndexViewModel
            {
                SearchName = searchName,
                PlaceTypeId = placeTypeId,
                Places = await _placeService.GetAllAsync(searchName, placeTypeId),
                PlaceTypes = ToSelectList(await _lookupService.GetPlaceTypesAsync())
            };

            return View(model);
        }

        public async Task<IActionResult> Details(int id)
        {
            var place = await _placeService.GetDetailsAsync(id);

            if (place == null)
            {
                return NotFound();
            }

            var model = new PlaceDetailsViewModel
            {
                Place = place,
                NewReview = new CreateReviewViewModel
                {
                    TravelPlaceId = id,
                    Rating = 5,
                    VisitDate = DateTime.Today
                }
            };

            return View(model);
        }

        [HttpGet]
        public async Task<IActionResult> Create()
        {
            var model = new CreatePlaceViewModel();
            await FillCreateLists(model);

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CreatePlaceViewModel model)
        {
            if (!ModelState.IsValid)
            {
                await FillCreateLists(model);
                return View(model);
            }

            if (await _placeService.PlaceExistsAsync(model.Name, model.AreaId!.Value))
            {
                ModelState.AddModelError(
                    nameof(model.Name),
                    "В тази област вече има място с това име.");

                await FillCreateLists(model);
                return View(model);
            }

            var dto = _mapper.Map<CreatePlaceDto>(model);

            await _placeService.CreateAsync(dto);

            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AddReview([Bind(Prefix = "NewReview")] CreateReviewViewModel model)
        {
            if (!ModelState.IsValid)
            {
                var place = await _placeService.GetDetailsAsync(model.TravelPlaceId);

                if (place == null)
                {
                    return NotFound();
                }

                return View(nameof(Details), new PlaceDetailsViewModel { Place = place, NewReview = model });
            }

            var dto = _mapper.Map<CreateReviewDto>(model);

            var added = await _placeService.AddReviewAsync(dto);

            if (!added)
            {
                return NotFound();
            }

            return RedirectToAction(nameof(Details), new { id = model.TravelPlaceId });
        }
        [HttpPost]
        private async Task FillCreateLists(CreatePlaceViewModel model)
        {
            model.Areas = ToSelectList(await _lookupService.GetAreasAsync());
            model.PlaceTypes = ToSelectList(await _lookupService.GetPlaceTypesAsync());
        }

        private static List<SelectListItem> ToSelectList(List<LookupDto> items)
        {
            return items
                .Select(i => new SelectListItem(i.Name, i.Id.ToString()))
                .ToList();
        }
    }
}
