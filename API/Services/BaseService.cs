namespace API.Services;

public class BaseService<T> : IBaseRepository<T> where T : BaseEntity
{
    private readonly ESawabContext _context;
    private DbSet<T> entities;

    public BaseService(ESawabContext context)
    {
        _context = context;
        entities = context.Set<T>();
    }
    public IQueryable<T> GetAll()
    {
        try
        {
            return entities.AsNoTracking();

        }
        catch (Exception ex)
        {
            APILogger.WriteLog(ex);
            return null;
        }

    }

    public async Task<T> GetbyId(int id)
    {
        try
        {
            return await entities.FindAsync(id);
        }
        catch (Exception ex)
        {
            APILogger.WriteLog(ex);
            return null;
        }
    }

    public IQueryable<T> GetByCondition(Expression<Func<T, bool>> expression)
    {
        try
        {
            return entities.Where(expression).AsNoTracking();
        }
        catch (Exception ex)
        {
            APILogger.WriteLog(ex);
            return null;
        }
    }

    public Task<T> GetSingleByCondition(Expression<Func<T, bool>> expression)
    {
        try
        {
            return entities.Where(expression).AsNoTracking().FirstOrDefaultAsync();
        }
        catch (Exception ex)
        {
            APILogger.WriteLog(ex);
            return null;
        }
    }

    public bool GetBooleanByCondition(Expression<Func<T, bool>> expression)
    {
        try
        {
            return entities.Any(expression);
        }
        catch (Exception ex)
        {
            APILogger.WriteLog(ex);
            return false;
        }
    }

    public async Task Create(T entity)
    {
        try
        {
            if (entity == null)
            {
                throw new ArgumentNullException("entity required");
            }

            entity.CreatedDate = DateTime.Now;

            await entities.AddAsync(entity);
            await _context.SaveChangesAsync();
        }
        catch (Exception ex)
        {
            APILogger.WriteLog(ex);
        }
    }

    public async Task CreateDetail(List<T> entity)
    {
        try
        {
            if (entity == null)
            {
                throw new ArgumentNullException("entity required");
            }

            entity.ForEach(x => x.CreatedDate = DateTime.Now);

            await entities.AddRangeAsync(entity);
            await _context.SaveChangesAsync();
        }
        catch (Exception ex)
        {
            APILogger.WriteLog(ex);
        }
    }

    public async Task Update(T entity)
    {
        try
        {
            if (entity == null || entity.Id == 0)
            {
                throw new ArgumentNullException("entity required");
            }

            entity.UpdatedDate = DateTime.Now;

            entities.Attach(entity);
            _context.Entry(entity).State = EntityState.Modified;
            await _context.SaveChangesAsync();
        }
        catch (Exception ex)
        {
            APILogger.WriteLog(ex);
        }
    }

    public async Task UpdateDetail(List<T> EntitiesCollection)
    {
        try
        {
            if (EntitiesCollection == null)
            {
                throw new ArgumentNullException("entity required");
            }
            EntitiesCollection.ForEach(x => x.UpdatedDate = DateTime.Now);

            entities.UpdateRange(EntitiesCollection);
            await _context.SaveChangesAsync();
        }
        catch (Exception ex)
        {
            APILogger.WriteLog(ex);
        }
    }

    public async Task UpdateById(T entity)
    {
        try
        {
            if (entity == null)
            {
                throw new ArgumentNullException("entity required");
            }
            entities.Update(entity);
            await _context.SaveChangesAsync();
        }
        catch (Exception ex)
        {
            APILogger.WriteLog(ex);
        }
    }

    public async Task<T> GetLastSavedRecord()
    {
        try
        {
            return await entities.AsNoTracking().OrderBy(x => x.Id).LastOrDefaultAsync();
        }
        catch (Exception ex)
        {
            APILogger.WriteLog(ex);
            return null;
        }
    }

    public async Task<T> GetById(int id)
    {
        try
        {
            return await entities.FindAsync(id);
        }
        catch (Exception ex)
        {
            APILogger.WriteLog(ex);
            return null;
        }
    }

}
