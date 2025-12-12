// Seeder.cs
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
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

            // -------- Roles --------
            if (!context.Roles.Any())
            {
                var roles = new List<Role>
                {
                    new Role { RoleId = 1, RoleName = "Super Admin", Createdat = DateTime.UtcNow, Updatedat = DateTime.UtcNow, IsActive = true },
                    new Role { RoleId = 2, RoleName = "Accounts", Createdat = DateTime.UtcNow, Updatedat = DateTime.UtcNow, IsActive = true },
                    new Role { RoleId = 3, RoleName = "Manager", Createdat = DateTime.UtcNow, Updatedat = DateTime.UtcNow, IsActive = true },
                    new Role { RoleId = 4, RoleName = "Employee", Createdat = DateTime.UtcNow, Updatedat = DateTime.UtcNow, IsActive = true }
                };

                await context.Roles.AddRangeAsync(roles);
                await context.SaveChangesAsync();
            }

            // -------- Permissions --------
            if (!context.Permissions.Any())
            {
                var permissions = new List<Permission>
                {
                    new Permission { PermissionId = 1, PermissionName = "View", Createdat = DateTime.UtcNow, Updatedat = DateTime.UtcNow, IsActive = true },
                    new Permission { PermissionId = 2, PermissionName = "Create", Createdat = DateTime.UtcNow, Updatedat = DateTime.UtcNow, IsActive = true },
                    new Permission { PermissionId = 3, PermissionName = "Edit", Createdat = DateTime.UtcNow, Updatedat = DateTime.UtcNow, IsActive = true },
                    new Permission { PermissionId = 4, PermissionName = "Delete", Createdat = DateTime.UtcNow, Updatedat = DateTime.UtcNow, IsActive = true }
                };

                await context.Permissions.AddRangeAsync(permissions);
                await context.SaveChangesAsync();
            }

            // -------- Client --------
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

            // -------- Configuration --------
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

            // -------- Applications --------
            if (!context.Applications.Any())
            {
                var application = new List<Application>
                {
                    new Application { ProjectId = 1, ProjectName = "Attendance", ClientId = 1, Createdat = DateTime.UtcNow, Updatedat = DateTime.UtcNow, IsActive = true },
                    new Application { ProjectId = 2, ProjectName = "Hotel", ClientId = 1, Createdat = DateTime.UtcNow, Updatedat = DateTime.UtcNow, IsActive = true },
                    new Application { ProjectId = 3, ProjectName = "Settings", ClientId = 1, Createdat = DateTime.UtcNow, Updatedat = DateTime.UtcNow, IsActive = true }
                };

                await context.Applications.AddRangeAsync(application);
                await context.SaveChangesAsync();
            }

            // -------- Ensure modules are present (calls helper) --------
            var project1Modules = new List<string>
            {
                "Dashboard","Department","Designation","LeaveType","Location","SalaryPackage",
                "BiometricDevice","Attendance","Employees","Fine","Leave","Overtime","Payroll",
                "EmailTemplate","Configuration","Reports","Transfer","AdvancePayment","EmployeeSchedule"
            };
            await EnsureModulesAsync(context, 1, project1Modules);

            var project2Modules = new List<string>
            {
                "Dashboard","StockAdjustments","StoreInventory","KitchenIssueLogs","KitchenProductionItems",
                "KitchenProductionPlans","WastageEntries","Items","RecipeItems","Recipes","Stores","Units",
                "Vendors","Purchase","Reports","ActualProductionEntry","DispatchEntry","MenuPlan",
                "ReceiveEntry","VendorLedger","StockTransferItems","StockTransfers","ItemCategory"
            };
            await EnsureModulesAsync(context, 2, project2Modules);

            // -------- SuperAdmin user --------
            var superAdmin = context.Users.FirstOrDefault(u => u.Username == "superadmin");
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
                    BranchName = string.Empty,
                    RoleId = 1,
                    ClientId = 1,
                    Createdat = DateTime.UtcNow,
                    Updatedat = DateTime.UtcNow,
                    IsActive = true
                };

                context.Users.Add(superAdmin);
                await context.SaveChangesAsync();
            }

            // -------- Menus (only add if empty) --------
            if (!context.Menus.Any())
            {
                var menus = new List<Menu> {
                    new Menu { MenuId = 11, Name = "Applications", DisplayName = "Applications", Icon = "fas fa-building", Url = "/projects", ParentId = null, OrderNo = 1, IsActive = true, ApplicationId = 3, SubHeading = null },
                    new Menu { MenuId = 12, Name = "Modules & Features", DisplayName = "Modules & Features", Icon = "fas fa-briefcase", Url = "/modules", ParentId = null, OrderNo = 2, IsActive = true, ApplicationId = 3, SubHeading = null },
                    new Menu { MenuId = 13, Name = "Menu", DisplayName = "Menu", Icon = "fa-solid fa-bars", Url = "/menu", ParentId = null, OrderNo = 3, IsActive = true, ApplicationId = 3, SubHeading = null },
                    new Menu { MenuId = 14, Name = "Permissions", DisplayName = "Permissions", Icon = "fas fa-globe", Url = "/permission", ParentId = null, OrderNo = 4, IsActive = true, ApplicationId = 3, SubHeading = null },
                    new Menu { MenuId = 15, Name = "Role - Permissions", DisplayName = "Role - Permissions", Icon = "fa-regular fa-circle-user", Url = "/role-permission-mapping", ParentId = null, OrderNo = 5, IsActive = true, ApplicationId = 3, SubHeading = null },
                    new Menu { MenuId = 16, Name = "Role - Menu", DisplayName = "Role - Menu", Icon = "fa-regular fa-circle-user", Url = "/role-menu-mapping", ParentId = null, OrderNo = 6, IsActive = true, ApplicationId = 3, SubHeading = null },
                    new Menu { MenuId = 17, Name = "Configuration", DisplayName = "Configuration", Icon = "fa-solid fa-gear", Url = "/configuration", ParentId = null, OrderNo = 7, IsActive = true, ApplicationId = 3, SubHeading = null },

                    new Menu { MenuId = 23, Name = "Dashboard", DisplayName = "Dashboard", Icon = "fas fa-fire", Url = "/attendance-dashboard", ParentId = null, OrderNo = 1, IsActive = true, ApplicationId = 1, SubHeading = "Dashboard" },
                    new Menu { MenuId = 24, Name = "Employee Registration", DisplayName = "Registration", Icon = "fa-solid fa-address-card", Url = "/employee-registration", ParentId = null, OrderNo = 2, IsActive = true, ApplicationId = 1, SubHeading = "Management" },
                    new Menu { MenuId = 73, Name = "Employee Details", DisplayName = "Employee Details", Icon = "fa-solid fa-file-lines", Url = "/employeedetails", ParentId = null, OrderNo = 3, IsActive = true, ApplicationId = 1, SubHeading = null },
                    new Menu { MenuId = 21, Name = "Transfer Employees", DisplayName = "Transfer Employees", Icon = "fa-solid fa-arrow-right-arrow-left", Url = "/transfer", ParentId = null, OrderNo = 4, IsActive = true, ApplicationId = 1, SubHeading = null },
                    new Menu { MenuId = 18, Name = "Employees Approve", DisplayName = "Employees Approve", Icon = "fas fa-user", Url = "/employees", ParentId = null, OrderNo = 5, IsActive = true, ApplicationId = 1, SubHeading = "Approval" },
                    new Menu { MenuId = 19, Name = "Leaves Approve", DisplayName = "Leaves Approve", Icon = "fa-solid fa-calendar-check", Url = "/leaves", ParentId = null, OrderNo = 6, IsActive = true, ApplicationId = 1, SubHeading = null },
                    new Menu { MenuId = 20, Name = "Over Time Approve", DisplayName = "Over Time Approve", Icon = "fa-solid fa-address-book", Url = "/ot-approve", ParentId = null, OrderNo = 7, IsActive = true, ApplicationId = 1, SubHeading = null },
                    new Menu { MenuId = 29, Name = "Job Scheduling", DisplayName = "Scheduling", Icon = "fas fa-calendar-days", Url = "/job-scheduling", ParentId = null, OrderNo = 8, IsActive = true, ApplicationId = 1, SubHeading = "Schedule" },
                    new Menu { MenuId = 25, Name = "Manual Attendance", DisplayName = "Mannual Attendance", Icon = "fa-solid fa-users-rectangle", Url = "/mark-attendance", ParentId = null, OrderNo = 9, IsActive = true, ApplicationId = 1, SubHeading = null },
                    new Menu { MenuId = 28, Name = "Advance Payment", DisplayName = "Advance Payment", Icon = "fa-solid fa-money-bill", Url = "/advance-payment", ParentId = null, OrderNo = 10, IsActive = true, ApplicationId = 1, SubHeading = null },
                    new Menu { MenuId = 42, Name = "Attendance Report", DisplayName = "Attendance", Icon = "fas fa-building", Url = "/attendance-report", ParentId = null, OrderNo = 11, IsActive = true, ApplicationId = 1, SubHeading = "Reports" },
                    new Menu { MenuId = 30, Name = "Salary Advance Report", DisplayName = "Salary Advance", Icon = "fa-solid fa-wallet", Url = "/advance-report", ParentId = null, OrderNo = 12, IsActive = true, ApplicationId = 1, SubHeading = null },
                    new Menu { MenuId = 31, Name = "Payroll Report", DisplayName = "Payslip", Icon = "fa-solid fa-receipt", Url = "/payroll-report", ParentId = null, OrderNo = 13, IsActive = true, ApplicationId = 1, SubHeading = null },
                    new Menu { MenuId = 32, Name = "Daily Wages Report", DisplayName = "Daily-Wages", Icon = "fa-solid fa-user-group", Url = "/daily-wages", ParentId = null, OrderNo = 14, IsActive = true, ApplicationId = 1, SubHeading = null },
                    new Menu { MenuId = 33, Name = "Over Time Report", DisplayName = "Over Time", Icon = "fas fa-user-clock", Url = "/Overreports", ParentId = null, OrderNo = 15, IsActive = true, ApplicationId = 1, SubHeading = null },
                    new Menu { MenuId = 22, Name = "Leave Report", DisplayName = "Leave", Icon = "fas fa-briefcase", Url = "/Leavereports", ParentId = null, OrderNo = 16, IsActive = true, ApplicationId = 1, SubHeading = null },
                    new Menu { MenuId = 34, Name = "Transfer Report", DisplayName = "Transfer", Icon = "fas fa-arrow-right-arrow-left", Url = "/transferreport", ParentId = null, OrderNo = 17, IsActive = true, ApplicationId = 1, SubHeading = null },
                    new Menu { MenuId = 35, Name = "Job Scheduling Report", DisplayName = "Scheduling", Icon = "fa-solid fa-calendar", Url = "/job-scheduling-report", ParentId = null, OrderNo = 18, IsActive = true, ApplicationId = 1, SubHeading = null },
                    new Menu { MenuId = 43, Name = "Department Master", DisplayName = "Department", Icon = "fas fa-building", Url = "/department-master", ParentId = null, OrderNo = 19, IsActive = true, ApplicationId = 1, SubHeading = "Masters" },
                    new Menu { MenuId = 36, Name = "Designation Master", DisplayName = "Designation", Icon = "fas fa-briefcase", Url = "/designation-master", ParentId = null, OrderNo = 20, IsActive = true, ApplicationId = 1, SubHeading = null },
                    new Menu { MenuId = 37, Name = "Locations Master", DisplayName = "Locations", Icon = "fas fa-globe", Url = "/locations-master", ParentId = null, OrderNo = 21, IsActive = true, ApplicationId = 1, SubHeading = null },
                    new Menu { MenuId = 38, Name = "Leave Types Master", DisplayName = "Leave Types", Icon = "fas fa-user-slash", Url = "/leave-types-master", ParentId = null, OrderNo = 22, IsActive = true, ApplicationId = 1, SubHeading = null },
                    new Menu { MenuId = 39, Name = "Salary Packages Master", DisplayName = "Salary Packages", Icon = "fas fa-wallet", Url = "/salary-packages-master", ParentId = null, OrderNo = 23, IsActive = true, ApplicationId = 1, SubHeading = null },
                    new Menu { MenuId = 40, Name = "Shift Master", DisplayName = "Shift", Icon = "fas fa-fingerprint", Url = "/shift-master", ParentId = null, OrderNo = 24, IsActive = true, ApplicationId = 1, SubHeading = null },
                    new Menu { MenuId = 41, Name = "Job Master", DisplayName = "Job", Icon = "fa-solid fa-list-check", Url = "/job", ParentId = null, OrderNo = 25, IsActive = true, ApplicationId = 1, SubHeading = null },
                    new Menu { MenuId = 27, Name = "Apply Leave", DisplayName = "Apply Leave", Icon = "fa-solid fa-person-walking-arrow-right", Url = "/apply-leave", ParentId = null, OrderNo = 26, IsActive = true, ApplicationId = 1, SubHeading = "Employee" },
                    new Menu { MenuId = 26, Name = "Apply Over Time", DisplayName = "Apply Over Time", Icon = "fa-solid fa-users-gear", Url = "/ot-apply", ParentId = null, OrderNo = 27, IsActive = true, ApplicationId = 1, SubHeading = null },

                    new Menu { MenuId = 44, Name = "Create GRN", DisplayName = "GRN", Icon = "fa-solid fa-people-carry-box", Url = "/create-grn", ParentId = null, OrderNo = 3, IsActive = true, ApplicationId = 2, SubHeading = "Purchase & GRN" },
                    new Menu { MenuId = 45, Name = "Dashboard", DisplayName = "Dashboard", Icon = "fas fa-fire", Url = "/kitchen-dashboard", ParentId = null, OrderNo = 1, IsActive = true, ApplicationId = 2, SubHeading = "Dashboard" },
                    new Menu { MenuId = 46, Name = "Store Inventory", DisplayName = "Store Inventory", Icon = "fa-solid fa-store", Url = "/store-inventory", ParentId = null, OrderNo = 6, IsActive = true, ApplicationId = 2, SubHeading = "Store Management" },
                    new Menu { MenuId = 47, Name = "Transfer Request", DisplayName = "Transfer Request", Icon = "fa-solid fa-question", Url = "/transfer-request", ParentId = null, OrderNo = 10, IsActive = true, ApplicationId = 2, SubHeading = "Store Transfer" },
                    new Menu { MenuId = 48, Name = "Vendor Ledger", DisplayName = "Vendor Ledger", Icon = "fa-solid fa-truck", Url = "/vendor-ledger", ParentId = null, OrderNo = 4, IsActive = true, ApplicationId = 2, SubHeading = null },
                    new Menu { MenuId = 49, Name = "Store Adjustment", DisplayName = "Store Adjustment", Icon = "fa-solid fa-sliders", Url = "/store-adjustment", ParentId = null, OrderNo = 7, IsActive = true, ApplicationId = 2, SubHeading = null },
                    new Menu { MenuId = 50, Name = "Reorder Alert", DisplayName = "Reorder Alert", Icon = "fa-solid fa-cart-shopping", Url = "/reorder-alert", ParentId = null, OrderNo = 8, IsActive = true, ApplicationId = 2, SubHeading = null },
                    new Menu { MenuId = 51, Name = "Transfer Approve", DisplayName = "Transfer Approve", Icon = "fa-solid fa-thumbs-up", Url = "/transfer-approve", ParentId = null, OrderNo = 11, IsActive = true, ApplicationId = 2, SubHeading = null },
                    new Menu { MenuId = 52, Name = "Dispatch Entry", DisplayName = "Dispatch", Icon = "fa-solid fa-paper-plane", Url = "/dispatch-entry", ParentId = null, OrderNo = 12, IsActive = true, ApplicationId = 2, SubHeading = null },
                    new Menu { MenuId = 53, Name = "Receive Entry", DisplayName = "Receive", Icon = "fa-solid fa-satellite-dish", Url = "/receive-entry", ParentId = null, OrderNo = 13, IsActive = true, ApplicationId = 2, SubHeading = null },
                    new Menu { MenuId = 54, Name = "Actual Production", DisplayName = "Actual Production", Icon = "fa-solid fa-circle-check", Url = "/actual-prod-entry", ParentId = null, OrderNo = 16, IsActive = true, ApplicationId = 2, SubHeading = null },
                    new Menu { MenuId = 56, Name = "Wastage Entry", DisplayName = "Wastage Entry", Icon = "fa-solid fa-trash-can", Url = "/wastage-entry", ParentId = null, OrderNo = 17, IsActive = true, ApplicationId = 2, SubHeading = null },
                    new Menu { MenuId = 57, Name = "Wastage Report", DisplayName = "Wastage", Icon = "fa-solid fa-trash", Url = "/wastage-report", ParentId = null, OrderNo = 22, IsActive = true, ApplicationId = 2, SubHeading = null },
                    new Menu { MenuId = 58, Name = "Transfer Register", DisplayName = "Transfer Register", Icon = "fa-solid fa-arrow-up-from-bracket", Url = "/transfer-register-report", ParentId = null, OrderNo = 23, IsActive = true, ApplicationId = 2, SubHeading = null },
                    new Menu { MenuId = 59, Name = "GRN Report", DisplayName = "GRN Report", Icon = "fa-solid fa-parachute-box", Url = "/grn-report", ParentId = null, OrderNo = 24, IsActive = true, ApplicationId = 2, SubHeading = null },
                    new Menu { MenuId = 60, Name = "Plan vs Actual", DisplayName = "Plan vs Actual", Icon = "fa-solid fa-chart-line", Url = "/plan-vs-actual-report", ParentId = null, OrderNo = 25, IsActive = true, ApplicationId = 2, SubHeading = null },
                    new Menu { MenuId = 61, Name = "Expiry vs Aging", DisplayName = "Expiry vs Aging", Icon = "fa-solid fa-chart-column", Url = "/expiry-vs-aging-report", ParentId = null, OrderNo = 26, IsActive = true, ApplicationId = 2, SubHeading = null },
                    new Menu { MenuId = 62, Name = "Items", DisplayName = "Items", Icon = "fas fa-box-open", Url = "/items", ParentId = null, OrderNo = 28, IsActive = true, ApplicationId = 2, SubHeading = null },
                    new Menu { MenuId = 63, Name = "Vendors", DisplayName = "Vendors", Icon = "fas fa-truck", Url = "/vendors", ParentId = null, OrderNo = 29, IsActive = true, ApplicationId = 2, SubHeading = null },
                    new Menu { MenuId = 64, Name = "Recipe", DisplayName = "Recipe", Icon = "fas fa-utensils", Url = "/recipe", ParentId = null, OrderNo = 30, IsActive = true, ApplicationId = 2, SubHeading = null },
                    new Menu { MenuId = 65, Name = "Units", DisplayName = "Units", Icon = "fas fa-balance-scale", Url = "/units", ParentId = null, OrderNo = 31, IsActive = true, ApplicationId = 2, SubHeading = null },
                    new Menu { MenuId = 66, Name = "Production Plan", DisplayName = "Production Plan", Icon = "fa-solid fa-fire-burner", Url = "/production-plan", ParentId = null, OrderNo = 15, IsActive = true, ApplicationId = 2, SubHeading = "Kitchen" },
                    new Menu { MenuId = 67, Name = "Stock Ledger", DisplayName = "Stock Ledger", Icon = "fa-solid fa-cubes", Url = "/stock-ledger-report", ParentId = null, OrderNo = 21, IsActive = true, ApplicationId = 2, SubHeading = "Reports" },
                    new Menu { MenuId = 68, Name = "Stores", DisplayName = "Stores", Icon = "fas fa-store", Url = "/stores", ParentId = null, OrderNo = 27, IsActive = true, ApplicationId = 2, SubHeading = "Masters" },
                    new Menu { MenuId = 69, Name = "View Issue", DisplayName = "View Issue", Icon = "fas fa-table", Url = "/view-issue", ParentId = null, OrderNo = 18, IsActive = true, ApplicationId = 2, SubHeading = "Material Issue" },
                    new Menu { MenuId = 70, Name = "Single Material Issue", DisplayName = "Single Material Issue", Icon = "fa-solid fa-file-alt", Url = "/productissue", ParentId = null, OrderNo = 19, IsActive = true, ApplicationId = 2, SubHeading = null },
                    new Menu { MenuId = 71, Name = "Bulk Material Issue", DisplayName = "Bulk Material Issue", Icon = "fas fa-list", Url = "/viewallproduct", ParentId = null, OrderNo = 20, IsActive = true, ApplicationId = 2, SubHeading = null },
                    new Menu { MenuId = 72, Name = "Item Category", DisplayName = "Item Category", Icon = "fas fa-tags", Url = "/item-category", ParentId = null, OrderNo = 32, IsActive = true, ApplicationId = 2, SubHeading = null }
                };

                await context.Menus.AddRangeAsync(menus);
                await context.SaveChangesAsync();
            }

            // -------- RoleMenuPermissions: create missing triples for Super Admin --------
            {
                var supAdmin = await context.Roles.AsNoTracking().FirstOrDefaultAsync(r => r.RoleName == "Super Admin");
                if (supAdmin != null)
                {
                    var roleId = supAdmin.RoleId;
                    var menus = await context.Menus.AsNoTracking().ToListAsync();
                    var perms = await context.Permissions.AsNoTracking().ToListAsync();

                    var existing = new HashSet<(int RoleId, int MenuId, int PermissionId)>(
                        await context.RoleMenuPermissions
                            .AsNoTracking()
                            .Select(r => new { r.RoleId, r.MenuId, r.PermissionId })
                            .ToListAsync()
                            .ContinueWith(t => t.Result.Select(x => (x.RoleId, x.MenuId, x.PermissionId))));

                    var toAdd = new List<RoleMenuPermission>();
                    foreach (var m in menus)
                        foreach (var p in perms)
                            if (!existing.Contains((roleId, m.MenuId, p.PermissionId)))
                                toAdd.Add(new RoleMenuPermission
                                {
                                    RoleId = roleId,
                                    MenuId = m.MenuId,
                                    PermissionId = p.PermissionId,
                                    ClientId = 1,
                                    Createdat = DateTime.UtcNow,
                                    Updatedat = DateTime.UtcNow,
                                    IsActive = true
                                });

                    if (toAdd.Any())
                    {
                        // --- NEW: if table currently has 0 rows, ensure sequence is reset to start from 1 BEFORE inserting
                        var rmpCount = await context.RoleMenuPermissions.AsNoTracking().CountAsync();
                        if (rmpCount == 0 && context.Database.ProviderName?.Contains("Npgsql", StringComparison.OrdinalIgnoreCase) == true)
                        {
                            var resetSql = $@"SELECT setval(pg_get_serial_sequence('""RoleMenuPermissions""','RoleMenuPermissionId'), 1, false);";
                            await context.Database.ExecuteSqlRawAsync(resetSql);
                        }

                        try
                        {
                            await context.RoleMenuPermissions.AddRangeAsync(toAdd);
                            await context.SaveChangesAsync();
                        }
                        catch (DbUpdateException)
                        {
                            // swallow uniqueness/race exceptions
                        }

                        // Sync sequence after attempted inserts as a final alignment step
                        await SyncPostgresSequenceAsync(context, "RoleMenuPermissions", "RoleMenuPermissionId");
                    }
                }
            }

            // -------- UserPermissions --------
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

            // -------- RolePermissions --------
            if (!context.RolePermissions.Any())
            {
                var rolePermission = new List<RolePermission>
                {
                    new RolePermission { RoleId = 1, ApplicationId = 1, ClientId = 1, Createdat = DateTime.UtcNow, Updatedat = DateTime.UtcNow, IsActive = true },
                    new RolePermission { RoleId = 1, ApplicationId = 2, ClientId = 1, Createdat = DateTime.UtcNow, Updatedat = DateTime.UtcNow, IsActive = true },
                    new RolePermission { RoleId = 3, ApplicationId = 1, ClientId = 1, Createdat = DateTime.UtcNow, Updatedat = DateTime.UtcNow, IsActive = true },
                    new RolePermission { RoleId = 3, ApplicationId = 2, ClientId = 1, Createdat = DateTime.UtcNow, Updatedat = DateTime.UtcNow, IsActive = true },
                    new RolePermission { RoleId = 4, ApplicationId = 1, ClientId = 1, Createdat = DateTime.UtcNow, Updatedat = DateTime.UtcNow, IsActive = true },
                    new RolePermission { RoleId = 4, ApplicationId = 2, ClientId = 1, Createdat = DateTime.UtcNow, Updatedat = DateTime.UtcNow, IsActive = true }
                };

                await context.RolePermissions.AddRangeAsync(rolePermission);
                await context.SaveChangesAsync();
            }

            // -------- RoleModulePermissions: create missing triples for Super Admin --------
            {
                var superAdminUser = await context.Users.AsNoTracking().FirstOrDefaultAsync(u => u.Username == "superadmin");
                var superAdminRoleId = superAdminUser?.RoleId ?? 1;

                var projectIds = projects.Select(p => p.ProjectId).ToList();
                var applicationModules = await context.Modules.Where(m => projectIds.Contains(m.ProjectId)).AsNoTracking().ToListAsync();
                var rolePermissions = await context.Permissions.AsNoTracking().ToListAsync();

                var existingRmp = await context.RoleModulePermissions
                    .AsNoTracking()
                    .Select(r => new { r.RoleId, r.ModuleId, r.PermissionId })
                    .ToListAsync();

                var existingRmpSet = new HashSet<(int RoleId, int ModuleId, int PermissionId)>(existingRmp.Select(x => (x.RoleId, x.ModuleId, x.PermissionId)));

                var rmpToAdd = new List<RoleModulePermission>();

                foreach (var module in applicationModules)
                {
                    foreach (var permission in rolePermissions)
                    {
                        var key = (superAdminRoleId, module.ModuleId, permission.PermissionId);
                        if (!existingRmpSet.Contains(key))
                        {
                            rmpToAdd.Add(new RoleModulePermission
                            {
                                RoleId = superAdminRoleId,
                                ModuleId = module.ModuleId,
                                ClientId = 1,
                                PermissionId = permission.PermissionId,
                                Createdat = DateTime.UtcNow,
                                Updatedat = DateTime.UtcNow,
                                IsActive = true
                            });

                            existingRmpSet.Add(key);
                        }
                    }
                }

                if (rmpToAdd.Any())
                {
                    // --- Ensure sequence is reset before inserting if table is empty
                    var rmpCount = await context.RoleModulePermissions.AsNoTracking().CountAsync();
                    if (rmpCount == 0 && context.Database.ProviderName?.Contains("Npgsql", StringComparison.OrdinalIgnoreCase) == true)
                    {
                        var resetSql = $@"SELECT setval(pg_get_serial_sequence('""RoleModulePermissions""','RoleModulePermissionId'), 1, false);";
                        await context.Database.ExecuteSqlRawAsync(resetSql);
                    }

                    try
                    {
                        await context.RoleModulePermissions.AddRangeAsync(rmpToAdd);
                        await context.SaveChangesAsync();
                    }
                    catch (DbUpdateException) { /* swallow uniqueness race */ }

                    await SyncPostgresSequenceAsync(context, "RoleModulePermissions", "RoleModulePermissionId");
                }
            }
        }

        private static async Task EnsureModulesAsync(AuthDbContext context, int projectId, List<string> requiredModuleNames)
        {
            if (requiredModuleNames == null || !requiredModuleNames.Any()) return;

            var existing = await context.Modules
                .Where(m => m.ProjectId == projectId)
                .Select(m => m.ModuleName)
                .ToListAsync();

            var existingSet = new HashSet<string>(
                existing.Select(n => (n ?? string.Empty).Trim().ToLowerInvariant()),
                StringComparer.Ordinal);

            var toAdd = requiredModuleNames
                .Select(n => new { Orig = (n ?? string.Empty).Trim(), Norm = (n ?? string.Empty).Trim().ToLowerInvariant() })
                .Where(x => !existingSet.Contains(x.Norm))
                .Select(x => new Module
                {
                    ModuleName = x.Orig,
                    ProjectId = projectId,
                    ClientId = 1,
                    Createdat = DateTime.UtcNow,
                    Updatedat = DateTime.UtcNow,
                    IsActive = true
                })
                .ToList();

            if (toAdd.Any())
            {
                // PRE-INSERT: reset sequence if modules table is currently empty
                var modulesCount = await context.Modules.AsNoTracking().CountAsync();
                if (modulesCount == 0 && context.Database.ProviderName?.Contains("Npgsql", StringComparison.OrdinalIgnoreCase) == true)
                {
                    var resetSql = $@"SELECT setval(pg_get_serial_sequence('""Modules""','ModuleId'), 1, false);";
                    await context.Database.ExecuteSqlRawAsync(resetSql);
                }

                try
                {
                    await context.Modules.AddRangeAsync(toAdd);
                    await context.SaveChangesAsync();
                }
                catch (DbUpdateException) {}

                await SyncPostgresSequenceAsync(context, "Modules", "ModuleId");
            }
        }

        private static async Task SyncPostgresSequenceAsync(AuthDbContext context, string tableName, string idColumn)
        {
            if (context.Database.ProviderName?.Contains("Npgsql", StringComparison.OrdinalIgnoreCase) == true)
            {
                var sql = $@"
                DO $$
                DECLARE
                    _count bigint;
                    _maxId bigint;
                    _seq regclass := pg_get_serial_sequence(format('%I', '{tableName}'), '{idColumn}');
                BEGIN
                    -- get row count for the table
                    EXECUTE format('SELECT COUNT(1) FROM %I', '{tableName}') INTO _count;

                    IF _count = 0 THEN
                        -- Empty table: set sequence so nextval() returns 1
                        PERFORM setval(_seq, 1, false);
                    ELSE
                        -- Non-empty: set sequence to MAX(id) and mark called so nextval() returns MAX(id)+1
                        EXECUTE format('SELECT MAX(%I) FROM %I', '{idColumn}', '{tableName}') INTO _maxId;
                        PERFORM setval(_seq, COALESCE(_maxId, 1), true);
                    END IF;
                END
                $$;
                ";
                await context.Database.ExecuteSqlRawAsync(sql);
            }
        }
    }
}