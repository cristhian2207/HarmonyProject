using Harmony.Persistence.Entity.Entities;
using Harmony.Persistence.Interfaces;

namespace Harmony.Persistence.Repositories
{
    public class UserRepositoryMock : IUserRepository
    {
        List<Users> users = new();
        public Users Add(Users entity)
        {
            users.Add(entity);
            return users.Last();
        }


        public List<Users> GetAll() => users;

        public List<Users> GetAllWithInclude(List<string> properties) => users.Where(_ => _.Name.Contains(properties.FirstOrDefault())).ToList();

        public Users GetById(int Id) => users.Find(_ => _.Id.Equals(Id));

        public Users LogIn(Users vm) => users.FirstOrDefault(u => u.UserName == vm.UserName && u.Password == vm.Password);

        public void Remove(Users entity) => users.Remove(entity);

        public void Update(Users entity, int Id) => users[Id] = entity;
    }
}
