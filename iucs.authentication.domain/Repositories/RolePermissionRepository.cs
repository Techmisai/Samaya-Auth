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
    public interface IRolePermissionRepository : IGenericRepository<RolePermission>
    {
        Task UpdateAsync(RolePermission rolePermission);
    }
    public class RolePermissionRepository : GenericRepository<RolePermission>, IRolePermissionRepository
    {
        public RolePermissionRepository(AuthDbContext dbContext, ILogger<GenericRepository<RolePermission>> logger) : base(dbContext, logger)
        {
        }

        public async Task UpdateAsync(RolePermission rolePermission)
        {
            _dbContext.Update<RolePermission>(rolePermission);

            await _dbContext.SaveChangesAsync();
        }
    }
}
