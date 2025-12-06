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
    public interface IMenuRepository : IGenericRepository<Menu>
    {
        Task UpdateAsync(Menu menu);
    }
    public class MenuRepository : GenericRepository<Menu>, IMenuRepository
    {
        public MenuRepository(AuthDbContext dbContext, ILogger<GenericRepository<Menu>> logger) : base(dbContext, logger)
        {
        }

        public async Task UpdateAsync(Menu menu)
        {
            _dbContext.Update<Menu>(menu);

            await _dbContext.SaveChangesAsync();
        }
    }
}
