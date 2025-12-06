using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using iucs.authentication.domain.Data;
using iucs.authentication.domain.Entity.Masters;
using Iucs.Eduverse.Domain.Repositories;
using Microsoft.Extensions.Logging;
using Npgsql.Internal;

namespace iucs.authentication.domain.Repositories
{
    public interface IConfigrationRepository : IGenericRepository<Configration>
    {
        Task UpdateAsync(Configration configration);
    }
    public class ConfigrationRepository : GenericRepository<Configration>, IConfigrationRepository
    {
        public ConfigrationRepository(AuthDbContext dbContext, ILogger<GenericRepository<Configration>> logger) : base(dbContext, logger)
        {
        }

        public async Task UpdateAsync(Configration configration)
        {
            try
            {
                await _dbContext.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }
    }
}
