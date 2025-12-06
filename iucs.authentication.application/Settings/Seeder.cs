using iucs.authentication.domain.Data;
using iucs.authentication.domain.Entity.Masters;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace iucs.authentication.application.Settings
{
    public class Seeder
    {
        public static async Task SeedPermissionsAsync(IServiceProvider serviceProvider)
        {
            using var scope = serviceProvider.CreateScope();
            var context = scope.ServiceProvider.GetRequiredService<AuthDbContext>();

            if (!context.Roles.Any())
            {
                var roles = new List<Role>
                {
                    new Role
                    {
                        RoleId = 1,
                        RoleName = "Super Admin",
                        Createdat = DateTime.UtcNow,
                        Updatedat = DateTime.UtcNow,
                        IsActive = true,
                    },
                    new Role
                    {
                        RoleId = 2,
                        RoleName = "Accounts",
                        Createdat = DateTime.UtcNow,
                        Updatedat = DateTime.UtcNow,
                        IsActive = true,
                    },
                    new Role
                    {
                        RoleId = 3,
                        RoleName = "Manager",
                        Createdat = DateTime.UtcNow,
                        Updatedat = DateTime.UtcNow,
                        IsActive = true,
                    },
                    new Role
                    {
                        RoleId = 4,
                        RoleName = "Employee",
                        Createdat = DateTime.UtcNow,
                        Updatedat = DateTime.UtcNow,
                        IsActive = true
                    }
                };

                await context.Roles.AddRangeAsync(roles);
                await context.SaveChangesAsync();
            }
            if (!context.Permissions.Any())
            {
                var permissions = new List<Permission>
                {
                    new Permission
                    {
                        PermissionId = 1,
                        PermissionName = "View",
                        Createdat = DateTime.UtcNow,
                        Updatedat = DateTime.UtcNow,
                        IsActive = true,
                    },
                    new Permission
                    {
                        PermissionId = 2,
                        PermissionName = "Create",
                        Createdat = DateTime.UtcNow,
                        Updatedat = DateTime.UtcNow,
                        IsActive = true,
                    },
                    new Permission
                    {
                        PermissionId = 3,
                        PermissionName = "Edit",
                        Createdat = DateTime.UtcNow,
                        Updatedat = DateTime.UtcNow,
                        IsActive = true,
                    },
                    new Permission
                    {
                        PermissionId = 4,
                        PermissionName = "Delete",
                        Createdat = DateTime.UtcNow,
                        Updatedat = DateTime.UtcNow,
                        IsActive = true,

                    }
                };

                await context.Permissions.AddRangeAsync(permissions);
                await context.SaveChangesAsync();
            }
            if (!context.Client.Any())
            {
                var client = new List<Client>
                {
                    new Client
                    {
                        ClientId = 1,
                        ClientName = "Samaya",
                        Address = "Anna Nagar",
                        BussinesName = "Samaya",
                        Createdat = DateTime.UtcNow,
                        Updatedat = DateTime.UtcNow,
                        IsActive = true,
                    },
                };

                await context.Client.AddRangeAsync(client);
                await context.SaveChangesAsync();
            }
            if (!context.Configration.Any())
            {
                var clientId = context.Client.First(r => r.ClientName == "Samaya").ClientId;
                var configration = new List<Configration>
                {
                    new Configration
                    {
                        Id = 1,
                        PrimaryColor = "0xFF01018B",
                        SecondaryColor = "0xFF00008B",
                        BackGround = "0xFFFFFFFF",
                        BodyBackGround = "0xFFFFFFFF",
                        AButton = "0xFF69F0AE",
                        SelectedColor = "0xFF3B82F6",
                        Button = "0xFFFF5252",
                        Elevated = "0xFFF44336",
                        CheckIn = "0xFF6A11CB",
                        Check = "0xFF2575FC",
                        CheckOut = "0xFFFF416C",
                        Action = "0xFFFF4B2B",
                        AppName = "Samaya",
                        LogoUrl = "https://ams.infinityuniquers.com/asssets/logo.png",
                        ClientId = clientId,
                        Createdat = DateTime.UtcNow,
                        Updatedat = DateTime.UtcNow,
                        IsActive = true,
                    },
                };

                await context.Configration.AddRangeAsync(configration);
                await context.SaveChangesAsync();
            }
            if (!context.RoleMenuPermissions.Any())
            {
                var superAdminRoleId = context.Roles.First(r => r.RoleName == "Super Admin").RoleId;
                var allMenus = context.Menus.ToList();
                var allPermissions = context.Permissions.ToList();

                var roleMenuPermissions = new List<RoleMenuPermission>();
                int rmenupId = context.RoleMenuPermissions.Any() ? context.RoleMenuPermissions.Max(r => r.RoleMenuPermissionId) + 1 : 1;

                foreach (var menu in allMenus)
                {
                    foreach (var permission in allPermissions)
                    {
                        roleMenuPermissions.Add(new RoleMenuPermission
                        {
                            RoleMenuPermissionId = rmenupId++,
                            RoleId = superAdminRoleId,
                            MenuId = menu.MenuId,
                            PermissionId = permission.PermissionId,
                            ClientId = 1,
                            Createdat = DateTime.UtcNow,
                            Updatedat = DateTime.UtcNow,
                            IsActive = true
                        });
                    }
                }

                await context.RoleMenuPermissions.AddRangeAsync(roleMenuPermissions);
                await context.SaveChangesAsync();
            }
            if (!context.Applications.Any())
            {
                var application = new List<Application>
                {
                    new Application
                    {
                        ProjectId = 1,
                        ProjectName = "Attendance",
                        ClientId = 1,
                        Createdat = DateTime.UtcNow,
                        Updatedat = DateTime.UtcNow,
                        IsActive = true,
                    },
                    new Application
                    {
                        ProjectId = 2,
                        ProjectName = "Hotel",
                        ClientId = 1,
                        Createdat = DateTime.UtcNow,
                        Updatedat = DateTime.UtcNow,
                        IsActive = true,
                    },
                    new Application
                    {
                        ProjectId = 3,
                        ProjectName = "Settings",
                        ClientId = 1,
                        Createdat = DateTime.UtcNow,
                        Updatedat = DateTime.UtcNow,
                        IsActive = true,
                    }
                };

                await context.Applications.AddRangeAsync(application);
                await context.SaveChangesAsync();
            }
            if (!context.Modules.Any(m => m.ProjectId == 1))
            {
                var modules = new List<Module>
                {
                    new Module { ModuleName = "Dashboard", ProjectId = 1, ClientId = 1, Createdat = DateTime.UtcNow, Updatedat = DateTime.UtcNow, IsActive = true },
                    new Module { ModuleName = "Department", ProjectId = 1, ClientId = 1, Createdat = DateTime.UtcNow, Updatedat = DateTime.UtcNow, IsActive = true },
                    new Module { ModuleName = "Designation", ProjectId = 1, ClientId = 1, Createdat = DateTime.UtcNow, Updatedat = DateTime.UtcNow, IsActive = true },
                    new Module { ModuleName = "LeaveType", ProjectId = 1, ClientId = 1, Createdat = DateTime.UtcNow, Updatedat = DateTime.UtcNow, IsActive = true },
                    new Module { ModuleName = "Location", ProjectId = 1, ClientId = 1, Createdat = DateTime.UtcNow, Updatedat = DateTime.UtcNow, IsActive = true },
                    new Module { ModuleName = "SalaryPackage", ProjectId = 1, ClientId = 1, Createdat = DateTime.UtcNow, Updatedat = DateTime.UtcNow, IsActive = true },
                    new Module { ModuleName = "BiometricDevice", ProjectId = 1, ClientId = 1, Createdat = DateTime.UtcNow, Updatedat = DateTime.UtcNow, IsActive = true },
                    new Module { ModuleName = "Attendance", ProjectId = 1, ClientId = 1, Createdat = DateTime.UtcNow, Updatedat = DateTime.UtcNow, IsActive = true },
                    new Module { ModuleName = "Employees", ProjectId = 1, ClientId = 1, Createdat = DateTime.UtcNow, Updatedat = DateTime.UtcNow, IsActive = true },
                    new Module { ModuleName = "Fine", ProjectId = 1, ClientId = 1, Createdat = DateTime.UtcNow, Updatedat = DateTime.UtcNow, IsActive = true },
                    new Module { ModuleName = "Leave", ProjectId = 1, ClientId = 1, Createdat = DateTime.UtcNow, Updatedat = DateTime.UtcNow, IsActive = true },
                    new Module { ModuleName = "Overtime", ProjectId = 1, ClientId = 1, Createdat = DateTime.UtcNow, Updatedat = DateTime.UtcNow, IsActive = true },
                    new Module { ModuleName = "Payroll", ProjectId = 1, ClientId = 1, Createdat = DateTime.UtcNow, Updatedat = DateTime.UtcNow, IsActive = true },
                    new Module { ModuleName = "EmailTemplate", ProjectId = 1, ClientId = 1, Createdat = DateTime.UtcNow, Updatedat = DateTime.UtcNow, IsActive = true },
                    new Module { ModuleName = "Configuration", ProjectId = 1, ClientId = 1, Createdat = DateTime.UtcNow, Updatedat = DateTime.UtcNow, IsActive = true },
                    new Module { ModuleName = "Reports", ProjectId = 1, ClientId = 1, Createdat = DateTime.UtcNow, Updatedat = DateTime.UtcNow, IsActive = true },
                    new Module { ModuleName = "Transfer", ProjectId = 1, ClientId = 1, Createdat = DateTime.UtcNow, Updatedat = DateTime.UtcNow, IsActive = true },
                    new Module { ModuleName = "AdvancePayment", ProjectId = 1, ClientId = 1, Createdat = DateTime.UtcNow, Updatedat = DateTime.UtcNow, IsActive = true }
                };
                await context.Modules.AddRangeAsync(modules);
                await context.SaveChangesAsync();
            }

            if (!context.Modules.Any(m => m.ProjectId == 2))
            {
                var modules = new List<Module>
                {
                    new Module { ModuleName = "Dashboard", ProjectId = 2, ClientId = 1, Createdat = DateTime.UtcNow, Updatedat = DateTime.UtcNow, IsActive = true },
                    new Module { ModuleName = "StockAdjustments", ProjectId = 2, ClientId = 1, Createdat = DateTime.UtcNow, Updatedat = DateTime.UtcNow, IsActive = true },
                    new Module { ModuleName = "StoreInventory", ProjectId = 2, ClientId = 1, Createdat = DateTime.UtcNow, Updatedat = DateTime.UtcNow, IsActive = true },
                    new Module { ModuleName = "KitchenIssueLogs", ProjectId = 2, ClientId = 1, Createdat = DateTime.UtcNow, Updatedat = DateTime.UtcNow, IsActive = true },
                    new Module { ModuleName = "KitchenProductionItems", ProjectId = 2, ClientId = 1, Createdat = DateTime.UtcNow, Updatedat = DateTime.UtcNow, IsActive = true },
                    new Module { ModuleName = "KitchenProductionPlans", ProjectId = 2, ClientId = 1, Createdat = DateTime.UtcNow, Updatedat = DateTime.UtcNow, IsActive = true },
                    new Module { ModuleName = "WastageEntries", ProjectId = 2, ClientId = 1, Createdat = DateTime.UtcNow, Updatedat = DateTime.UtcNow, IsActive = true },
                    new Module { ModuleName = "Items", ProjectId = 2, ClientId = 1, Createdat = DateTime.UtcNow, Updatedat = DateTime.UtcNow, IsActive = true },
                    new Module { ModuleName = "RecipeItems", ProjectId = 2, ClientId = 1, Createdat = DateTime.UtcNow, Updatedat = DateTime.UtcNow, IsActive = true },
                    new Module { ModuleName = "Recipes", ProjectId = 2, ClientId = 1, Createdat = DateTime.UtcNow, Updatedat = DateTime.UtcNow, IsActive = true },
                    new Module { ModuleName = "Stores", ProjectId = 2, ClientId = 1, Createdat = DateTime.UtcNow, Updatedat = DateTime.UtcNow, IsActive = true },
                    new Module { ModuleName = "Units", ProjectId = 2, ClientId = 1, Createdat = DateTime.UtcNow, Updatedat = DateTime.UtcNow, IsActive = true },
                    new Module { ModuleName = "Vendors", ProjectId = 2, ClientId = 1, Createdat = DateTime.UtcNow, Updatedat = DateTime.UtcNow, IsActive = true },
                    new Module { ModuleName = "Purchase", ProjectId = 2, ClientId = 1, Createdat = DateTime.UtcNow, Updatedat = DateTime.UtcNow, IsActive = true },
                    new Module { ModuleName = "Reports", ProjectId = 2, ClientId = 1, Createdat = DateTime.UtcNow, Updatedat = DateTime.UtcNow, IsActive = true },
                    new Module { ModuleName = "ActualProductionEntry", ProjectId = 2, ClientId = 1, Createdat = DateTime.UtcNow, Updatedat = DateTime.UtcNow, IsActive = true },
                    new Module { ModuleName = "DispatchEntry", ProjectId = 2, ClientId = 1, Createdat = DateTime.UtcNow, Updatedat = DateTime.UtcNow, IsActive = true },
                    new Module { ModuleName = "MenuPlan", ProjectId = 2, ClientId = 1, Createdat = DateTime.UtcNow, Updatedat = DateTime.UtcNow, IsActive = true },
                    new Module { ModuleName = "ReceiveEntry", ProjectId = 2, ClientId = 1, Createdat = DateTime.UtcNow, Updatedat = DateTime.UtcNow, IsActive = true },
                    new Module { ModuleName = "VendorLedger", ProjectId = 2, ClientId = 1, Createdat = DateTime.UtcNow, Updatedat = DateTime.UtcNow, IsActive = true },
                    new Module { ModuleName = "StockTransferItems", ProjectId = 2, ClientId = 1, Createdat = DateTime.UtcNow, Updatedat = DateTime.UtcNow, IsActive = true },
                    new Module { ModuleName = "StockTransfers", ProjectId = 2, ClientId = 1, Createdat = DateTime.UtcNow, Updatedat = DateTime.UtcNow, IsActive = true }
                };
                await context.Modules.AddRangeAsync(modules);
                await context.SaveChangesAsync();
            }
            User superAdmin = context.Users.FirstOrDefault(u => u.Username == "superadmin");

            if (superAdmin == null)
            {
                superAdmin = new User
                {
                    Name = "Super Admin",
                    Username = "superadmin",
                    Password = "a665a45920422f9d417e4867efdc4fb8a04a1f3fff1fa07e998e86f7f7a27ae3",
                    Email = "karthikeyanvg19@gmail.com",
                    EmpCode = "EMP0001",
                    BranchId = Guid.Empty,
                    BranchName = "",
                    RoleId = 1,
                    ClientId = 1,
                    Createdat = DateTime.UtcNow,
                    Updatedat = DateTime.UtcNow,
                    IsActive = true
                };

                context.Users.Add(superAdmin);
                await context.SaveChangesAsync();
            }
            if (!context.Menus.Any())
            {
                var leaveMenu = new Menu
                {
                    Name = "Leave",
                    DisplayName = "Leave",
                    Icon = "leave_rounded",
                    Url = "ParentMenu",
                    OrderNo = 6,
                    Createdat = DateTime.UtcNow,
                    Updatedat = DateTime.UtcNow,
                    IsActive = true
                };

                var menus = new List<Menu>
                {
                    new Menu
                    {
                        Name = "Dashboard",
                        DisplayName = "Dashboard",
                        Icon = "dashboard_rounded",
                        Url = "context",
                        OrderNo = 1,
                        Createdat = DateTime.UtcNow,
                        Updatedat = DateTime.UtcNow,
                        IsActive = true
                    },
                    new Menu
                    {
                        Name = "EmployeeRegistration",
                        DisplayName = "Employee Registration",
                        Icon = "people_alt_rounded",
                        Url = "EmployeeRegistrationScreen",
                        OrderNo = 2,
                        Createdat = DateTime.UtcNow,
                        Updatedat = DateTime.UtcNow,
                        IsActive = true
                    },
                    new Menu
                    {
                        Name = "EmployeeApproval",
                        DisplayName = "Employee Approval",
                        Icon = "employee_rounded",
                        Url = "EmployeeApprovalScreen",
                        OrderNo = 4,
                        Createdat = DateTime.UtcNow,
                        Updatedat = DateTime.UtcNow,
                        IsActive = true
                    },
                    leaveMenu, // parent
                    new Menu
                    {
                        Name = "Payroll",
                        DisplayName = "Payroll",
                        Icon = "pay_roll",
                        Url = "PayrollScreen",
                        OrderNo = 6,
                        Createdat = DateTime.UtcNow,
                        Updatedat = DateTime.UtcNow,
                        IsActive = true
                    },
                    new Menu
                    {
                        Name = "ManualAttendance",
                        DisplayName = "Manual Attendance",
                        Icon = "attendent_manual",
                        Url = "ManualAttendentScreen",
                        OrderNo = 6,
                        Createdat = DateTime.UtcNow,
                        Updatedat = DateTime.UtcNow,
                        IsActive = true
                    },
                    new Menu
                    {
                        Name = "Settings",
                        DisplayName = "Settings",
                        Icon = "settings_rounded",
                        Url = "EmployeeProfileLoader",
                        OrderNo = 7,
                        Createdat = DateTime.UtcNow,
                        Updatedat = DateTime.UtcNow,
                        IsActive = true
                    }
                };

                await context.Menus.AddRangeAsync(menus);
                await context.SaveChangesAsync();
                var leaveParent = await context.Menus.FirstAsync(m => m.Name == "Leave");

                var childMenus = new List<Menu>
                {
                    new Menu
                    {
                        Name = "LeaveApproval",
                        DisplayName = "Leave Approval",
                        Icon = "leave_rounded",
                        Url = "LeaveApprovalScreen",
                        ParentId = leaveParent.MenuId,
                        OrderNo = 5,
                        Createdat = DateTime.UtcNow,
                        Updatedat = DateTime.UtcNow,
                        IsActive = true
                    },
                    new Menu
                    {
                        Name = "MyApproval",
                        DisplayName = "My Approval",
                        Icon = "my_rounded",
                        Url = "LeaveRequests",
                        ParentId = leaveParent.MenuId,
                        OrderNo = 6,
                        Createdat = DateTime.UtcNow,
                        Updatedat = DateTime.UtcNow,
                        IsActive = true
                    },
                    new Menu
                    {
                        Name = "ApplyLeave",
                        DisplayName = "Apply Leave",
                        Icon = "apply_rounded",
                        Url = "ApplyLeave",
                        ParentId = leaveParent.MenuId,
                        OrderNo = 6,
                        Createdat = DateTime.UtcNow,
                        Updatedat = DateTime.UtcNow,
                        IsActive = true
                    }
                };

                await context.Menus.AddRangeAsync(childMenus);
                await context.SaveChangesAsync();
            }
            var projects = context.Applications.ToList();
            if (!context.UserPermissions.Any())
            {
                foreach (var project in projects)
                {
                    await context.UserPermissions.AddAsync(new UserPermission
                    {
                        UserId = superAdmin.UserId,
                        ClientId = 1,
                        ProjectId = project.ProjectId
                    });
                }

                await context.SaveChangesAsync();
            }

            if (!context.RolePermissions.Any())
            {
                var rolePermission = new List<RolePermission>
                {
                    new RolePermission
                    {
                        RoleId = 1,
                        ApplicationId = 1,
                        ClientId = 1,
                        Createdat = DateTime.UtcNow,
                        Updatedat = DateTime.UtcNow,
                        IsActive = true
                    },
                    new RolePermission
                    {
                        RoleId = 1,
                        ApplicationId = 2,
                        ClientId = 1,
                        Createdat = DateTime.UtcNow,
                        Updatedat = DateTime.UtcNow,
                        IsActive = true
                    },
                    new RolePermission
                    {
                        RoleId = 3,
                        ApplicationId = 1,
                        ClientId = 1,
                        Createdat = DateTime.UtcNow,
                        Updatedat = DateTime.UtcNow,
                        IsActive = true
                    },
                    new RolePermission
                    {
                        RoleId = 3,
                        ApplicationId = 2,
                        ClientId = 1,
                        Createdat = DateTime.UtcNow,
                        Updatedat = DateTime.UtcNow,
                        IsActive = true
                    },
                    new RolePermission
                    {
                        RoleId = 4,
                        ApplicationId = 1,
                        ClientId = 1,
                        Createdat = DateTime.UtcNow,
                        Updatedat = DateTime.UtcNow,
                        IsActive = true
                    },
                    new RolePermission
                    {
                        RoleId = 4,
                        ApplicationId = 2,
                        ClientId = 1,
                        Createdat = DateTime.UtcNow,
                        Updatedat = DateTime.UtcNow,
                        IsActive = true
                    },
                };

                await context.RolePermissions.AddRangeAsync(rolePermission);
                await context.SaveChangesAsync();
            }

            var projectIds = projects.Select(p => p.ProjectId).ToList();
            var applicationModules = context.Modules.Where(m => projectIds.Contains(m.ProjectId)).ToList();
            var rolePermissions = context.Permissions.ToList();
            var roleModulePermissions = new List<RoleModulePermission>();
            int rmpId = context.RoleModulePermissions.Any() ? context.RoleModulePermissions.Max(r => r.RoleModulePermissionId) + 1 : 1;

            foreach (var module in applicationModules)
            {
                foreach (var permission in rolePermissions)
                {
                    if (!context.RoleModulePermissions.Any(r =>
                        r.RoleId == superAdmin.RoleId &&
                        r.ModuleId == module.ModuleId &&
                        r.PermissionId == permission.PermissionId))
                    {
                        roleModulePermissions.Add(new RoleModulePermission
                        {
                            RoleModulePermissionId = rmpId++,
                            RoleId = superAdmin.RoleId,
                            ModuleId = module.ModuleId,
                            ClientId = 1,
                            PermissionId = permission.PermissionId,
                            Createdat = DateTime.UtcNow,
                            Updatedat = DateTime.UtcNow,
                            IsActive = true
                        });
                    }
                }
            }

            await context.RoleModulePermissions.AddRangeAsync(roleModulePermissions);
            await context.SaveChangesAsync();
        }
    }
}
