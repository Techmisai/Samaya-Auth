using iucs.authentication.domain.Data;
using iucs.authentication.domain.Entity.Masters;
using Microsoft.EntityFrameworkCore;

public class MenuSeeder
{
    private readonly AuthDbContext _context;

    public MenuSeeder(AuthDbContext context)
    {
        _context = context;
    }

    public async Task SeedAsync()
    {
        Console.WriteLine("Seeding menus...");

        // Ensure menus are deleted first
        var existingMenus = await _context.Menus.ToListAsync();
        if (existingMenus.Any())
        {
            _context.Menus.RemoveRange(existingMenus);
            await _context.SaveChangesAsync();
            Console.WriteLine($"Removed {existingMenus.Count} existing menus.");
        }

        var menus = new List<Menu>
        {
            new Menu { MenuId = 11, Name = "Applications", DisplayName = "Applications", Icon = "fas fa-building", Url = "/projects", ParentId = null, OrderNo = 1, IsActive = true, ApplicationId = 3, SubHeading = null },
            new Menu { MenuId = 12, Name = "Modules & Features", DisplayName = "Modules & Features", Icon = "fas fa-briefcase", Url = "/modules", ParentId = null, OrderNo = 2, IsActive = true, ApplicationId = 3, SubHeading = null },
            new Menu { MenuId = 13, Name = "Menu", DisplayName = "Menu", Icon = "fa-solid fa-bars", Url = "/menu", ParentId = null, OrderNo = 3, IsActive = true, ApplicationId = 3, SubHeading = null },
            new Menu { MenuId = 14, Name = "Permissions", DisplayName = "Permissions", Icon = "fas fa-globe", Url = "/permission", ParentId = null, OrderNo = 4, IsActive = true, ApplicationId = 3, SubHeading = null },
            new Menu { MenuId = 15, Name = "Role - Permissions", DisplayName = "Role - Permissions", Icon = "fa-regular fa-circle-user", Url = "/role-permission-mapping", ParentId = null, OrderNo = 5, IsActive = true, ApplicationId = 3, SubHeading = null },
            new Menu { MenuId = 16, Name = "Role - Menu", DisplayName = "Role - Menu", Icon = "fa-regular fa-circle-user", Url = "/role-menu-mapping", ParentId = null, OrderNo = 6, IsActive = true, ApplicationId = 3, SubHeading = null },
            new Menu { MenuId = 17, Name = "Configuration", DisplayName = "Configuration", Icon = "fa-solid fa-gear", Url = "/configuration", ParentId = null, OrderNo = 7, IsActive = true, ApplicationId = 3, SubHeading = null },

            new Menu { MenuId = 23, Name = "Dashboard", DisplayName = "Dashboard", Icon = "fas fa-fire", Url = "/attendance-dashboard", ParentId = null, OrderNo = 1, IsActive = true, ApplicationId = 1, SubHeading = "Dashboard" },
            new Menu { MenuId = 24, Name = "Employee Registration", DisplayName = "Registration", Icon = "fa-solid fa-address-card", Url = "/employee-registration", ParentId = null, OrderNo = 2, IsActive = true, ApplicationId = 1, SubHeading = "Management" },
            new Menu { MenuId = 73, Name = "Employee Details", DisplayName = "Employee Details", Icon = "fa-solid fa-file-lines", Url = "/employee-registration", ParentId = null, OrderNo = 3, IsActive = true, ApplicationId = 1, SubHeading = null },
            new Menu { MenuId = 18, Name = "Employees Approve", DisplayName = "Employees Approve", Icon = "fas fa-user", Url = "/employees", ParentId = null, OrderNo = 4, IsActive = true, ApplicationId = 1, SubHeading = null },
            new Menu { MenuId = 19, Name = "Leaves Approve", DisplayName = "Leaves Approve", Icon = "fa-solid fa-calendar-check", Url = "/leaves", ParentId = null, OrderNo = 5, IsActive = true, ApplicationId = 1, SubHeading = null },
            new Menu { MenuId = 20, Name = "Over Time Approve", DisplayName = "Over Time Approve", Icon = "fa-solid fa-address-book", Url = "/ot-approve", ParentId = null, OrderNo = 6, IsActive = true, ApplicationId = 1, SubHeading = null },
            new Menu { MenuId = 21, Name = "Transfer Employees", DisplayName = "Transfer Employees", Icon = "fa-solid fa-arrow-right-arrow-left", Url = "/transfer", ParentId = null, OrderNo = 7, IsActive = true, ApplicationId = 1, SubHeading = null },
            new Menu { MenuId = 25, Name = "Manual Attendance", DisplayName = "Mannual Attendance", Icon = "fa-solid fa-users-rectangle", Url = "/mark-attendance", ParentId = null, OrderNo = 8, IsActive = true, ApplicationId = 1, SubHeading = null },
            new Menu { MenuId = 26, Name = "Apply Over Time", DisplayName = "Apply Over Time", Icon = "fa-solid fa-users-gear", Url = "/ot-apply", ParentId = null, OrderNo = 9, IsActive = true, ApplicationId = 1, SubHeading = null },
            new Menu { MenuId = 27, Name = "Apply Leave", DisplayName = "Apply Leave", Icon = "fa-solid fa-person-walking-arrow-right", Url = "/apply-leave", ParentId = null, OrderNo = 10, IsActive = true, ApplicationId = 1, SubHeading = null },
            new Menu { MenuId = 28, Name = "Advance Payment", DisplayName = "Advance Payment", Icon = "fa-solid fa-money-bill", Url = "/advance-payment", ParentId = null, OrderNo = 11, IsActive = true, ApplicationId = 1, SubHeading = null },
            new Menu { MenuId = 29, Name = "Job Scheduling", DisplayName = "Scheduling", Icon = "fas fa-calendar-days", Url = "/job-scheduling", ParentId = null, OrderNo = 12, IsActive = true, ApplicationId = 1, SubHeading = null },
            new Menu { MenuId = 42, Name = "Attendance Report", DisplayName = "Attendance", Icon = "fas fa-building", Url = "/attendance-report", ParentId = null, OrderNo = 13, IsActive = true, ApplicationId = 1, SubHeading = "Report" },
            new Menu { MenuId = 30, Name = "Salary Advance Report", DisplayName = "Salary Advance", Icon = "fa-solid fa-wallet", Url = "/advance-report", ParentId = null, OrderNo = 14, IsActive = true, ApplicationId = 1, SubHeading = null },
            new Menu { MenuId = 31, Name = "Payroll Report", DisplayName = "Payslip", Icon = "fa-solid fa-receipt", Url = "/payroll-report", ParentId = null, OrderNo = 15, IsActive = true, ApplicationId = 1, SubHeading = null },
            new Menu { MenuId = 32, Name = "Daily Wages Report", DisplayName = "Daily-Wages", Icon = "fa-solid fa-user-group", Url = "/daily-wages", ParentId = null, OrderNo = 16, IsActive = true, ApplicationId = 1, SubHeading = null },
            new Menu { MenuId = 33, Name = "Over Time Report", DisplayName = "Over Time", Icon = "fas fa-user-clock", Url = "/Overreports", ParentId = null, OrderNo = 17, IsActive = true, ApplicationId = 1, SubHeading = null },
            new Menu { MenuId = 22, Name = "Leave Report", DisplayName = "Leave", Icon = "fas fa-briefcase", Url = "/Leavereports", ParentId = null, OrderNo = 18, IsActive = true, ApplicationId = 1, SubHeading = null },
            new Menu { MenuId = 34, Name = "Transfer Report", DisplayName = "Transfer", Icon = "fas fa-arrow-right-arrow-left", Url = "/transferreport", ParentId = null, OrderNo = 19, IsActive = true, ApplicationId = 1, SubHeading = null },
            new Menu { MenuId = 35, Name = "Job Scheduling Report", DisplayName = "Scheduling", Icon = "fa-solid fa-calendar", Url = "/job-scheduling-report", ParentId = null, OrderNo = 20, IsActive = true, ApplicationId = 1, SubHeading = null },
            new Menu { MenuId = 43, Name = "Department Master", DisplayName = "Department", Icon = "fas fa-building", Url = "/department-master", ParentId = null, OrderNo = 21, IsActive = true, ApplicationId = 1, SubHeading = "Masters" },
            new Menu { MenuId = 36, Name = "Designation Master", DisplayName = "Designation", Icon = "fas fa-briefcase", Url = "/designation-master", ParentId = null, OrderNo = 22, IsActive = true, ApplicationId = 1, SubHeading = null },
            new Menu { MenuId = 37, Name = "Locations Master", DisplayName = "Locations", Icon = "fas fa-globe", Url = "/locations-master", ParentId = null, OrderNo = 23, IsActive = true, ApplicationId = 1, SubHeading = null },
            new Menu { MenuId = 38, Name = "Leave Types Master", DisplayName = "Leave Types", Icon = "fas fa-user-slash", Url = "/leave-types-master", ParentId = null, OrderNo = 24, IsActive = true, ApplicationId = 1, SubHeading = null },
            new Menu { MenuId = 39, Name = "Salary Packages Master", DisplayName = "Salary Packages", Icon = "fas fa-wallet", Url = "/salary-packages-master", ParentId = null, OrderNo = 25, IsActive = true, ApplicationId = 1, SubHeading = null },
            new Menu { MenuId = 40, Name = "Shift Master", DisplayName = "Shift", Icon = "fas fa-fingerprint", Url = "/shift-master", ParentId = null, OrderNo = 26, IsActive = true, ApplicationId = 1, SubHeading = null },
            new Menu { MenuId = 41, Name = "Job Master", DisplayName = "Job", Icon = "fa-solid fa-list-check", Url = "/job", ParentId = null, OrderNo = 27, IsActive = true, ApplicationId = 1, SubHeading = null },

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
            new Menu { MenuId = 70, Name = "Single Material Issue", DisplayName = "Single Material Issue", Icon = "fas fa-file-alt", Url = "/productissue", ParentId = null, OrderNo = 19, IsActive = true, ApplicationId = 2, SubHeading = null },
            new Menu { MenuId = 71, Name = "Bulk Material Issue", DisplayName = "Bulk Material Issue", Icon = "fas fa-list", Url = "/viewallproduct", ParentId = null, OrderNo = 20, IsActive = true, ApplicationId = 2, SubHeading = null },
            new Menu { MenuId = 72, Name = "Item Category", DisplayName = "Item Category", Icon = "fas fa-tags", Url = "/item-category", ParentId = null, OrderNo = 32, IsActive = true, ApplicationId = 2, SubHeading = null }
        };
        

        // Insert menus
        await _context.Menus.AddRangeAsync(menus);
        var inserted = await _context.SaveChangesAsync();

        Console.WriteLine($"Inserted {inserted} menus.");

        // Verify count
        var totalMenus = await _context.Menus.CountAsync();
        Console.WriteLine($"Menus table now has {totalMenus} records.");
    }
}