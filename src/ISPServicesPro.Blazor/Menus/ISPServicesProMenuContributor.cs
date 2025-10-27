using System.Collections.Generic;
using Microsoft.AspNetCore.Authorization;
using System.Threading.Tasks;
using ISPServicesPro.Localization;
using ISPServicesPro.Permissions;
using Volo.Abp.AuditLogging.Blazor.Menus;
using Volo.Abp.Authorization.Permissions;
using Volo.Abp.Identity.Pro.Blazor.Navigation;
using Volo.Abp.LanguageManagement.Blazor.Menus;
using Volo.Abp.OpenIddict.Pro.Blazor.Menus;
using Volo.Abp.SettingManagement.Blazor.Menus;
using Volo.Abp.TextTemplateManagement.Blazor.Menus;
using Volo.Abp.UI.Navigation;
using Volo.Saas.Host.Blazor.Navigation;

namespace ISPServicesPro.Blazor.Menus;

public class ISPServicesProMenuContributor : IMenuContributor
{
    public async Task ConfigureMenuAsync(MenuConfigurationContext context)
    {
        if (context.Menu.Name == StandardMenus.Main)
        {
            await ConfigureMainMenuAsync(context);
        }
    }

    private Task ConfigureMainMenuAsync(MenuConfigurationContext context)
    {
        var l = context.GetLocalizer<ISPServicesProResource>();

        context.Menu.Items.Insert(
            0,
            new ApplicationMenuItem(
                ISPServicesProMenus.Home,
                l["Menu:Home"],
                "/",
                icon: "fas fa-home",
                order: 1
            )
        );

        //HostDashboard
        context.Menu.AddItem(
            new ApplicationMenuItem(
                ISPServicesProMenus.HostDashboard,
                l["Menu:Dashboard"],
                "~/HostDashboard",
                icon: "fa fa-line-chart",
                order: 2
            ).RequirePermissions(ISPServicesProPermissions.Dashboard.Host)
        );

        //TenantDashboard
        context.Menu.AddItem(
            new ApplicationMenuItem(
                ISPServicesProMenus.TenantDashboard,
                l["Menu:Dashboard"],
                "~/Dashboard",
                icon: "fa fa-line-chart",
                order: 2
            ).RequirePermissions(ISPServicesProPermissions.Dashboard.Tenant)
        );

        /* Example nested menu definition:

        context.Menu.AddItem(
            new ApplicationMenuItem("Menu0", "Menu Level 0")
            .AddItem(new ApplicationMenuItem("Menu0.1", "Menu Level 0.1", url: "/test01"))
            .AddItem(
                new ApplicationMenuItem("Menu0.2", "Menu Level 0.2")
                    .AddItem(new ApplicationMenuItem("Menu0.2.1", "Menu Level 0.2.1", url: "/test021"))
                    .AddItem(new ApplicationMenuItem("Menu0.2.2", "Menu Level 0.2.2")
                        .AddItem(new ApplicationMenuItem("Menu0.2.2.1", "Menu Level 0.2.2.1", "/test0221"))
                        .AddItem(new ApplicationMenuItem("Menu0.2.2.2", "Menu Level 0.2.2.2", "/test0222"))
                    )
                    .AddItem(new ApplicationMenuItem("Menu0.2.3", "Menu Level 0.2.3", url: "/test023"))
                    .AddItem(new ApplicationMenuItem("Menu0.2.4", "Menu Level 0.2.4", url: "/test024")
                        .AddItem(new ApplicationMenuItem("Menu0.2.4.1", "Menu Level 0.2.4.1", "/test0241"))
                )
                .AddItem(new ApplicationMenuItem("Menu0.2.5", "Menu Level 0.2.5", url: "/test025"))
            )
            .AddItem(new ApplicationMenuItem("Menu0.2", "Menu Level 0.2", url: "/test02"))
        );

        */

        //Administration
        var administration = context.Menu.GetAdministration();
        administration.Order = 4;

        //Administration->Identity
        administration.SetSubItemOrder(IdentityProMenus.GroupName, 1);

        //Administration->Saas
        administration.SetSubItemOrder(SaasHostMenus.GroupName, 2);

        //Administration->OpenIddict
        administration.SetSubItemOrder(OpenIddictProMenus.GroupName, 3);

        //Administration->Language Management
        administration.SetSubItemOrder(LanguageManagementMenus.GroupName, 5);

        //Administration->Text Template Management
        administration.SetSubItemOrder(TextTemplateManagementMenus.GroupName, 6);

        //Administration->Audit Logs
        administration.SetSubItemOrder(AbpAuditLoggingMenus.GroupName, 7);

        //Administration->Settings
        administration.SetSubItemOrder(SettingManagementMenus.GroupName, 8);

        context.Menu.AddItem(
            new ApplicationMenuItem(
                ISPServicesProMenus.Provinces,
                l["Menu:Provinces"],
                url: "/provinces",
                icon: "fa fa-file-alt",
                requiredPermissionName: ISPServicesProPermissions.Provinces.Default)
        );

        context.Menu.AddItem(
            new ApplicationMenuItem(
                ISPServicesProMenus.Regions,
                l["Menu:Regions"],
                url: "/regions",
                icon: "fa fa-file-alt",
                requiredPermissionName: ISPServicesProPermissions.Regions.Default)
        );

        context.Menu.AddItem(
            new ApplicationMenuItem(
                ISPServicesProMenus.Banks,
                l["Menu:Banks"],
                url: "/banks",
                icon: "fa fa-file-alt",
                requiredPermissionName: ISPServicesProPermissions.Banks.Default)
        );

        context.Menu.AddItem(
            new ApplicationMenuItem(
                ISPServicesProMenus.BankBranches,
                l["Menu:BankBranches"],
                url: "/bank-branches",
                icon: "fa fa-file-alt",
                requiredPermissionName: ISPServicesProPermissions.BankBranches.Default)
        );

        context.Menu.AddItem(
            new ApplicationMenuItem(
                ISPServicesProMenus.People,
                l["Menu:People"],
                url: "/people",
                icon: "fa fa-file-alt",
                requiredPermissionName: ISPServicesProPermissions.People.Default)
        );

        context.Menu.AddItem(
            new ApplicationMenuItem(
                ISPServicesProMenus.BankPayments,
                l["Menu:BankPayments"],
                url: "/bank-payments",
                icon: "fa fa-file-alt",
                requiredPermissionName: ISPServicesProPermissions.BankPayments.Default)
        );

        context.Menu.AddItem(
            new ApplicationMenuItem(
                ISPServicesProMenus.FundingMethods,
                l["Menu:FundingMethods"],
                url: "/funding-methods",
                icon: "fa fa-file-alt",
                requiredPermissionName: ISPServicesProPermissions.FundingMethods.Default)
        );

        context.Menu.AddItem(
            new ApplicationMenuItem(
                ISPServicesProMenus.MoneyTransactions,
                l["Menu:MoneyTransactions"],
                url: "/money-transactions",
                icon: "fa fa-file-alt",
                requiredPermissionName: ISPServicesProPermissions.MoneyTransactions.Default)
        );

        context.Menu.AddItem(
            new ApplicationMenuItem(
                ISPServicesProMenus.InvoicePayments,
                l["Menu:InvoicePayments"],
                url: "/invoice-payments",
                icon: "fa fa-file-alt",
                requiredPermissionName: ISPServicesProPermissions.InvoicePayments.Default)
        );
        return Task.CompletedTask;
    }
}