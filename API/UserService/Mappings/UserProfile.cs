using AutoMapper;
using UserService.Models;
using UserService.DTO;
namespace UserService.Mappings
{
    public class UserProfile:Profile
    {
        public UserProfile()
        {
            //Model to DTO
            CreateMap<User, UserDto>();
            CreateMap<UserDto, User>();
        }
    }
}
