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
    public interface IApplicationRepository : IGenericRepository<Application>
    {
        Task UpdateAsync(Application project);
    }
    public class ApplicationRepository : GenericRepository<Application>, IApplicationRepository
    {
        public ApplicationRepository(AuthDbContext dbContext, ILogger<GenericRepository<Application>> logger) : base(dbContext, logger)
        {
        }

        public async Task UpdateAsync(Application project)
        {
            _dbContext.Update<Application>(project);

            await _dbContext.SaveChangesAsync();
        }
    }
}
