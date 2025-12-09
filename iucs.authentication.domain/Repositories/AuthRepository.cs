using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using iucs.authentication.domain.Data;
using iucs.authentication.domain.Entity.Masters;
using Iucs.Eduverse.Domain.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace iucs.authentication.domain.Repositories
{
    public interface IAuthRepository : IGenericRepository<User>
    {
        Task UpdateAsync(User users);
        string HashPassword(string password);
        Task<bool> ValidateByEmailAsync(string username, string password);
        bool VerifyPassword(string inputPassword, string hashedPassword);
        Task<User?> ValidateByEmail(string email);
        Task<List<Menu>> GetMenusByRoleAsync(int roleId);
        Task UpdatePasswordAsync(string empCode, string newPassword);
        Task<User?> GetUserByUsernameAsync(string username);
        Task<List<Menu>> GetMenusByRoleAndProjectIdAsync(int roleId, int projectId);
    }
    public class AuthRepository : GenericRepository<User>, IAuthRepository
    {
        public AuthRepository(AuthDbContext dbContext, ILogger<GenericRepository<User>> logger) : base(dbContext, logger)
        {
        }
        public async Task UpdateAsync(User users)
        {
            _dbContext.Update<User>(users);

            await _dbContext.SaveChangesAsync();
        }

        public async Task<bool> ValidateByEmailAsync(string username, string password)
        {
            try
            {
                var emailCheck = await GetByIdAsync(e => e.Username == username || e.Email == username);

                if (emailCheck == null)
                {
                    return false;
                }

                var isPasswordValid = VerifyPassword(password, emailCheck.Password);

                return isPasswordValid;
            }
            catch (Exception ex)
            {
                throw new Exception("Catch while Email");
            }
        }
        public string HashPassword(string password)
        {
            using (SHA256 sha256Hash = SHA256.Create())
            {
                byte[] bytes = sha256Hash.ComputeHash(Encoding.UTF8.GetBytes(password));
                StringBuilder builder = new StringBuilder();
                foreach (byte b in bytes)
                    builder.Append(b.ToString("x2"));
                return builder.ToString();
            }
        }

        public bool VerifyPassword(string inputPassword, string hashedPassword)
        {
            string hashedInputPassword = HashPassword(inputPassword);
            return hashedInputPassword.Equals(hashedPassword);
        }
        public async Task<User?> ValidateByEmail(string email)
        {
            return await _dbContext.Users
                .FirstOrDefaultAsync(u => u.Email == email || u.Username == email);
        }
        public async Task<List<Menu>> GetMenusByRoleAsync(int roleId)
        {
            return await _dbContext.RoleMenuPermissions
                .Include(rp => rp.Menu)
                .Where(rp => rp.RoleId == roleId && rp.IsActive)
                .Select(rp => rp.Menu)
                .Distinct()
                .ToListAsync();
        }
        public async Task<List<Menu>> GetMenusByRoleAndProjectIdAsync(int roleId, int projectId)
        {
            var menus = await _dbContext.RoleMenuPermissions
                .Include(rp => rp.Menu)
                .Where(rp => rp.RoleId == roleId && rp.IsActive && rp.Menu.ApplicationId == projectId)
                .Select(rp => rp.Menu)
                .GroupBy(m => m.MenuId)
                .Select(g => g.First())
                .ToListAsync();

            return menus;
        }
        public async Task UpdatePasswordAsync(string empCode, string newPassword)
        {
            try
            {
                var user = await GetByIdAsync(e => e.EmpCode == empCode);
                if (user == null)
                {
                    throw new InvalidOperationException("User not found");
                }

                user.Password = HashPassword(newPassword);
                await _dbContext.SaveChangesAsync();
            }
            catch (InvalidOperationException ex) when (ex.Message.Contains("more than one element"))
            {
                throw new Exception("Multiple users found with the same EmpCode. Please check data integrity.");
            }
        }
        public async Task<User?> GetUserByUsernameAsync(string username)
        {
            return await _dbContext.Users
                .Include(u => u.Role)
                    .ThenInclude(r => r.RolePermissions)
                .Include(u => u.UserPermissions)
                .Include(u => u.UserModulePermissions)
                .Include(u => u.UserMenuPermissions)
                .FirstOrDefaultAsync(u => u.Username == username || u.Email == username);
        }
    }
}
