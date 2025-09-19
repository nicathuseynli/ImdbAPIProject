using AutoMapper;
using Watchlist.Application.DTOs;
using Watchlist.Domain.Entities;

namespace Watchlist.Application.Mapping;

public class MappingProfile : Profile
{
    public MappingProfile()
    {
        CreateMap<WatchlistItem, WatchlistItemResponse>();
        CreateMap<AddWatchlistItemRequest, WatchlistItem>()
            .ForMember(dest => dest.AddedDate, opt => opt.MapFrom(_ => DateTime.UtcNow))
            .ForMember(dest => dest.IsWatched, opt => opt.MapFrom(_ => false));
    }
}
