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
    public interface IRoleMenuRepository : IGenericRepository<RoleMenuPermission>
    {
        Task UpdateAsync(RoleMenuPermission roleMenuPermission);
        Task<List<string>> GetSidebarMenusByUserIdAsync(int UserId);
        Task<RoleMenuPermission> AddAsync(RoleMenuPermission entity);
        Task DeleteRoleMenusAsync(IEnumerable<RoleMenuPermission> roleMenus);
    }
    public class RoleMenuRepository : GenericRepository<RoleMenuPermission>, IRoleMenuRepository
    {
        public RoleMenuRepository(AuthDbContext dbContext, ILogger<GenericRepository<RoleMenuPermission>> logger) : base(dbContext, logger)
        {
        }

        public async Task UpdateAsync(RoleMenuPermission roleMenuPermission)
        {
            _dbContext.Update<RoleMenuPermission>(roleMenuPermission);

            await _dbContext.SaveChangesAsync();
        }
        public async Task<List<string>> GetSidebarMenusByUserIdAsync(int UserId)
        {
            var user = await _dbContext.Users.FindAsync(UserId);
            if (user == null) return new List<string>();

            var roleMenuPermissions = await _dbContext.RoleMenuPermissions
                .Include(r => r.Permission)
                .Include(r => r.Menu)
                .Where(r => r.RoleId == user.RoleId && r.Permission.PermissionName == "View")
                .Select(r => new { r.Menu.DisplayName, r.Menu.OrderNo })
                .ToListAsync();

            var userMenuPermissions = await _dbContext.UserMenuPermissions
                .Include(u => u.Permission)
                .Include(u => u.Menu)
                .Where(u => u.UserId == UserId && u.Permission.PermissionName == "View")
                .Select(u => new { u.Menu.DisplayName, u.Menu.OrderNo })
                .ToListAsync();

            var combinedMenus = roleMenuPermissions
                .Concat(userMenuPermissions)
                .DistinctBy(m => m.DisplayName)
                .OrderBy(m => m.OrderNo)
                .Select(m => m.DisplayName)
                .ToList();

            return combinedMenus;
        }
        public async Task<RoleMenuPermission> AddAsync(RoleMenuPermission entity)
        {
            _dbContext.RoleMenuPermissions.Add(entity);
            await _dbContext.SaveChangesAsync();
            return entity;
        }
        public async Task DeleteRoleMenusAsync(IEnumerable<RoleMenuPermission> roleMenus)
        {
            if (roleMenus == null) throw new ArgumentNullException(nameof(roleMenus));

            _dbContext.RoleMenuPermissions.RemoveRange(roleMenus);
            await _dbContext.SaveChangesAsync();
        }
    }
}
