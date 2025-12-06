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
    public interface IUserMenuRepository : IGenericRepository<UserMenuPermission>
    {
        Task UpdateAsync(UserMenuPermission userMenuPermission);
    }
    public class UserMenuRepository : GenericRepository<UserMenuPermission>, IUserMenuRepository
    {
        public UserMenuRepository(AuthDbContext dbContext, ILogger<GenericRepository<UserMenuPermission>> logger) : base(dbContext, logger)
        {
        }

        public async Task UpdateAsync(UserMenuPermission userMenuPermission)
        {
            _dbContext.Update<UserMenuPermission>(userMenuPermission);

            await _dbContext.SaveChangesAsync();
        }
    }
}
