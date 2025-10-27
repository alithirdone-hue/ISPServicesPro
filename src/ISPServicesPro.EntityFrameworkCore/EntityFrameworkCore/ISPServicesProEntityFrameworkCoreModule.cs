using ISPServicesPro.InvoicePayments;
using ISPServicesPro.MoneyTransactions;
using ISPServicesPro.FundingMethods;
using ISPServicesPro.BankPayments;
using ISPServicesPro.People;
using ISPServicesPro.BankBranches;
using ISPServicesPro.Banks;
using ISPServicesPro.Regions;
using ISPServicesPro.Provinces;
using System;
using Microsoft.Extensions.DependencyInjection;
using Volo.Abp.Uow;
using Volo.Abp.AuditLogging.EntityFrameworkCore;
using Volo.Abp.BackgroundJobs.EntityFrameworkCore;
using Volo.Abp.EntityFrameworkCore;
using Volo.Abp.EntityFrameworkCore.SqlServer;
using Volo.Abp.FeatureManagement.EntityFrameworkCore;
using Volo.Abp.Identity.EntityFrameworkCore;
using Volo.Abp.LanguageManagement.EntityFrameworkCore;
using Volo.Abp.Modularity;
using Volo.Abp.PermissionManagement.EntityFrameworkCore;
using Volo.Abp.SettingManagement.EntityFrameworkCore;
using Volo.Abp.TextTemplateManagement.EntityFrameworkCore;
using Volo.Saas.EntityFrameworkCore;
using Volo.Abp.BlobStoring.Database.EntityFrameworkCore;
using Volo.Abp.Gdpr;
using Volo.Abp.OpenIddict.EntityFrameworkCore;

namespace ISPServicesPro.EntityFrameworkCore;

[DependsOn(
    typeof(ISPServicesProDomainModule),
    typeof(AbpIdentityProEntityFrameworkCoreModule),
    typeof(AbpOpenIddictProEntityFrameworkCoreModule),
    typeof(AbpPermissionManagementEntityFrameworkCoreModule),
    typeof(AbpSettingManagementEntityFrameworkCoreModule),
    typeof(AbpEntityFrameworkCoreSqlServerModule),
    typeof(AbpBackgroundJobsEntityFrameworkCoreModule),
    typeof(AbpAuditLoggingEntityFrameworkCoreModule),
    typeof(AbpFeatureManagementEntityFrameworkCoreModule),
    typeof(LanguageManagementEntityFrameworkCoreModule),
    typeof(SaasEntityFrameworkCoreModule),
    typeof(TextTemplateManagementEntityFrameworkCoreModule),
    typeof(AbpGdprEntityFrameworkCoreModule),
    typeof(BlobStoringDatabaseEntityFrameworkCoreModule)
    )]
public class ISPServicesProEntityFrameworkCoreModule : AbpModule
{
    public override void PreConfigureServices(ServiceConfigurationContext context)
    {
        ISPServicesProEfCoreEntityExtensionMappings.Configure();
    }

    public override void ConfigureServices(ServiceConfigurationContext context)
    {
        context.Services.AddAbpDbContext<ISPServicesProDbContext>(options =>
        {
            /* Remove "includeAllEntities: true" to create
             * default repositories only for aggregate roots */
            options.AddDefaultRepositories(includeAllEntities: true);
            options.AddRepository<Province, Provinces.EfCoreProvinceRepository>();

            options.AddRepository<Region, Regions.EfCoreRegionRepository>();

            options.AddRepository<Bank, Banks.EfCoreBankRepository>();

            options.AddRepository<BankBranch, BankBranches.EfCoreBankBranchRepository>();

            options.AddRepository<Person, People.EfCorePersonRepository>();

            options.AddRepository<BankPayment, BankPayments.EfCoreBankPaymentRepository>();

            options.AddRepository<FundingMethod, FundingMethods.EfCoreFundingMethodRepository>();

            options.AddRepository<MoneyTransaction, MoneyTransactions.EfCoreMoneyTransactionRepository>();

            options.AddRepository<InvoicePayment, InvoicePayments.EfCoreInvoicePaymentRepository>();

        });

        Configure<AbpDbContextOptions>(options =>
        {
            /* The main point to change your DBMS.
             * See also ISPServicesProDbContextFactory for EF Core tooling. */
            options.UseSqlServer();
        });

    }
}