using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using iucs.authentication.application.Dto.Menu;
using iucs.authentication.application.Dto.User;
using iucs.authentication.domain.Entity.Masters;
using iucs.authentication.domain.Repositories;
using Iucs.Eduverse.Domain.Repositories;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;

namespace iucs.authentication.application.Service
{
    public interface IAuthService
    {
        Task<LoginResponse?> AuthenticateUserAsync(LoginDto loginRequest);
        Task<bool> Validates(string username, string password);
        Task<UserDto> CreateAsync(CreateUserDto createUserDto, string clientId);
        Task<UserDto> GetByEmailAsync(string email);
        Task<IEnumerable<UserDto>> GetAllAsync();
        Task<UserDto> GetByIdAsync(int id);
        Task UpdateAsync(UpdateUserDto updateUsersDTO);
        Task DeleteAsync(int id);
        Task<List<MenuDto>> GetMenusByRoleAsync(int roleId);
        Task UpdatePasswordAsync(string empCode, string newPassword);
        Task<int> GetByEmpCodeAsync(string empCode);
        Task<LoginResponse?> RefreshTokenAsync(string accessToken, string refreshTokenStr);
        Task<User> GetDataByEmpCodeAsync(string empCode);
        Task<List<MenuDto>> GetMenusForDashboard(int roleId, int projectId);
    }
    public class AuthService : IAuthService
    {
        private readonly IAuthRepository _authRepository;
        private readonly IConfiguration _configuration;
        private readonly IMapper _mapper;
        private readonly IRoleModuleRepository _roleModuleRepository;
        private readonly IUserPermissionRepository _userPermissionRepository;
        private readonly ITokenService _tokenService;
        private readonly IConfigrationService _configrationService;

        public AuthService(IMapper mapper, IAuthRepository authRepository, 
                    IConfiguration configuration, IRoleModuleRepository roleModuleRepository,
                    IUserPermissionRepository userPermissionRepository, ITokenService tokenService,
                    IConfigrationService configrationService)
        {
            _authRepository = authRepository;
            _configuration = configuration;
            _mapper = mapper;
            _roleModuleRepository = roleModuleRepository;
            _userPermissionRepository = userPermissionRepository;
            _tokenService = tokenService;
            _configrationService = configrationService;
        }

        public async Task<bool> Validates(string username, string password)
        {
            bool isValid = false;

            try
            {
                isValid = await _authRepository.ValidateByEmailAsync(username, password);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
            }

            return isValid;
        }

        public async Task<LoginResponse?> AuthenticateUserAsync(LoginDto loginRequest)
        {
            // Step 1: Find user by username or email
            var user = await _authRepository.GetUserByIdAsync(u =>
                u.Username == loginRequest.Username || u.Email == loginRequest.Username || u.EmpCode.ToLower() == loginRequest.Username.ToLower());

            var configration = await _configrationService.GetByIdAsync(user.ClientId);

            if (user == null)
            {
                return null;
            }

            // Step 2: Validate password
            // bool isValid = await _authRepository.ValidateByEmailAsync(user.Email, loginRequest.Password);
            // if (!isValid)
            // {
            //     return null;
            // }

            bool isValid = _authRepository.VerifyPassword(
                loginRequest.Password,
                user.Password
            );

            if (!isValid)
            {
                return null;
            }

            // Step 3: Generate token
            var projectNames = user.UserPermissions.Select(up => up.Project.ProjectName).ToList();
            var projectNamesByRole = user.Role.RolePermissions.Select(up => up.Application.ProjectName).ToList();
            var userModulePermissions = user.UserModulePermissions.ToList();
            var roleModulePermissions = user.Role.RoleModulePermissions.ToList();
            var userMenuPermission = user.UserMenuPermissions.ToList();           
            var roleMenuPermission = user.Role.RoleMenuPermissions.ToList();

            var allProjectNames = projectNames.Concat(projectNamesByRole).Distinct().ToList();
            var combinedPermissions = userModulePermissions
                .Select(ump => new
                {
                    Source = "User",
                    ModuleName = ump.Module.ModuleName,
                    PermissionName = ump.Permission.PermissionName
                })
                .Concat(roleModulePermissions.Select(rmp => new
                {
                    Source = "Role",
                    ModuleName = rmp.Module.ModuleName,
                    PermissionName = rmp.Permission.PermissionName
                }))
                .GroupBy(x => x.ModuleName)
                .Select(group => new
                {
                    ModuleName = group.Key,
                    Permissions = group.Select(x => x.PermissionName).Distinct().ToList()
                })
                .ToList();

            var modulesJson = System.Text.Json.JsonSerializer.Serialize(combinedPermissions);

            var claims = new List<Claim>
            {
                new Claim(JwtRegisteredClaimNames.Sub, user.Username),
                new Claim("username", user.Username),
                new Claim("branchid", user.BranchId.ToString()),
                new Claim("clientid", user.ClientId.ToString()),
                new Claim("branchname", user.BranchName),
                new Claim("empcode", user.EmpCode),
                new Claim("role", user.Role.RoleName),
                new Claim("approval", configration.IsApproved.ToString()),
                new Claim("projects", string.Join(",", allProjectNames)),
                new Claim("modules", modulesJson)
            };

            var accessToken = _tokenService.GenerateAccessToken(claims);
            var refreshToken = _tokenService.GenerateRefreshToken(user.Username);

            await _authRepository.AddRefreshTokenAsync(refreshToken);

            //var token = GenerateJwtToken(user, projectNames, userModulePermissions, roleModulePermissions, projectNamesByRole);

            var menus = await GetMenusByRoleAsync(user.RoleId);

            return new LoginResponse { Token = accessToken, RefreshToken = refreshToken.Token, EmpCode = user.EmpCode , Menus = menus };
        }

        public async Task<UserDto> CreateAsync(CreateUserDto createUserDto, string clientId)
        {
            var users = _mapper.Map<User>(createUserDto);
            users.Password = _authRepository.HashPassword(users.Password);
            users.ClientId = int.Parse(clientId);
            var locationEntity = await _authRepository.CreateAsync(users);
            var entity = _mapper.Map<UserDto>(locationEntity);

            return entity;
        }
        public async Task<UserDto> GetByEmailAsync(string email)
        {
            var users = await _authRepository.ValidateByEmail(email);
            return _mapper.Map<UserDto>(users);
        }
        public async Task DeleteAsync(int id)
        {
            var users = await _authRepository.GetUserByIdAsync(x => x.UserId == id);
            await _authRepository.DeleteAsync(users);
        }
        public async Task<IEnumerable<UserDto>> GetAllAsync()
        {
            var users = await _authRepository.GetUserAllAsync(i => i.IsActive == true);
            return _mapper.Map<List<UserDto>>(users);
        }
        public async Task<UserDto> GetByIdAsync(int id)
        {
            var users = await _authRepository.GetUserByIdAsync(x => x.UserId == id);
            return _mapper.Map<UserDto>(users);
        }
        public async Task<int> GetByEmpCodeAsync(string empCode)
        {
            var user = await _authRepository.GetUserByIdAsync(x => x.EmpCode == empCode);
            if (user == null)
            {
                throw new InvalidOperationException($"User with EmpCode '{empCode}' not found.");
            }

            return user.UserId;
        }
        public async Task<User> GetDataByEmpCodeAsync(string empCode)
        {
            var user = await _authRepository.GetUserByEmpCode(empCode);
            if (user == null)
            {
                throw new InvalidOperationException($"User with EmpCode '{empCode}' not found.");
            }

            return user;
        }
        public async Task UpdateAsync(UpdateUserDto updateUsersDTO)
        {
            var users = _mapper.Map<User>(updateUsersDTO);
            await _authRepository.UpdateAsync(users);
        }
        public async Task<List<MenuDto>> GetMenusByRoleAsync(int roleId)
        {
            var flatMenus = await _authRepository.GetMenusByRoleAsync(roleId);

            // Build dictionary for quick access
            var menuDict = flatMenus.ToDictionary(m => m.MenuId, m => new MenuDto
            {
                MenuId = m.MenuId,
                Name = m.Name,
                DisplayName = m.DisplayName,
                Icon = m.Icon,
                Url = m.Url,
                ParentId = m.ParentId,
                ApplicationId = m.ApplicationId,
                SubHeading = m.SubHeading,
                OrderNo = m.OrderNo,
                Children = new List<MenuDto>()
            });

            var rootMenus = new List<MenuDto>();

            foreach (var menu in menuDict.Values)
            {
                if (menu.ParentId.HasValue)
                {
                    if (menuDict.TryGetValue(menu.ParentId.Value, out var parentMenu))
                    {
                        parentMenu.Children.Add(menu);
                    }
                    else
                    {
                        // Parent not found: could be a bug or missing parent in flatMenus
                        Console.WriteLine($"Warning: Parent menu with ID {menu.ParentId.Value} not found for menu {menu.Name}");
                        rootMenus.Add(menu); // Optionally treat it as root
                    }
                }
                else
                {
                    rootMenus.Add(menu);
                }
            }

            // Sort children recursively
            void SortChildren(List<MenuDto> menus)
            {
                foreach (var m in menus)
                {
                    m.Children = m.Children.OrderBy(c => c.OrderNo).ToList();
                    SortChildren(m.Children);
                }
            }

            rootMenus = rootMenus.OrderBy(m => m.OrderNo).ToList();
            SortChildren(rootMenus);

            return rootMenus;
        }
        public async Task<List<MenuDto>> GetMenusForDashboard(int roleId, int projectId)
        {
            var flatMenus = await _authRepository.GetMenusByRoleAndProjectIdAsync(roleId, projectId);
            var menuDict = flatMenus.ToDictionary(m => m.MenuId, m => new MenuDto
            {
                MenuId = m.MenuId,
                Name = m.Name,
                DisplayName = m.DisplayName,
                Icon = m.Icon,
                Url = m.Url,
                ParentId = m.ParentId,
                ApplicationId = m.ApplicationId,
                SubHeading = m.SubHeading,
                OrderNo = m.OrderNo,
                Children = new List<MenuDto>()
            });

            var rootMenus = new List<MenuDto>();

            foreach (var menu in menuDict.Values)
            {
                if (menu.ParentId.HasValue)
                {
                    if (menuDict.TryGetValue(menu.ParentId.Value, out var parentMenu))
                    {
                        parentMenu.Children.Add(menu);
                    }
                    else
                    {
                        Console.WriteLine($"Warning: Parent menu with ID {menu.ParentId.Value} not found for menu {menu.Name}");
                        rootMenus.Add(menu);
                    }
                }
                else
                {
                    rootMenus.Add(menu);
                }
            }

            void SortChildren(List<MenuDto> menus)
            {
                foreach (var m in menus)
                {
                    m.Children = m.Children.OrderBy(c => c.OrderNo).ToList();
                    SortChildren(m.Children);
                }
            }

            rootMenus = rootMenus.OrderBy(m => m.OrderNo).ToList();
            SortChildren(rootMenus);

            return rootMenus;
        }
        public async Task UpdatePasswordAsync(string empCode, string newPassword)
        {
            await _authRepository.UpdatePasswordAsync(empCode, newPassword);
        }
        public async Task<LoginResponse?> RefreshTokenAsync(string accessToken, string refreshTokenStr)
        {
            var principal = _tokenService.GetPrincipalFromExpiredToken(accessToken);
            var username = principal?.FindFirst("username")?.Value;

            if (username == null)
                return null;

            var token = await _authRepository.GetRefreshTokenAsync(refreshTokenStr, username);
            if (token == null || token.IsExpired || token.IsRevoked)
                return null;

            await _authRepository.RevokeRefreshTokenAsync(token);

            var user = await _authRepository.GetUserByUsernameAsync(username);
            if (user == null)
                return null;

            var claims = new List<Claim>
            {
                new Claim(JwtRegisteredClaimNames.Sub, user.Username),
                new Claim("username", user.Username),
                new Claim("branchid", user.BranchId.ToString()),
                new Claim("branchname", user.BranchName ?? string.Empty),
                new Claim("empcode", user.EmpCode ?? string.Empty),
                new Claim("role", user.Role.RoleName),
                new Claim("approval", "False"),
                new Claim("projects", principal?.FindFirst("projects").Value ?? ""),
                new Claim("modules", principal?.FindFirst("modules")?.Value ?? "[]")
            };

            var newAccessToken = _tokenService.GenerateAccessToken(claims);
            var newRefreshToken = _tokenService.GenerateRefreshToken(username);

            await _authRepository.AddRefreshTokenAsync(newRefreshToken);

            return new LoginResponse
            {
                Token = newAccessToken,
                RefreshToken = newRefreshToken.Token,
                EmpCode = user.EmpCode,
                Menus = await GetMenusByRoleAsync(user.RoleId)
            };
        }
    }
}
