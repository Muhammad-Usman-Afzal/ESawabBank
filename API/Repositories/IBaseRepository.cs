namespace API.Repositories;

public interface IBaseRepository<T> where T : BaseEntity
{
    IQueryable<T> GetAll();
    Task<T> GetById(int id);
    Task Create(T entity);
    Task Update(T entity);
    Task UpdateDetail(List<T> EntitiesCollection);
    Task CreateDetail(List<T> entity);
    Task UpdateById(T entity);
    Task<T> GetLastSavedRecord();
    bool GetBooleanByCondition(Expression<Func<T, bool>> expression);
    IQueryable<T> GetByCondition(Expression<Func<T, bool>> expression);
    Task<T> GetSingleByCondition(Expression<Func<T, bool>> expression);
}
