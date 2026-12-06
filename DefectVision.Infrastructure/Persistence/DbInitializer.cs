using DefectVision.Domain.Entities;
using DefectVision.Domain.Enums;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace DefectVision.Infrastructure.Persistence;

public static class DbInitializer
{
    public static async Task SeedAsync(
        DefectVisionDbContext context,
        RoleManager<ApplicationRole> roleManager,
        UserManager<ApplicationUser> userManager)
    {
        await context.Database.MigrateAsync();

        var roles = new[] { "Admin", "User" };
        foreach (var roleName in roles)
        {
            if (!await roleManager.RoleExistsAsync(roleName))
            {
                await roleManager.CreateAsync(new ApplicationRole(roleName));
            }
        }

        var modules = new[]
        {
            "ViscoRejectOverall",
            "Average",
            "DevicePackageSetup",
            "StationSetup",
            "RejectCodeSetup",
            "SeverityThresholdSetup",
            "User",
            "Role",
            "Permission",
            "Auth"
        };
        var actions = new[] { "View", "Add", "Update", "Delete" };

        var allDbPermissions = await context.Permissions.ToListAsync();
        var addedPermissions = false;

        foreach (var module in modules)
        {
            foreach (var action in actions)
            {
                if (!allDbPermissions.Any(p =>
                        p.ModuleName.Equals(module, StringComparison.OrdinalIgnoreCase) &&
                        p.Action.Equals(action, StringComparison.OrdinalIgnoreCase)))
                {
                    context.Permissions.Add(new Permission { ModuleName = module, Action = action });
                    addedPermissions = true;
                }
            }
        }

        if (addedPermissions)
        {
            await context.SaveChangesAsync();
            allDbPermissions = await context.Permissions.ToListAsync();
        }

        var adminRole = await roleManager.FindByNameAsync("Admin");
        var userRole = await roleManager.FindByNameAsync("User");

        if (adminRole != null)
        {
            var currentAdminPerms = await context.RolePermissions
                .Where(rp => rp.RoleId == adminRole.Id)
                .Select(rp => rp.PermissionId)
                .ToListAsync();

            var newAdminPerms = allDbPermissions
                .Where(p => !currentAdminPerms.Contains(p.Id))
                .ToList();

            foreach (var p in newAdminPerms)
            {
                context.RolePermissions.Add(new RolePermission { RoleId = adminRole.Id, PermissionId = p.Id });
            }
        }

        if (userRole != null)
        {
            var currentUserPerms = await context.RolePermissions
                .Where(rp => rp.RoleId == userRole.Id)
                .Select(rp => rp.PermissionId)
                .ToListAsync();

            var viewerModules = new[]
            {
                "ViscoRejectOverall",
                "Average",
                "DevicePackageSetup",
                "StationSetup",
                "RejectCodeSetup",
                "SeverityThresholdSetup"
            };
            var newUserPerms = allDbPermissions
                .Where(p => viewerModules.Contains(p.ModuleName) &&
                            p.Action.Equals("View", StringComparison.OrdinalIgnoreCase) &&
                            !currentUserPerms.Contains(p.Id))
                .ToList();

            foreach (var p in newUserPerms)
            {
                context.RolePermissions.Add(new RolePermission { RoleId = userRole.Id, PermissionId = p.Id });
            }
        }

        await context.SaveChangesAsync();

        if (!await userManager.Users.AnyAsync())
        {
            var adminUser = new ApplicationUser
            {
                UserName = "admin",
                Email = "admin@defectvision.local",
                EmailConfirmed = true,
                Status = UserStatus.Active,
                CreatedAt = DateTime.UtcNow
            };

            var createResult = await userManager.CreateAsync(adminUser, "Admin@123");
            if (createResult.Succeeded)
            {
                await userManager.AddToRoleAsync(adminUser, "Admin");
            }
        }

        await SeedSetupTablesAsync(context);

        var needRejects = !await context.ViscoRejectsOverall.AnyAsync();
        var needAverage = !await context.Averages.AnyAsync();

        if (needRejects || needAverage)
        {
            var excelPath = FindExcelPath();
            var connStr = context.Database.GetConnectionString();
            if (!string.IsNullOrEmpty(excelPath) && !string.IsNullOrEmpty(connStr))
            {
                await ExcelBulkImporter.ImportSheetsAsync(connStr, excelPath, needRejects, needAverage);
            }
        }
    }

    private static async Task SeedSetupTablesAsync(DefectVisionDbContext context)
    {
        if (!await context.DevicePackageSetups.AnyAsync())
        {
            context.DevicePackageSetups.AddRange(
                new DevicePackageSetup
                {
                    DeviceCode = "VEGA",
                    PackageName = "VEGA",
                    MatchPatterns = "VEGA,U9921B",
                    MaxX = 64,
                    MaxY = 15,
                    TotalUnits = 960,
                    ColsPerPanel = 16,
                    PanelCount = 4,
                    IsDefault = true,
                    IsActive = true,
                    SortOrder = 1
                },
                new DevicePackageSetup
                {
                    DeviceCode = "SPARROW",
                    PackageName = "SPARROW",
                    MatchPatterns = "SPARROW,U9927",
                    MaxX = 96,
                    MaxY = 20,
                    TotalUnits = 1920,
                    ColsPerPanel = 24,
                    PanelCount = 4,
                    IsDefault = false,
                    IsActive = true,
                    SortOrder = 2
                },
                new DevicePackageSetup
                {
                    DeviceCode = "SQUID",
                    PackageName = "SQUID",
                    MatchPatterns = "SQUID",
                    MaxX = 72,
                    MaxY = 17,
                    TotalUnits = 1224,
                    ColsPerPanel = 18,
                    PanelCount = 4,
                    IsDefault = false,
                    IsActive = true,
                    SortOrder = 3
                },
                new DevicePackageSetup
                {
                    DeviceCode = "SOLARIS",
                    PackageName = "SOLARIS",
                    MatchPatterns = "SOLARIS",
                    MaxX = 76,
                    MaxY = 17,
                    TotalUnits = 1292,
                    ColsPerPanel = 19,
                    PanelCount = 4,
                    IsDefault = false,
                    IsActive = true,
                    SortOrder = 4
                }
            );
            await context.SaveChangesAsync();
        }

        if (!await context.StationSetups.AnyAsync())
        {
            context.StationSetups.AddRange(
                new StationSetup { StationName = "Die Attach", AccentColor = "#3b82f6", SortOrder = 1, IsActive = true },
                new StationSetup { StationName = "Wire Bond", AccentColor = "#a855f7", SortOrder = 2, IsActive = true },
                new StationSetup { StationName = "Strip AOI", AccentColor = "#14b8a6", SortOrder = 3, IsActive = true },
                new StationSetup { StationName = "Lid AOI", AccentColor = "#f59e0b", SortOrder = 4, IsActive = true }
            );
            await context.SaveChangesAsync();
        }

        if (!await context.RejectCodeSetups.AnyAsync())
        {
            var stations = await context.StationSetups.ToDictionaryAsync(s => s.StationName, s => s.Id);
            int dieAttach = stations["Die Attach"];
            int wireBond = stations["Wire Bond"];
            int stripAoi = stations["Strip AOI"];
            int lidAoi = stations["Lid AOI"];

            context.RejectCodeSetups.AddRange(
                // Die Attach
                new RejectCodeSetup { StationSetupId = dieAttach, MachineRejectCode = 207, UserRejectCode = "ABF", DisplayLabel = "207 - ABF (ASIC BOND FAIL)", Description = "ABF (ASIC BOND FAIL)", SortOrder = 1 },
                new RejectCodeSetup { StationSetupId = dieAttach, MachineRejectCode = 316, UserRejectCode = "NO_MEMS", DisplayLabel = "316 - NO MEMS", Description = "NO MEMS", SortOrder = 2 },
                new RejectCodeSetup { StationSetupId = dieAttach, MachineRejectCode = 317, UserRejectCode = "MBF", DisplayLabel = "317 - MBF (MEMS BOND FAIL)", Description = "MBF (MEMS BOND FAIL)", SortOrder = 3 },
                new RejectCodeSetup { StationSetupId = dieAttach, MachineRejectCode = 315, UserRejectCode = "UNPROCESSED", DisplayLabel = "315 - Unprocessed", Description = "Unprocessed", SortOrder = 4 },

                // Wire Bond
                new RejectCodeSetup { StationSetupId = wireBond, MachineRejectCode = 314, UserRejectCode = "NSOL", DisplayLabel = "314 - NSOL (non stick on l)", Description = "NSOL (non stick on l)", SortOrder = 1 },
                new RejectCodeSetup { StationSetupId = wireBond, MachineRejectCode = 215, UserRejectCode = "NSOP", DisplayLabel = "215 - NSOP (non stick on pad)", Description = "NSOP (non stick on pad)", SortOrder = 2 },
                new RejectCodeSetup { StationSetupId = wireBond, MachineRejectCode = 230, UserRejectCode = "OTHERS", DisplayLabel = "230 - Others", Description = "Others", SortOrder = 3 },
                new RejectCodeSetup { StationSetupId = wireBond, MachineRejectCode = 315, UserRejectCode = "UNPROCESSED", DisplayLabel = "315 - Unprocessed", Description = "Unprocessed", SortOrder = 4 },
                new RejectCodeSetup { StationSetupId = wireBond, MachineRejectCode = null, UserRejectCode = "MBP", DisplayLabel = "MBP - Missing Wire / MBP", Description = "Missing Wire / MBP", SortOrder = 5 },
                new RejectCodeSetup { StationSetupId = wireBond, MachineRejectCode = null, UserRejectCode = "BDT", DisplayLabel = "BDT - Bond Tail", Description = "Bond Tail", SortOrder = 6 },
                new RejectCodeSetup { StationSetupId = wireBond, MachineRejectCode = null, UserRejectCode = "NBS", DisplayLabel = "NBS - No Ball Size", Description = "No Ball Size", SortOrder = 7 },

                // Strip AOI
                new RejectCodeSetup { StationSetupId = stripAoi, MachineRejectCode = 202, UserRejectCode = "TA", DisplayLabel = "202 - TA : PARTICLES (environment)", Description = "TA : PARTICLES (environment)", SortOrder = 1 },
                new RejectCodeSetup { StationSetupId = stripAoi, MachineRejectCode = 233, UserRejectCode = "CS", DisplayLabel = "233 - CS : CORNER SHOWN (solder dispense)", Description = "CS : CORNER SHOWN (solder dispense)", SortOrder = 2 },
                new RejectCodeSetup { StationSetupId = stripAoi, MachineRejectCode = 210, UserRejectCode = "EC", DisplayLabel = "210 - EC : EPOXY COVERAGE (coating)", Description = "EC : EPOXY COVERAGE (coating)", SortOrder = 3 },
                new RejectCodeSetup { StationSetupId = stripAoi, MachineRejectCode = 216, UserRejectCode = "MB", DisplayLabel = "216 - MB : MISSING BOND (wire bond)", Description = "MB : MISSING BOND (wire bond)", SortOrder = 4 },
                new RejectCodeSetup { StationSetupId = stripAoi, MachineRejectCode = 302, UserRejectCode = "ISS", DisplayLabel = "302 - ISS : INSUFFICIENT SOLDERPASTE", Description = "ISS : INSUFFICIENT SOLDERPASTE", SortOrder = 5 },
                new RejectCodeSetup { StationSetupId = stripAoi, MachineRejectCode = 206, UserRejectCode = "ND", DisplayLabel = "206 - ND : NO DIE (die attach)", Description = "ND : NO DIE (die attach)", SortOrder = 6 },
                new RejectCodeSetup { StationSetupId = stripAoi, MachineRejectCode = 269, UserRejectCode = "MSO", DisplayLabel = "269 - MSO : MISSING SOLDER", Description = "MSO : MISSING SOLDER", SortOrder = 7 },
                new RejectCodeSetup { StationSetupId = stripAoi, MachineRejectCode = null, UserRejectCode = "EXS", DisplayLabel = "EXS - Extra / Excess", Description = "Extra / Excess", SortOrder = 8 },
                new RejectCodeSetup { StationSetupId = stripAoi, MachineRejectCode = null, UserRejectCode = "SB", DisplayLabel = "SB - Solder Ball", Description = "Solder Ball", SortOrder = 9 },
                new RejectCodeSetup { StationSetupId = stripAoi, MachineRejectCode = null, UserRejectCode = "NC", DisplayLabel = "NC - No Coating", Description = "No Coating", SortOrder = 10 },

                // Lid AOI
                new RejectCodeSetup { StationSetupId = lidAoi, MachineRejectCode = 236, UserRejectCode = "NL", DisplayLabel = "236 - NL : NO LID (lid attach)", Description = "NL : NO LID (lid attach)", SortOrder = 1 },
                new RejectCodeSetup { StationSetupId = lidAoi, MachineRejectCode = 238, UserRejectCode = "LP", DisplayLabel = "238 - LP : LID PLACEMENT", Description = "LP : LID PLACEMENT", SortOrder = 2 },
                new RejectCodeSetup { StationSetupId = lidAoi, MachineRejectCode = 239, UserRejectCode = "LD", DisplayLabel = "239 - LD : LID DEFORMED", Description = "LD : LID DEFORMED", SortOrder = 3 },
                new RejectCodeSetup { StationSetupId = lidAoi, MachineRejectCode = 240, UserRejectCode = "LR", DisplayLabel = "240 - LR : LID ROTATION", Description = "LR : LID ROTATION", SortOrder = 4 },
                new RejectCodeSetup { StationSetupId = lidAoi, MachineRejectCode = 241, UserRejectCode = "LCK", DisplayLabel = "241 - LCK : LCP LID CRACK", Description = "LCK : LCP LID CRACK", SortOrder = 5 },
                new RejectCodeSetup { StationSetupId = lidAoi, MachineRejectCode = 245, UserRejectCode = "CML", DisplayLabel = "245 - CML : CONTAMINATED ON LCP LID SURFACE", Description = "CML : CONTAMINATED ON LCP LID SURFACE", SortOrder = 6 },
                new RejectCodeSetup { StationSetupId = lidAoi, MachineRejectCode = 276, UserRejectCode = "WLO", DisplayLabel = "276 - WLO : WRONG LID ORIENTATION", Description = "WLO : WRONG LID ORIENTATION", SortOrder = 7 },
                new RejectCodeSetup { StationSetupId = lidAoi, MachineRejectCode = 277, UserRejectCode = "EOL", DisplayLabel = "277 - EOL : EPOXY ON LID", Description = "EOL : EPOXY ON LID", SortOrder = 8 },
                new RejectCodeSetup { StationSetupId = lidAoi, MachineRejectCode = 278, UserRejectCode = "LT", DisplayLabel = "278 - LT : LID TILT", Description = "LT : LID TILT", SortOrder = 9 },
                new RejectCodeSetup { StationSetupId = lidAoi, MachineRejectCode = 306, UserRejectCode = "LSC", DisplayLabel = "306 - LSC : SCRATCHES ON METAL LID", Description = "LSC : SCRATCHES ON METAL LID", SortOrder = 10 }
            );
            await context.SaveChangesAsync();
        }

        if (!await context.SeverityThresholdSetups.AnyAsync())
        {
            context.SeverityThresholdSetups.AddRange(
                new SeverityThresholdSetup { ThresholdGroup = "UnitRejectCount", LevelName = "Zero", MinValue = 0m, MaxValue = 0m, ColorHex = "#008000", SortOrder = 1 },
                new SeverityThresholdSetup { ThresholdGroup = "UnitRejectCount", LevelName = "Clean", MinValue = 1m, MaxValue = 10m, ColorHex = "#FFC0CB", SortOrder = 2 },
                new SeverityThresholdSetup { ThresholdGroup = "UnitRejectCount", LevelName = "Moderate", MinValue = 11m, MaxValue = 20m, ColorHex = "#FFA500", SortOrder = 3 },
                new SeverityThresholdSetup { ThresholdGroup = "UnitRejectCount", LevelName = "High", MinValue = 21m, MaxValue = 30m, ColorHex = "#FF4500", SortOrder = 4 },
                new SeverityThresholdSetup { ThresholdGroup = "UnitRejectCount", LevelName = "Critical", MinValue = 31m, MaxValue = null, ColorHex = "#FF0000", SortOrder = 5 },

                new SeverityThresholdSetup { ThresholdGroup = "StationYieldPct", LevelName = "Healthy", MinValue = 98m, MaxValue = 100m, ColorHex = "#22c55e", SortOrder = 1 },
                new SeverityThresholdSetup { ThresholdGroup = "StationYieldPct", LevelName = "Watch", MinValue = 95m, MaxValue = 97.99m, ColorHex = "#f59e0b", SortOrder = 2 },
                new SeverityThresholdSetup { ThresholdGroup = "StationYieldPct", LevelName = "Critical", MinValue = 0m, MaxValue = 94.99m, ColorHex = "#ef4444", SortOrder = 3 }
            );
            await context.SaveChangesAsync();
        }
    }

    private static string? FindExcelPath()
    {
        const string fileName = "UGP_IFX_VISCO_Rejects_Overall.xlsx";
        var candidates = new[]
        {
            Path.Combine(AppContext.BaseDirectory, fileName),
            Path.Combine(Directory.GetCurrentDirectory(), fileName),
            Path.Combine(Directory.GetParent(Directory.GetCurrentDirectory())?.FullName ?? string.Empty, fileName)
        };

        return candidates.FirstOrDefault(File.Exists);
    }
}
