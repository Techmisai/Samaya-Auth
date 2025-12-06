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
    public interface IModulePermissionRepository : IGenericRepository<UserModulePermission>
    {
        Task UpdateAsync(UserModulePermission userModulePermission);
    }
    public class ModulePermissionRepository : GenericRepository<UserModulePermission>, IModulePermissionRepository
    {
        public ModulePermissionRepository(AuthDbContext dbContext, ILogger<GenericRepository<UserModulePermission>> logger) : base(dbContext, logger)
        {
        }

        public async Task UpdateAsync(UserModulePermission userModulePermission)
        {
            _dbContext.Update<UserModulePermission>(userModulePermission);

            await _dbContext.SaveChangesAsync();
        }
    }
}
