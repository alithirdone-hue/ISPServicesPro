using ISPServicesPro.InvoicePayments;
using ISPServicesPro.MoneyTransactions;
using ISPServicesPro.FundingMethods;
using ISPServicesPro.BankPayments;
using ISPServicesPro.People;
using ISPServicesPro.BankBranches;
using ISPServicesPro.Banks;
using ISPServicesPro.Regions;
using ISPServicesPro.Provinces;
using Volo.Abp.EntityFrameworkCore.Modeling;
using Microsoft.EntityFrameworkCore;
using Volo.Abp.AuditLogging.EntityFrameworkCore;
using Volo.Abp.BackgroundJobs.EntityFrameworkCore;
using Volo.Abp.BlobStoring.Database.EntityFrameworkCore;
using Volo.Abp.Data;
using Volo.Abp.DependencyInjection;
using Volo.Abp.EntityFrameworkCore;
using Volo.Abp.FeatureManagement.EntityFrameworkCore;
using Volo.Abp.Identity;
using Volo.Abp.Identity.EntityFrameworkCore;
using Volo.Abp.LanguageManagement.EntityFrameworkCore;
using Volo.Abp.PermissionManagement.EntityFrameworkCore;
using Volo.Abp.SettingManagement.EntityFrameworkCore;
using Volo.Abp.TextTemplateManagement.EntityFrameworkCore;
using Volo.Saas.EntityFrameworkCore;
using Volo.Saas.Editions;
using Volo.Saas.Tenants;
using Volo.Abp.Gdpr;
using Volo.Abp.OpenIddict.EntityFrameworkCore;

namespace ISPServicesPro.EntityFrameworkCore;

[ReplaceDbContext(typeof(IIdentityProDbContext))]
[ReplaceDbContext(typeof(ISaasDbContext))]
[ConnectionStringName("Default")]
public class ISPServicesProDbContext :
    AbpDbContext<ISPServicesProDbContext>,
    IIdentityProDbContext,
    ISaasDbContext
{
    public DbSet<InvoicePayment> InvoicePayments { get; set; } = null!;
    public DbSet<MoneyTransaction> MoneyTransactions { get; set; } = null!;
    public DbSet<FundingMethod> FundingMethods { get; set; } = null!;
    public DbSet<BankPayment> BankPayments { get; set; } = null!;
    public DbSet<Person> People { get; set; } = null!;
    public DbSet<BankBranch> BankBranches { get; set; } = null!;
    public DbSet<Bank> Banks { get; set; } = null!;
    public DbSet<Region> Regions { get; set; } = null!;
    public DbSet<Province> Provinces { get; set; } = null!;
    /* Add DbSet properties for your Aggregate Roots / Entities here. */

    #region Entities from the modules

    /* Notice: We only implemented IIdentityProDbContext and ISaasDbContext
     * and replaced them for this DbContext. This allows you to perform JOIN
     * queries for the entities of these modules over the repositories easily. You
     * typically don't need that for other modules. But, if you need, you can
     * implement the DbContext interface of the needed module and use ReplaceDbContext
     * attribute just like IIdentityProDbContext and ISaasDbContext.
     *
     * More info: Replacing a DbContext of a module ensures that the related module
     * uses this DbContext on runtime. Otherwise, it will use its own DbContext class.
     */

    // Identity
    public DbSet<IdentityUser> Users { get; set; }
    public DbSet<IdentityRole> Roles { get; set; }
    public DbSet<IdentityClaimType> ClaimTypes { get; set; }
    public DbSet<OrganizationUnit> OrganizationUnits { get; set; }
    public DbSet<IdentitySecurityLog> SecurityLogs { get; set; }
    public DbSet<IdentityLinkUser> LinkUsers { get; set; }
    public DbSet<IdentityUserDelegation> UserDelegations { get; set; }
    public DbSet<IdentitySession> Sessions { get; set; }

    // SaaS
    public DbSet<Tenant> Tenants { get; set; }
    public DbSet<Edition> Editions { get; set; }
    public DbSet<TenantConnectionString> TenantConnectionStrings { get; set; }

    #endregion

    public ISPServicesProDbContext(DbContextOptions<ISPServicesProDbContext> options)
        : base(options)
    {

    }

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        /* Include modules to your migration db context */

        builder.ConfigurePermissionManagement();
        builder.ConfigureSettingManagement();
        builder.ConfigureBackgroundJobs();
        builder.ConfigureAuditLogging();
        builder.ConfigureIdentityPro();
        builder.ConfigureOpenIddictPro();
        builder.ConfigureFeatureManagement();
        builder.ConfigureLanguageManagement();
        builder.ConfigureSaas();
        builder.ConfigureTextTemplateManagement();
        builder.ConfigureBlobStoring();
        builder.ConfigureGdpr();

        /* Configure your own tables/entities inside here */

        //builder.Entity<YourEntity>(b =>
        //{
        //    b.ToTable(ISPServicesProConsts.DbTablePrefix + "YourEntities", ISPServicesProConsts.DbSchema);
        //    b.ConfigureByConvention(); //auto configure for the base class props
        //    //...
        //});
        if (builder.IsHostDatabase())
        {
            builder.Entity<Province>(b =>
            {
                b.ToTable(ISPServicesProConsts.DbTablePrefix + "Provinces", ISPServicesProConsts.DbSchema);
                b.ConfigureByConvention();
                b.Property(x => x.Name).HasColumnName(nameof(Province.Name)).IsRequired();
                b.Property(x => x.Order).HasColumnName(nameof(Province.Order));
                b.Property(x => x.IsActive).HasColumnName(nameof(Province.IsActive));
            });

        }
        if (builder.IsHostDatabase())
        {
            builder.Entity<Region>(b =>
            {
                b.ToTable(ISPServicesProConsts.DbTablePrefix + "Regions", ISPServicesProConsts.DbSchema);
                b.ConfigureByConvention();
                b.Property(x => x.Name).HasColumnName(nameof(Region.Name)).IsRequired();
                b.Property(x => x.Order).HasColumnName(nameof(Region.Order));
                b.Property(x => x.IsActive).HasColumnName(nameof(Region.IsActive));
                b.HasOne<Province>().WithMany().IsRequired().HasForeignKey(x => x.ProvinceId).OnDelete(DeleteBehavior.NoAction);
            });

        }
        if (builder.IsHostDatabase())
        {
            builder.Entity<Bank>(b =>
            {
                b.ToTable(ISPServicesProConsts.DbTablePrefix + "Banks", ISPServicesProConsts.DbSchema);
                b.ConfigureByConvention();
                b.Property(x => x.Name).HasColumnName(nameof(Bank.Name)).IsRequired();
                b.Property(x => x.Order).HasColumnName(nameof(Bank.Order));
                b.Property(x => x.IsActive).HasColumnName(nameof(Bank.IsActive));
            });

        }
        if (builder.IsHostDatabase())
        {
            builder.Entity<BankBranch>(b =>
            {
                b.ToTable(ISPServicesProConsts.DbTablePrefix + "BankBranches", ISPServicesProConsts.DbSchema);
                b.ConfigureByConvention();
                b.Property(x => x.Name).HasColumnName(nameof(BankBranch.Name)).IsRequired();
                b.Property(x => x.Address).HasColumnName(nameof(BankBranch.Address)).IsRequired();
                b.Property(x => x.Order).HasColumnName(nameof(BankBranch.Order));
                b.Property(x => x.IsActive).HasColumnName(nameof(BankBranch.IsActive));
                b.HasOne<Bank>().WithMany().IsRequired().HasForeignKey(x => x.BankId).OnDelete(DeleteBehavior.NoAction);
            });

        }
        if (builder.IsHostDatabase())
        {

        }
        if (builder.IsHostDatabase())
        {

        }
        if (builder.IsHostDatabase())
        {

        }
        if (builder.IsHostDatabase())
        {
            builder.Entity<Person>(b =>
            {
                b.ToTable(ISPServicesProConsts.DbTablePrefix + "People", ISPServicesProConsts.DbSchema);
                b.ConfigureByConvention();
                b.Property(x => x.UserName).HasColumnName(nameof(Person.UserName)).IsRequired();
                b.Property(x => x.FirstName).HasColumnName(nameof(Person.FirstName)).IsRequired();
                b.Property(x => x.LastName).HasColumnName(nameof(Person.LastName)).IsRequired();
                b.Property(x => x.FullNameArabic).HasColumnName(nameof(Person.FullNameArabic)).IsRequired();
                b.Property(x => x.Mobile).HasColumnName(nameof(Person.Mobile)).IsRequired();
                b.Property(x => x.Phone).HasColumnName(nameof(Person.Phone)).IsRequired();
                b.Property(x => x.BirthDate).HasColumnName(nameof(Person.BirthDate));
                b.Property(x => x.MinBalance).HasColumnName(nameof(Person.MinBalance));
                b.Property(x => x.Balance).HasColumnName(nameof(Person.Balance));
                b.Property(x => x.Address).HasColumnName(nameof(Person.Address)).IsRequired();
                b.Property(x => x.PosName).HasColumnName(nameof(Person.PosName));
                b.Property(x => x.IsClosed).HasColumnName(nameof(Person.IsClosed));
                b.Property(x => x.ClosedDate).HasColumnName(nameof(Person.ClosedDate));
                b.Property(x => x.Order).HasColumnName(nameof(Person.Order));
                b.Property(x => x.IsActive).HasColumnName(nameof(Person.IsActive));
                b.HasOne<Region>().WithMany().IsRequired().HasForeignKey(x => x.RegionId).OnDelete(DeleteBehavior.NoAction);
                b.HasOne<IdentityUser>().WithMany().IsRequired().HasForeignKey(x => x.IdentityUserId).OnDelete(DeleteBehavior.NoAction);
                b.HasOne<IdentityRole>().WithMany().IsRequired().HasForeignKey(x => x.IdentityRoleId).OnDelete(DeleteBehavior.NoAction);
            });

        }
        if (builder.IsHostDatabase())
        {

        }
        if (builder.IsHostDatabase())
        {
            builder.Entity<BankPayment>(b =>
            {
                b.ToTable(ISPServicesProConsts.DbTablePrefix + "BankPayments", ISPServicesProConsts.DbSchema);
                b.ConfigureByConvention();
                b.Property(x => x.SubscriberMobile).HasColumnName(nameof(BankPayment.SubscriberMobile));
                b.Property(x => x.PaymentValue).HasColumnName(nameof(BankPayment.PaymentValue));
                b.Property(x => x.PaymentDate).HasColumnName(nameof(BankPayment.PaymentDate));
                b.Property(x => x.Notes).HasColumnName(nameof(BankPayment.Notes));
                b.Property(x => x.Address).HasColumnName(nameof(BankPayment.Address));
                b.Property(x => x.NotificationNumber).HasColumnName(nameof(BankPayment.NotificationNumber));
                b.HasOne<BankBranch>().WithMany().IsRequired().HasForeignKey(x => x.BankBranchId).OnDelete(DeleteBehavior.NoAction);
                b.HasOne<Person>().WithMany().IsRequired().HasForeignKey(x => x.PersonId).OnDelete(DeleteBehavior.NoAction);
            });

        }
        if (builder.IsHostDatabase())
        {
            builder.Entity<FundingMethod>(b =>
            {
                b.ToTable(ISPServicesProConsts.DbTablePrefix + "FundingMethods", ISPServicesProConsts.DbSchema);
                b.ConfigureByConvention();
                b.Property(x => x.Title).HasColumnName(nameof(FundingMethod.Title)).IsRequired();
                b.Property(x => x.Order).HasColumnName(nameof(FundingMethod.Order));
                b.Property(x => x.IsActive).HasColumnName(nameof(FundingMethod.IsActive));
            });

        }
        if (builder.IsHostDatabase())
        {
            builder.Entity<MoneyTransaction>(b =>
            {
                b.ToTable(ISPServicesProConsts.DbTablePrefix + "MoneyTransactions", ISPServicesProConsts.DbSchema);
                b.ConfigureByConvention();
                b.Property(x => x.Value).HasColumnName(nameof(MoneyTransaction.Value));
                b.Property(x => x.CreditBefore).HasColumnName(nameof(MoneyTransaction.CreditBefore));
                b.Property(x => x.CreditAfter).HasColumnName(nameof(MoneyTransaction.CreditAfter));
                b.Property(x => x.Notes).HasColumnName(nameof(MoneyTransaction.Notes));
                b.Property(x => x.SmsStatus).HasColumnName(nameof(MoneyTransaction.SmsStatus));
                b.Property(x => x.Msg).HasColumnName(nameof(MoneyTransaction.Msg));
                b.HasOne<FundingMethod>().WithMany().IsRequired().HasForeignKey(x => x.FundingMethodId).OnDelete(DeleteBehavior.NoAction);
                b.HasOne<Person>().WithMany().IsRequired().HasForeignKey(x => x.PersonId).OnDelete(DeleteBehavior.NoAction);
            });

        }
        if (builder.IsHostDatabase())
        {
            builder.Entity<InvoicePayment>(b =>
            {
                b.ToTable(ISPServicesProConsts.DbTablePrefix + "InvoicePayments", ISPServicesProConsts.DbSchema);
                b.ConfigureByConvention();
                b.Property(x => x.PhoneNumberPaidFor).HasColumnName(nameof(InvoicePayment.PhoneNumberPaidFor)).IsRequired();
                b.Property(x => x.SubscriberMobile).HasColumnName(nameof(InvoicePayment.SubscriberMobile));
                b.Property(x => x.Value).HasColumnName(nameof(InvoicePayment.Value));
                b.Property(x => x.Notes).HasColumnName(nameof(InvoicePayment.Notes));
                b.HasOne<Person>().WithMany().IsRequired().HasForeignKey(x => x.PersonId).OnDelete(DeleteBehavior.NoAction);
                b.HasOne<MoneyTransaction>().WithMany().IsRequired().HasForeignKey(x => x.MoneyTransactionId).OnDelete(DeleteBehavior.NoAction);
            });

        }
    }
}