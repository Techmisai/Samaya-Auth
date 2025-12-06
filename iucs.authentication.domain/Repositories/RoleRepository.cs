using System;
using System.Collections.Generic;
using System.Diagnostics;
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
    public interface IRoleRepository : IGenericRepository<Role>
    {
        Task UpdateAsync(Role role);
    }
    public class RoleRepository : GenericRepository<Role>, IRoleRepository
    {
        public RoleRepository(AuthDbContext dbContext, ILogger<GenericRepository<Role>> logger) : base(dbContext, logger)
        {
        }

        public async Task UpdateAsync(Role role)
        {
            _dbContext.Update<Role>(role);

            await _dbContext.SaveChangesAsync();
        }
    }
}
