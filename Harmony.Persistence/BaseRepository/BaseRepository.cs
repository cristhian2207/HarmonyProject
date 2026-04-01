using Harmony.Persistence.Context;
using Microsoft.EntityFrameworkCore;

namespace Harmony.Persistence.BaseRepository
{
    public class BaseRepository <T> : IBaseRepository<T> where T : class
    {
        private readonly HarmonyContext _context;
        private DbSet<T> _entities;

        public BaseRepository(HarmonyContext context)
        {
            _context = context;
            _entities = _context.Set<T>();
        }

        public virtual List<T> GetAll()
        {
            return _context.Set<T>().ToList();
        }

        public virtual List<T> GetAllWithInclude(List<string> property)
        {
            var query = _context.Set<T>().AsQueryable();

            foreach (var properties in property)
            {
                query = query.Include(properties);
            }

            return query.ToList();
        }

        public virtual T GetById(int Id)
        {
            return _context.Set<T>().Find(Id);
        }

        public virtual void Remove(T entity)
        {
            _context.Set<T>().Remove(entity);
            _context.SaveChangesAsync();
        }

        public virtual void Update(T entity, int Id)
        {
            T entry = _context.Set<T>().Find(Id);
            _context.Entry(entry).CurrentValues.SetValues(entity);
            _context.SaveChanges();
        }

        public virtual T Add(T entity)
        {
            _context.Set<T>().Add(entity);
            _context.SaveChanges();
            return entity;
        }
    }
}