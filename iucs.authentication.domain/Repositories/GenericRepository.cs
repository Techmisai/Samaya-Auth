using iucs.authentication.domain.Data;
using iucs.authentication.domain.Entity.Common;
using iucs.authentication.domain.Entity.Masters;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System.Linq.Expressions;

namespace Iucs.Eduverse.Domain.Repositories
{
    public interface IGenericRepository<T> where T : Base
    {
        Task<T> CreateAsync(T entity);
        Task DeleteAsync(T entity);
        Task<IEnumerable<T>> GetAllAsync(Expression<Func<T, bool>> predicate = null);
        Task<T> GetByIdAsync(Expression<Func<T, bool>> condition);
        Task<T> GetUserByIdAsync(Expression<Func<T, bool>> condition);
        Task<User> GetUserByEmpCode(string empCode);
        Task<IEnumerable<T>> GetUserAllAsync(Expression<Func<T, bool>> predicate = null);
        Task AddRefreshTokenAsync(RefreshToken token);
        Task<RefreshToken?> GetRefreshTokenAsync(string refreshToken, string username);
        Task RevokeRefreshTokenAsync(RefreshToken token);
    }

    public class GenericRepository<T> : IGenericRepository<T> where T : Base
    {
        protected readonly AuthDbContext _dbContext;
        private readonly DbSet<T> _dbSet;
        private readonly ILogger<GenericRepository<T>> _logger;

        public GenericRepository(AuthDbContext dbContext, ILogger<GenericRepository<T>> logger)
        {
            _dbContext = dbContext;
            _dbSet = _dbContext.Set<T>();
            _logger = logger;
        }

        public async Task<T> CreateAsync(T entity)
        {
            try
            {
                await _dbSet.AddAsync(entity);
                await _dbContext.SaveChangesAsync();
                return entity;
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error while saving entity: {ex.Message}");
                throw;
            }
        }
        public async Task DeleteAsync(T entity)
        {
            if (entity == null) throw new ArgumentNullException(nameof(entity));

            _dbSet.Remove(entity);
            await _dbContext.SaveChangesAsync();
        }
        public async Task<IEnumerable<T>> GetAllAsync(Expression<Func<T, bool>> predicate = null)
        {
            try
            {
                IQueryable<T> query = _dbSet.AsNoTracking();

                if (predicate != null)
                {
                    query = query.Where(predicate);
                }

                return await query.ToListAsync();
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }
        
        public async Task<IEnumerable<T>> GetUserAllAsync(Expression<Func<T, bool>> predicate = null)
        {
            try
            {
                if (typeof(T) == typeof(User))
                {
                    var query = _dbContext.Users
                        .Include(u => u.UserPermissions).ThenInclude(p => p.Project)
                        .Include(u => u.Role.RoleModulePermissions).ThenInclude(r => r.Module)
                        .Include(u => u.Role.RoleModulePermissions).ThenInclude(r => r.Permission)
                        .Include(u => u.UserModulePermissions).ThenInclude(m => m.Module)
                        .Include(u => u.UserModulePermissions).ThenInclude(m => m.Permission)
                        .Include(u => u.UserMenuPermissions).ThenInclude(m => m.Permission)
                        .Include(u => u.Role.RoleMenuPermissions).ThenInclude(m => m.Permission)
                        .Include(u => u.Role.RolePermissions).ThenInclude(r => r.Application)
                        .AsNoTracking()
                        .AsQueryable();

                    if (predicate != null)
                    {
                        query = query.Where(predicate as Expression<Func<User, bool>>);
                    }

                    return (IEnumerable<T>)await query.ToListAsync();
                }

                // Non-user fallback
                IQueryable<T> normalQuery = _dbSet.AsNoTracking();

                if (predicate != null)
                {
                    normalQuery = normalQuery.Where(predicate);
                }

                return await normalQuery.ToListAsync();
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }
        
        public async Task<T?> GetByIdAsync(Expression<Func<T, bool>> predicate)
        {
            //return await _dbContext.Set<T>().SingleOrDefaultAsync(predicate);
            return await _dbSet.FirstOrDefaultAsync(predicate);
        }
        public async Task<T> GetUserByIdAsync(Expression<Func<T, bool>> condition)
        {
            try
            {
                return await _dbContext.Set<T>()
                    .Include(u => (u as User)!.UserPermissions)
                        .ThenInclude(up => up.Project)
                    .Include(u => (u as User)!.Role)
                        .ThenInclude(r => r.RoleModulePermissions)
                            .ThenInclude(rmp => rmp.Module)
                    .Include(u => (u as User)!.Role)
                        .ThenInclude(r => r.RoleModulePermissions)
                            .ThenInclude(rmp => rmp.Permission)
                    .Include(u => (u as User)!.UserModulePermissions)
                        .ThenInclude(ump => ump.Module)
                    .Include(u => (u as User)!.UserModulePermissions)
                        .ThenInclude(ump => ump.Permission)
                    .Include(u => (u as User)!.UserMenuPermissions)
                        .ThenInclude(ump => ump.Permission)
                    .Include(u => (u as User)!.Role)
                        .ThenInclude(r => r.RoleMenuPermissions)
                            .ThenInclude(rmp => rmp.Permission)
                    .Include(u => (u as User)!.Role)
                        .ThenInclude(r => r.RolePermissions)
                            .ThenInclude(rp => rp.Application)
                    .AsNoTracking()
                    .FirstOrDefaultAsync(condition);

            }
            catch (Exception ex)
            {
                throw new Exception();
            }
        }
        public async Task<User> GetUserByEmpCode(string empCode)
        {
            try
            {
                return await _dbContext.Users.FirstOrDefaultAsync(u => u.EmpCode == empCode);

            }
            catch (Exception ex)
            {
                throw new Exception();
            }
        }
        public async Task AddRefreshTokenAsync(RefreshToken token)
        {
            _dbContext.RefreshTokens.Add(token);
            await _dbContext.SaveChangesAsync();
        }

        public async Task<RefreshToken?> GetRefreshTokenAsync(string refreshToken, string username)
        {
            return await _dbContext.RefreshTokens
                .FirstOrDefaultAsync(rt => rt.Token == refreshToken && rt.Username == username);
        }

        public async Task RevokeRefreshTokenAsync(RefreshToken token)
        {
            token.IsRevoked = true;
            _dbContext.RefreshTokens.Update(token);
            await _dbContext.SaveChangesAsync();
        }
    }
}