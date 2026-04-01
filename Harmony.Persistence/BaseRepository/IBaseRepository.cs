namespace Harmony.Persistence.BaseRepository
{
    public interface IBaseRepository <T> where T : class
    {
        List<T> GetAll();
        T GetById(int Id);
        void Remove(T entity);
        void Update(T entity, int Id);
        T Add(T entity);
        List<T> GetAllWithInclude(List<string> properties);
    }
}
