using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using iucs.authentication.domain.Data;
using iucs.authentication.domain.Entity.Masters;
using Iucs.Eduverse.Domain.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace iucs.authentication.domain.Repositories
{
    public interface IRoleModuleRepository : IGenericRepository<RoleModulePermission>
    {
        Task UpdateAsync(RoleModulePermission roleModulePermission);
        Task<RoleModulePermission> AddAsync(RoleModulePermission entity);
        Task DeleteRoleModulesAsync(IEnumerable<RoleModulePermission> roleModules);
    }
    public class RoleModuleRepository : GenericRepository<RoleModulePermission>, IRoleModuleRepository
    {
        public RoleModuleRepository(AuthDbContext dbContext, ILogger<GenericRepository<RoleModulePermission>> logger) : base(dbContext, logger)
        {
        }

        public async Task UpdateAsync(RoleModulePermission roleModulePermission)
        {
            _dbContext.Update<RoleModulePermission>(roleModulePermission);

            await _dbContext.SaveChangesAsync();
        }

        public async Task<RoleModulePermission> AddAsync(RoleModulePermission entity)
        {
            _dbContext.RoleModulePermissions.Add(entity);
            await _dbContext.SaveChangesAsync();
            return entity;
        }

        public async Task DeleteRoleModulesAsync(IEnumerable<RoleModulePermission> roleModules)
        {
            if (roleModules == null) throw new ArgumentNullException(nameof(roleModules));

            _dbContext.RoleModulePermissions.RemoveRange(roleModules);
            await _dbContext.SaveChangesAsync();
        }
    }
}
