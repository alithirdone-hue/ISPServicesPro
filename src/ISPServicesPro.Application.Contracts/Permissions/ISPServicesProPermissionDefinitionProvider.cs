using ISPServicesPro.Localization;
using Volo.Abp.Authorization.Permissions;
using Volo.Abp.Localization;
using Volo.Abp.MultiTenancy;

namespace ISPServicesPro.Permissions;

public class ISPServicesProPermissionDefinitionProvider : PermissionDefinitionProvider
{
    public override void Define(IPermissionDefinitionContext context)
    {
        var myGroup = context.AddGroup(ISPServicesProPermissions.GroupName);

        myGroup.AddPermission(ISPServicesProPermissions.Dashboard.Host, L("Permission:Dashboard"), MultiTenancySides.Host);
        myGroup.AddPermission(ISPServicesProPermissions.Dashboard.Tenant, L("Permission:Dashboard"), MultiTenancySides.Tenant);

        //Define your own permissions here. Example:
        //myGroup.AddPermission(ISPServicesProPermissions.MyPermission1, L("Permission:MyPermission1"));

        var provincePermission = myGroup.AddPermission(ISPServicesProPermissions.Provinces.Default, L("Permission:Provinces"));
        provincePermission.AddChild(ISPServicesProPermissions.Provinces.Create, L("Permission:Create"));
        provincePermission.AddChild(ISPServicesProPermissions.Provinces.Edit, L("Permission:Edit"));
        provincePermission.AddChild(ISPServicesProPermissions.Provinces.Delete, L("Permission:Delete"));

        var regionPermission = myGroup.AddPermission(ISPServicesProPermissions.Regions.Default, L("Permission:Regions"));
        regionPermission.AddChild(ISPServicesProPermissions.Regions.Create, L("Permission:Create"));
        regionPermission.AddChild(ISPServicesProPermissions.Regions.Edit, L("Permission:Edit"));
        regionPermission.AddChild(ISPServicesProPermissions.Regions.Delete, L("Permission:Delete"));

        var bankPermission = myGroup.AddPermission(ISPServicesProPermissions.Banks.Default, L("Permission:Banks"));
        bankPermission.AddChild(ISPServicesProPermissions.Banks.Create, L("Permission:Create"));
        bankPermission.AddChild(ISPServicesProPermissions.Banks.Edit, L("Permission:Edit"));
        bankPermission.AddChild(ISPServicesProPermissions.Banks.Delete, L("Permission:Delete"));

        var bankBranchPermission = myGroup.AddPermission(ISPServicesProPermissions.BankBranches.Default, L("Permission:BankBranches"));
        bankBranchPermission.AddChild(ISPServicesProPermissions.BankBranches.Create, L("Permission:Create"));
        bankBranchPermission.AddChild(ISPServicesProPermissions.BankBranches.Edit, L("Permission:Edit"));
        bankBranchPermission.AddChild(ISPServicesProPermissions.BankBranches.Delete, L("Permission:Delete"));

        var personPermission = myGroup.AddPermission(ISPServicesProPermissions.People.Default, L("Permission:People"));
        personPermission.AddChild(ISPServicesProPermissions.People.Create, L("Permission:Create"));
        personPermission.AddChild(ISPServicesProPermissions.People.Edit, L("Permission:Edit"));
        personPermission.AddChild(ISPServicesProPermissions.People.Delete, L("Permission:Delete"));

        var bankPaymentPermission = myGroup.AddPermission(ISPServicesProPermissions.BankPayments.Default, L("Permission:BankPayments"));
        bankPaymentPermission.AddChild(ISPServicesProPermissions.BankPayments.Create, L("Permission:Create"));
        bankPaymentPermission.AddChild(ISPServicesProPermissions.BankPayments.Edit, L("Permission:Edit"));
        bankPaymentPermission.AddChild(ISPServicesProPermissions.BankPayments.Delete, L("Permission:Delete"));

        var fundingMethodPermission = myGroup.AddPermission(ISPServicesProPermissions.FundingMethods.Default, L("Permission:FundingMethods"));
        fundingMethodPermission.AddChild(ISPServicesProPermissions.FundingMethods.Create, L("Permission:Create"));
        fundingMethodPermission.AddChild(ISPServicesProPermissions.FundingMethods.Edit, L("Permission:Edit"));
        fundingMethodPermission.AddChild(ISPServicesProPermissions.FundingMethods.Delete, L("Permission:Delete"));

        var moneyTransactionPermission = myGroup.AddPermission(ISPServicesProPermissions.MoneyTransactions.Default, L("Permission:MoneyTransactions"));
        moneyTransactionPermission.AddChild(ISPServicesProPermissions.MoneyTransactions.Create, L("Permission:Create"));
        moneyTransactionPermission.AddChild(ISPServicesProPermissions.MoneyTransactions.Edit, L("Permission:Edit"));
        moneyTransactionPermission.AddChild(ISPServicesProPermissions.MoneyTransactions.Delete, L("Permission:Delete"));

        var invoicePaymentPermission = myGroup.AddPermission(ISPServicesProPermissions.InvoicePayments.Default, L("Permission:InvoicePayments"));
        invoicePaymentPermission.AddChild(ISPServicesProPermissions.InvoicePayments.Create, L("Permission:Create"));
        invoicePaymentPermission.AddChild(ISPServicesProPermissions.InvoicePayments.Edit, L("Permission:Edit"));
        invoicePaymentPermission.AddChild(ISPServicesProPermissions.InvoicePayments.Delete, L("Permission:Delete"));
    }

    private static LocalizableString L(string name)
    {
        return LocalizableString.Create<ISPServicesProResource>(name);
    }
}