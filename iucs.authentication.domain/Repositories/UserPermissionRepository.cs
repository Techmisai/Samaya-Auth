using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using iucs.authentication.domain.Data;
using iucs.authentication.domain.Entity.Masters;
using Iucs.Eduverse.Domain.Repositories;
using Microsoft.Extensions.Logging;

namespace iucs.authentication.domain.Repositories
{
    public interface IUserPermissionRepository : IGenericRepository<UserPermission>
    {
        Task UpdateAsync(UserPermission userPermission);
    }
    public class UserPermissionRepository : GenericRepository<UserPermission>, IUserPermissionRepository
    {
        public UserPermissionRepository(AuthDbContext dbContext, ILogger<GenericRepository<UserPermission>> logger) : base(dbContext, logger)
        {
        }

        public async Task UpdateAsync(UserPermission userPermission)
        {
            _dbContext.Update<UserPermission>(userPermission);

            await _dbContext.SaveChangesAsync();
        }
    }
}
