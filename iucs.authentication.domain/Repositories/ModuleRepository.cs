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
    public interface IModuleRepository : IGenericRepository<Module>
    {
        Task UpdateAsync(Module module);
    }
    public class ModuleRepository : GenericRepository<Module>, IModuleRepository
    {
        public ModuleRepository(AuthDbContext dbContext, ILogger<GenericRepository<Module>> logger) : base(dbContext, logger)
        {
        }

        public async Task UpdateAsync(Module module)
        {
            _dbContext.Update<Module>(module);

            await _dbContext.SaveChangesAsync();
        }
    }
}
