using Domain.Abstractions.Repositories;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Persistence.EFC.Repositories
{
    //Basimplementation av CRUD-logik.
    public abstract class RepositoryBase<TModel, TId, TEntity, TContext>(TContext context) : IRepositoryBase<TModel, TId> where TEntity : class where TContext : DbContext
    {
        protected abstract TEntity ToEntity(TModel model);
        protected abstract TModel ToModel(TEntity entity);

        protected readonly TContext _context = context;
        protected DbSet<TEntity> Set => _context.Set<TEntity>();

        public virtual async Task<TModel?> CreateAsync(TModel model, CancellationToken ct = default)
        {
            try
            {
                var entity = ToEntity(model);
                await Set.AddAsync(entity, ct);
                await _context.SaveChangesAsync(ct);
                return ToModel(entity);
            }
            catch
            {
                return default;
            }
        }

        public virtual async Task<bool> DeleteAsync(TId id, CancellationToken ct = default)
        {
            try
            {
                var entity = await Set.FindAsync([id], ct);
                if (entity is null)
                    return false;

                Set.Remove(entity);
                await _context.SaveChangesAsync(ct);
                return true;
            }
            catch
            {
                return false; 
            }
        }

        public virtual async Task<IReadOnlyList<TModel>> GetAllAsync(CancellationToken ct = default)
        {
            var entities = await Set.ToListAsync(ct);
            return [..entities.Select(ToModel)];
        }

        public virtual async Task<TModel?> GetByIdAsync(TId id, CancellationToken ct = default)
        {
            var entity = await Set.FindAsync(id, ct);
            return entity is null ? default : ToModel(entity);
        }

        public virtual async Task<TModel?> UpdateAsync(TId id, TModel updateModel, CancellationToken ct = default)
        {
            try
            {
                var entity = await Set.FindAsync([id], ct);
                if (entity is null)
                    return default;

                var updatedEntity = ToEntity(updateModel);

                _context.Entry(entity).CurrentValues.SetValues(updatedEntity);
                await _context.SaveChangesAsync(ct);
                return ToModel(entity);
            }
            catch
            {
                return default; 
            }
        }
    }
}
