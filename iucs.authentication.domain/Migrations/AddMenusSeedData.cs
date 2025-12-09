using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace iucs.authentication.domainYourProjectNamespace.Migrations
{
    public partial class AddMenusSeedData : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                schema: "public",
                table: "Menus",
                columns: new[]
                {
                    "MenuId","Name","DisplayName","Icon","Url","ParentId",
                    "OrderNo","CreatedAt","UpdatedAt","IsActive","ApplicationId","SubHeading"
                },
                values: new object[,]
                {
                    { 11, "Applications", "Applications", "fas fa-building", "/projects", null, 1, DateTime.Parse("2025-10-16T17:46:12.068919Z"), DateTime.Parse("2025-10-16T17:46:12.068919Z"), true, 3, null },
                    { 12, "Modules & Features", "Modules & Features", "fas fa-briefcase", "/modules", null, 2, DateTime.Parse("2025-10-16T17:46:12.068919Z"), DateTime.Parse("2025-10-16T17:46:12.068919Z"), true, 3, null },
                    { 13, "Menu", "Menu", "fa-solid fa-bars", "/menu", null, 3, DateTime.Parse("2025-10-16T17:46:12.068919Z"), DateTime.Parse("2025-10-16T17:46:12.068919Z"), true, 3, null },
                    { 14, "Permissions", "Permissions", "fas fa-globe", "/permission", null, 4, DateTime.Parse("2025-10-16T17:46:12.068919Z"), DateTime.Parse("2025-10-16T17:46:12.068919Z"), true, 3, null },
                    { 15, "Role - Permissions", "Role - Permissions", "fa-regular fa-circle-user", "/role-permission-mapping", null, 5, DateTime.Parse("2025-10-16T17:46:12.068919Z"), DateTime.Parse("2025-10-16T17:46:12.068919Z"), true, 3, null },
                    { 16, "Role - Menu", "Role - Menu", "fa-regular fa-circle-user", "/role-menu-mapping", null, 6, DateTime.Parse("2025-10-16T17:46:12.068919Z"), DateTime.Parse("2025-10-16T17:46:12.068919Z"), true, 3, null },
                    { 17, "Configuration", "Configuration", "fa-solid fa-gear", "/configuration", null, 7, DateTime.Parse("2025-10-16T17:46:12.068919Z"), DateTime.Parse("2025-10-16T17:46:12.068919Z"), true, 3, null },

                    { 18, "Employees Approve", "Employees Approve", "fas fa-user", "/employees", null, 3, DateTime.Parse("2025-10-12T07:43:44.882441Z"), DateTime.Parse("2025-10-12T07:43:44.882441Z"), true, 1, null },
                    { 19, "Leaves Approve", "Leaves Approve", "fa-solid fa-calendar-check", "/leaves", null, 4, DateTime.Parse("2025-10-12T07:43:44.882441Z"), DateTime.Parse("2025-10-12T07:43:44.882441Z"), true, 1, null },
                    { 20, "Over Time Approve", "Over Time Approve", "fa-solid fa-address-book", "/ot-approve", null, 5, DateTime.Parse("2025-10-12T07:43:44.882441Z"), DateTime.Parse("2025-10-12T07:43:44.882441Z"), true, 1, null },
                    { 21, "Transfer Employees", "Transfer Employees", "fa-solid fa-arrow-right-arrow-left", "/transfer", null, 6, DateTime.Parse("2025-10-12T07:43:44.882441Z"), DateTime.Parse("2025-10-12T07:43:44.882441Z"), true, 1, null },
                    { 22, "Leave Report", "Leave", "fas fa-briefcase", "/Leavereports", null, 17, DateTime.Parse("2025-10-12T07:43:44.882441Z"), DateTime.Parse("2025-10-12T07:43:44.882441Z"), true, 1, null },
                    { 23, "Dashboard", "Dashboard", "fas fa-fire", "/attendance-dashboard", null, 1, DateTime.Parse("2025-10-12T07:43:44.882441Z"), DateTime.Parse("2025-10-12T07:43:44.882441Z"), true, 1, "Dashboard" },
                    { 24, "Employee Registration", "Registration", "fa-solid fa-address-card", "/employee-registration", null, 2, DateTime.Parse("2025-10-12T07:43:44.882441Z"), DateTime.Parse("2025-10-12T07:43:44.882441Z"), true, 1, "Management" },
                    { 25, "Manual Attendance", "Mannual Attendance", "fa-solid fa-users-rectangle", "/mark-attendance", null, 7, DateTime.Parse("2025-10-12T07:43:44.882441Z"), DateTime.Parse("2025-10-12T07:43:44.882441Z"), true, 1, null },
                    { 26, "Apply Over Time", "Apply Over Time", "fa-solid fa-users-gear", "/ot-apply", null, 8, DateTime.Parse("2025-10-12T07:43:44.882441Z"), DateTime.Parse("2025-10-12T07:43:44.882441Z"), true, 1, null },
                    { 27, "Apply Leave", "Apply Leave", "fa-solid fa-person-walking-arrow-right", "/apply-leave", null, 9, DateTime.Parse("2025-10-12T07:43:44.882441Z"), DateTime.Parse("2025-10-12T07:43:44.882441Z"), true, 1, null },
                    { 28, "Advance Payment", "Advance Payment", "fa-solid fa-money-bill", "/advance-payment", null, 10, DateTime.Parse("2025-10-12T07:43:44.882441Z"), DateTime.Parse("2025-10-12T07:43:44.882441Z"), true, 1, null },
                    { 29, "Job Scheduling", "Scheduling", "fas fa-calendar-days", "/job-scheduling", null, 11, DateTime.Parse("2025-10-12T07:43:44.882441Z"), DateTime.Parse("2025-10-12T07:43:44.882441Z"), true, 1, null },
                    { 30, "Salary Advance Report", "Salary Advance", "fa-solid fa-wallet", "/advance-report", null, 13, DateTime.Parse("2025-10-12T07:43:44.882441Z"), DateTime.Parse("2025-10-12T07:43:44.882441Z"), true, 1, null },
                    { 31, "Payroll Report", "Payslip", "fa-solid fa-receipt", "/payroll-report", null, 14, DateTime.Parse("2025-10-12T07:43:44.882441Z"), DateTime.Parse("2025-10-12T07:43:44.882441Z"), true, 1, null },
                    { 32, "Daily Wages Report", "Daily-Wages", "fa-solid fa-user-group", "/daily-wages", null, 15, DateTime.Parse("2025-10-12T07:43:44.882441Z"), DateTime.Parse("2025-10-12T07:43:44.882441Z"), true, 1, null },
                    { 33, "Over Time Report", "Over Time", "fas fa-user-clock", "/Overreports", null, 16, DateTime.Parse("2025-10-12T07:43:44.882441Z"), DateTime.Parse("2025-10-12T07:43:44.882441Z"), true, 1, null },
                    { 34, "Transfer Report", "Transfer", "fas fa-arrow-right-arrow-left", "/transferreport", null, 18, DateTime.Parse("2025-10-12T07:43:44.882441Z"), DateTime.Parse("2025-10-12T07:43:44.882441Z"), true, 1, null },
                    { 35, "Job Scheduling Report", "Scheduling", "fa-solid fa-calendar", "/job-scheduling-report", null, 19, DateTime.Parse("2025-10-12T07:43:44.882441Z"), DateTime.Parse("2025-10-12T07:43:44.882441Z"), true, 1, null },
                    { 36, "Designation Master", "Designation", "fas fa-briefcase", "/designation-master", null, 21, DateTime.Parse("2025-10-12T07:43:44.882441Z"), DateTime.Parse("2025-10-12T07:43:44.882441Z"), true, 1, null },
                    { 37, "Locations Master", "Locations", "fas fa-globe", "/locations-master", null, 22, DateTime.Parse("2025-10-12T07:43:44.882441Z"), DateTime.Parse("2025-10-12T07:43:44.882441Z"), true, 1, null },
                    { 38, "Leave Types Master", "Leave Types", "fas fa-user-slash", "/leave-types-master", null, 23, DateTime.Parse("2025-10-12T07:43:44.882441Z"), DateTime.Parse("2025-10-12T07:43:44.882441Z"), true, 1, null },
                    { 39, "Salary Packages Master", "Salary Packages", "fas fa-wallet", "/salary-packages-master", null, 24, DateTime.Parse("2025-10-12T07:43:44.882441Z"), DateTime.Parse("2025-10-12T07:43:44.882441Z"), true, 1, null },
                    { 40, "Shift Master", "Shift", "fas fa-fingerprint", "/shift-master", null, 25, DateTime.Parse("2025-10-12T07:43:44.882441Z"), DateTime.Parse("2025-10-12T07:43:44.882441Z"), true, 1, null },
                    { 41, "Job Master", "Job", "fa-solid fa-list-check", "/job", null, 26, DateTime.Parse("2025-10-12T07:43:44.882441Z"), DateTime.Parse("2025-10-12T07:43:44.882441Z"), true, 1, null },
                    { 42, "Attendance Report", "Attendance", "fas fa-building", "/attendance-report", null, 12, DateTime.Parse("2025-10-12T07:43:44.882441Z"), DateTime.Parse("2025-10-12T07:43:44.882441Z"), true, 1, "Report" },
                    { 43, "Department Master", "Department", "fas fa-building", "/department-master", null, 20, DateTime.Parse("2025-10-12T07:43:44.882441Z"), DateTime.Parse("2025-10-12T07:43:44.882441Z"), true, 1, "Masters" },

                    { 44, "Create GRN", "GRN", "fa-solid fa-people-carry-box", "/create-grn", null, 3, DateTime.Parse("2025-10-16T17:07:32.695642Z"), DateTime.Parse("2025-10-16T17:07:32.695642Z"), true, 2, "Purchase & GRN" },
                    { 45, "Dashboard", "Dashboard", "fas fa-fire", "/kitchen-dashboard", null, 1, DateTime.Parse("2025-10-16T17:07:32.695642Z"), DateTime.Parse("2025-10-16T17:07:32.695642Z"), true, 2, "Dashboard" },
                    { 46, "Store Inventory", "Store Inventory", "fa-solid fa-store", "/store-inventory", null, 6, DateTime.Parse("2025-10-16T17:07:32.695642Z"), DateTime.Parse("2025-10-16T17:07:32.695642Z"), true, 2, "Store Management" },
                    { 47, "Transfer Request", "Transfer Request", "fa-solid fa-question", "/transfer-request", null, 10, DateTime.Parse("2025-10-16T17:07:32.695642Z"), DateTime.Parse("2025-10-16T17:07:32.695642Z"), true, 2, "Store Transfer" },

                    { 48, "Vendor Ledger", "Vendor Ledger", "fa-solid fa-truck", "/vendor-ledger", null, 4, DateTime.Parse("2025-10-16T17:07:32.695642Z"), DateTime.Parse("2025-10-16T17:07:32.695642Z"), true, 2, null },
                    { 49, "Store Adjustment", "Store Adjustment", "fa-solid fa-sliders", "/store-adjustment", null, 7, DateTime.Parse("2025-10-16T17:07:32.695642Z"), DateTime.Parse("2025-10-16T17:07:32.695642Z"), true, 2, null },
                    { 50, "Reorder Alert", "Reorder Alert", "fa-solid fa-cart-shopping", "/reorder-alert", null, 8, DateTime.Parse("2025-10-16T17:07:32.695642Z"), DateTime.Parse("2025-10-16T17:07:32.695642Z"), true, 2, null },
                    { 51, "Transfer Approve", "Transfer Approve", "fa-solid fa-thumbs-up", "/transfer-approve", null, 11, DateTime.Parse("2025-10-16T17:07:32.695642Z"), DateTime.Parse("2025-10-16T17:07:32.695642Z"), true, 2, null },
                    { 52, "Dispatch Entry", "Dispatch", "fa-solid fa-paper-plane", "/dispatch-entry", null, 12, DateTime.Parse("2025-10-16T17:07:32.695642Z"), DateTime.Parse("2025-10-16T17:07:32.695642Z"), true, 2, null },
                    { 53, "Receive Entry", "Receive", "fa-solid fa-satellite-dish", "/receive-entry", null, 13, DateTime.Parse("2025-10-16T17:07:32.695642Z"), DateTime.Parse("2025-10-16T17:07:32.695642Z"), true, 2, null },
                    { 54, "Actual Production", "Actual Production", "fa-solid fa-circle-check", "/actual-prod-entry", null, 16, DateTime.Parse("2025-10-16T17:07:32.695642Z"), DateTime.Parse("2025-10-16T17:07:32.695642Z"), true, 2, null },
                    { 56, "Wastage Entry", "Wastage Entry", "fa-solid fa-trash-can", "/wastage-entry", null, 17, DateTime.Parse("2025-10-16T17:07:32.695642Z"), DateTime.Parse("2025-10-16T17:07:32.695642Z"), true, 2, null },
                    { 57, "Wastage Report", "Wastage", "fa-solid fa-trash", "/wastage-report", null, 22, DateTime.Parse("2025-10-16T17:07:32.695642Z"), DateTime.Parse("2025-10-16T17:07:32.695642Z"), true, 2, null },
                    { 58, "Transfer Register", "Transfer Register", "fa-solid fa-arrow-up-from-bracket", "/transfer-register-report", null, 23, DateTime.Parse("2025-10-16T17:07:32.695642Z"), DateTime.Parse("2025-10-16T17:07:32.695642Z"), true, 2, null },
                    { 59, "GRN Report", "GRN Report", "fa-solid fa-parachute-box", "/grn-report", null, 24, DateTime.Parse("2025-10-16T17:07:32.695642Z"), DateTime.Parse("2025-10-16T17:07:32.695642Z"), true, 2, null },
                    { 60, "Plan vs Actual", "Plan vs Actual", "fa-solid fa-chart-line", "/plan-vs-actual-report", null, 25, DateTime.Parse("2025-10-16T17:07:32.695642Z"), DateTime.Parse("2025-10-16T17:07:32.695642Z"), true, 2, null },
                    { 61, "Expiry vs Aging", "Expiry vs Aging", "fa-solid fa-chart-column", "/expiry-vs-aging-report", null, 26, DateTime.Parse("2025-10-16T17:07:32.695642Z"), DateTime.Parse("2025-10-16T17:07:32.695642Z"), true, 2, null },
                    { 62, "Items", "Items", "fas fa-box-open", "/items", null, 28, DateTime.Parse("2025-10-16T17:07:32.695642Z"), DateTime.Parse("2025-10-16T17:07:32.695642Z"), true, 2, null },
                    { 63, "Vendors", "Vendors", "fas fa-truck", "/vendors", null, 29, DateTime.Parse("2025-10-16T17:07:32.695642Z"), DateTime.Parse("2025-10-16T17:07:32.695642Z"), true, 2, null },
                    { 64, "Recipe", "Recipe", "fas fa-utensils", "/recipe", null, 30, DateTime.Parse("2025-10-16T17:07:32.695642Z"), DateTime.Parse("2025-10-16T17:07:32.695642Z"), true, 2, null },
                    { 65, "Units", "Units", "fas fa-balance-scale", "/units", null, 31, DateTime.Parse("2025-10-16T17:07:32.695642Z"), DateTime.Parse("2025-10-16T17:07:32.695642Z"), true, 2, null },
                    { 66, "Production Plan", "Production Plan", "fa-solid fa-fire-burner", "/production-plan", null, 15, DateTime.Parse("2025-10-16T17:07:32.695642Z"), DateTime.Parse("2025-10-16T17:07:32.695642Z"), true, 2, "Kitchen" },
                    { 67, "Stock Ledger", "Stock Ledger", "fa-solid fa-cubes", "/stock-ledger-report", null, 21, DateTime.Parse("2025-10-16T17:07:32.695642Z"), DateTime.Parse("2025-10-16T17:07:32.695642Z"), true, 2, "Reports" },
                    { 68, "Stores", "Stores", "fas fa-store", "/stores", null, 27, DateTime.Parse("2025-10-16T17:07:32.695642Z"), DateTime.Parse("2025-10-16T17:07:32.695642Z"), true, 2, "Masters" },
                    { 69, "View Issue", "View Issue", "fas fa-table", "/view-issue", null, 18, DateTime.Parse("2025-11-12T10:22:37.123456Z"), DateTime.Parse("2025-11-12T10:22:37.123456Z"), true, 2, "Material Issue" },
                    { 70, "Single Material Issue", "Single Material Issue", "fas fa-file-alt", "/productissue", null, 19, DateTime.Parse("2025-11-12T10:22:37.123456Z"), DateTime.Parse("2025-11-12T10:22:37.123456Z"), true, 2, null },
                    { 71, "Bulk Material Issue", "Bulk Material Issue", "fas fa-list", "/viewallproduct", null, 20, DateTime.Parse("2025-11-12T10:22:37.123456Z"), DateTime.Parse("2025-11-12T10:22:37.123456Z"), true, 2, null },
                    { 72, "Item Category", "Item Category", "fas fa-tags", "/item-category", null, 32, DateTime.Parse("2025-11-12T10:22:37.123456Z"), DateTime.Parse("2025-11-12T10:22:37.123456Z"), true, 2, null }
                }
            );
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            // for (int id = 11; id <= 72; id++)
            // {
            //     migrationBuilder.DeleteData(schema: "public", table: "Menus", keyColumn: "MenuId", keyValue: id);
            // }
        }
    }
}