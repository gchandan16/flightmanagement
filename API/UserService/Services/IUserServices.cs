using UserService.DTO;

namespace UserService.Services
{
    public interface IUserServices
    {
        public UserDto GetByUsername(string username);
    }
}
