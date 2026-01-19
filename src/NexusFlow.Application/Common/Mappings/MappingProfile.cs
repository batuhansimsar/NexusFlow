using AutoMapper;
using NexusFlow.Application.Common.DTOs;
using NexusFlow.Domain.Entities;

namespace NexusFlow.Application.Common.Mappings;

public class MappingProfile : Profile
{
    public MappingProfile()
    {
        CreateMap<User, UserDto>();
        
        CreateMap<Message, MessageDto>()
            .ForMember(dest => dest.ReadByCount,
                opt => opt.MapFrom(src => src.ReadReceipts.Count))
            .ForMember(dest => dest.IsReadByCurrentUser,
                opt => opt.Ignore()); // Will be set manually based on current user
        
        CreateMap<Room, RoomDto>()
            .ForMember(dest => dest.Members,
                opt => opt.MapFrom(src => src.Members.Select(m => m.User)))
            .ForMember(dest => dest.LastMessage,
                opt => opt.MapFrom(src => src.Messages.OrderByDescending(m => m.SentAt).FirstOrDefault()))
            .ForMember(dest => dest.UnreadCount,
                opt => opt.Ignore()); // Will be calculated based on current user
    }
}
