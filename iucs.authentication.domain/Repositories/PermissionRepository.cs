using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using iucs.authentication.domain.Data;
using iucs.authentication.domain.Entity.Masters;
using Iucs.Eduverse.Domain.Repositories;
using Microsoft.Extensions.Logging;

namespace iucs.authentication.domain.Repositories
{
    public interface IPermissionRepository : IGenericRepository<Permission>
    {
        Task UpdateAsync(Permission permission);
    }
    public class PermissionRepository : GenericRepository<Permission>, IPermissionRepository
    {
        public PermissionRepository(AuthDbContext dbContext, ILogger<GenericRepository<Permission>> logger) : base(dbContext, logger)
        {
        }

        public async Task UpdateAsync(Permission permission)
        {
            _dbContext.Update<Permission>(permission);

            await _dbContext.SaveChangesAsync();
        }
    }
}
