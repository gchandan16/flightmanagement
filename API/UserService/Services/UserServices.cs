using AutoMapper;
using UserService.DTO;
using UserService.Models;

namespace UserService.Services
{
    public class UserServices : IUserServices
    {
        private readonly UserDbContext _context;
        private readonly IMapper _mapper;
        public UserServices(UserDbContext context,IMapper mapper)
        {
            _context = context;
            _mapper= mapper;
        }
        public UserDto GetByUsername(string username)
        {
            var user = _context.Users.FirstOrDefault(x => x.Username == username);
            return  _mapper.Map<UserDto>(user);
        }
    }
}
