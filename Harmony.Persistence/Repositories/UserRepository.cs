using Harmony.Persistence.BaseRepository;
using Harmony.Persistence.Context;
using Harmony.Persistence.Entity.Entities;
using Harmony.Persistence.Interfaces;

namespace Harmony.Persistence.Repositories
{
    public class UserRepository : BaseRepository<Users> , IUserRepository
    {
        private readonly HarmonyContext _context;
        public UserRepository(HarmonyContext context) : base(context) { _context = context; }
        
        public Users LogIn(Users vm)
        {
            Users user = _context.Users
                .FirstOrDefault(u => u.UserName == vm.UserName && u.Password == vm.Password);
            return user;
        }


    }

}
