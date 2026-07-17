using GymManagement.DAL.Data.DBContexts;
using GymManagement.DAL.Data.Models;
using GymManagement.DAL.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace GymManagement.DAL.Repositories.Classes
{
    public class GenericRepository<TEntity> : IGenericRepository<TEntity> where TEntity : BaseEntity, new()
    {
        private readonly GymDbContext _dbContext;
        private readonly DbSet<TEntity> _Set;
        public GenericRepository(GymDbContext dbContext)
        {
            _dbContext = dbContext;
            _Set = _dbContext.Set<TEntity>();

        }
        public void Add(TEntity entity)
        {
            _Set.Add(entity);
        }
        public void Update(TEntity entity)
        {
            _Set.Update(entity);
        }
        public void Delete(TEntity entity)
        {
            _Set.Remove(entity);
        }
        public Task<bool> AnyAsync(Expression<Func<TEntity, bool>> predicate, CancellationToken ct = default)
        {
            return _Set.AsNoTracking().AnyAsync(predicate, ct);
        }



        public async Task<TEntity?> FirstOrDefaultAsync(Expression<Func<TEntity, bool>> predicate, bool tracking = false, CancellationToken cancellation = default)
        {
            IQueryable<TEntity> query = tracking?_Set:_Set.AsNoTracking();

            return await query.FirstOrDefaultAsync(predicate, cancellation);
        }

        public async Task<IEnumerable<TEntity>> GetAllAsync(Expression<Func<TEntity, bool>>? predicate, bool tracking = false, CancellationToken ct = default)
        {
            IQueryable<TEntity> query = tracking ? _Set : _Set.AsNoTracking();
            return await query.ToListAsync(ct);
        }


        public async Task<TEntity?> GetByIdAsync(int id, CancellationToken ct = default)
        {
            return await _Set.FindAsync(id, ct);
        }

        public async Task<int> CountAsync(Expression<Func<TEntity, bool>>? predicate, CancellationToken ct)
        {
            return predicate == null? 
                await _Set.AsNoTracking().CountAsync(ct)
                :await _Set.AsNoTracking().CountAsync(predicate, ct);
        }
    }
}
