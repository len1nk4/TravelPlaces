using AutoMapper;
using TravelPlaces11.Services.DTOs.Places;
using TravelPlaces11.ViewModels.Places;

namespace TravelPlaces11.Mappings
{
    public class WebProfile : Profile
    {
        public WebProfile()
        {
            CreateMap<CreatePlaceViewModel, CreatePlaceDto>()
                .ReverseMap();

            CreateMap<CreateReviewViewModel, CreateReviewDto>()
                .ReverseMap();
        }
    }
}