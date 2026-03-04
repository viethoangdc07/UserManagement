using AutoMapper;
using UserManagementAPI.Domain.Entities;

public class UserProfile : Profile
{
    public UserProfile()
    {
        CreateMap<User, UserDto>();


    }
}