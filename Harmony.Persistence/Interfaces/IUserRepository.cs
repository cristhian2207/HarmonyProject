using Harmony.Persistence.BaseRepository;
using Harmony.Persistence.Entity.Entities;

namespace Harmony.Persistence.Interfaces
{
    public interface IUserRepository : IBaseRepository<Users>
    {
        Users LogIn(Users vm);
    }
}
