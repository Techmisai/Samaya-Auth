using iucs.authentication.domain.Data;
using Microsoft.EntityFrameworkCore;

namespace iucs.authentication.application.Service
{
    public class SystemService
    {
        private readonly AuthDbContext _db;

        public SystemService(AuthDbContext db)
        {
            _db = db;
        }

        public async Task<string> GetVersionAsync()
        {
            var info = await _db.SystemInfo.FirstAsync();
            return info.Version;
        }
    }
}