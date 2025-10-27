using ISPServicesPro.InvoicePayments;
using ISPServicesPro.MoneyTransactions;
using ISPServicesPro.FundingMethods;
using ISPServicesPro.BankPayments;
using Volo.Abp.Identity;
using ISPServicesPro.People;
using ISPServicesPro.BankBranches;
using ISPServicesPro.Banks;
using ISPServicesPro.Regions;
using System;
using ISPServicesPro.Shared;
using Volo.Abp.AutoMapper;
using ISPServicesPro.Provinces;
using AutoMapper;

namespace ISPServicesPro;

public class ISPServicesProApplicationAutoMapperProfile : Profile
{
    public ISPServicesProApplicationAutoMapperProfile()
    {
        /* You can configure your AutoMapper mapping configuration here.
         * Alternatively, you can split your mapping configurations
         * into multiple profile classes for a better organization. */

        CreateMap<Province, ProvinceDto>();
        CreateMap<Province, ProvinceExcelDto>();

        CreateMap<Region, RegionDto>();
        CreateMap<Region, RegionExcelDto>();
        CreateMap<RegionWithNavigationProperties, RegionWithNavigationPropertiesDto>();
        CreateMap<Province, LookupDto<Guid>>().ForMember(dest => dest.DisplayName, opt => opt.MapFrom(src => src.Name));

        CreateMap<Bank, BankDto>();
        CreateMap<Bank, BankExcelDto>();

        CreateMap<BankBranch, BankBranchDto>();
        CreateMap<BankBranch, BankBranchExcelDto>();
        CreateMap<BankBranchWithNavigationProperties, BankBranchWithNavigationPropertiesDto>();
        CreateMap<Bank, LookupDto<Guid>>().ForMember(dest => dest.DisplayName, opt => opt.MapFrom(src => src.Name));

        CreateMap<Person, PersonDto>();
        CreateMap<Person, PersonExcelDto>();
        CreateMap<PersonWithNavigationProperties, PersonWithNavigationPropertiesDto>();
        CreateMap<Region, LookupDto<Guid>>().ForMember(dest => dest.DisplayName, opt => opt.MapFrom(src => src.Name));
        CreateMap<IdentityUser, LookupDto<Guid>>().ForMember(dest => dest.DisplayName, opt => opt.MapFrom(src => src.UserName));
        CreateMap<IdentityRole, LookupDto<Guid>>().ForMember(dest => dest.DisplayName, opt => opt.MapFrom(src => src.Name));

        CreateMap<BankPayment, BankPaymentDto>();
        CreateMap<BankPayment, BankPaymentExcelDto>();
        CreateMap<BankPaymentWithNavigationProperties, BankPaymentWithNavigationPropertiesDto>();
        CreateMap<BankBranch, LookupDto<Guid>>().ForMember(dest => dest.DisplayName, opt => opt.MapFrom(src => src.Name));
        CreateMap<Person, LookupDto<Guid>>().ForMember(dest => dest.DisplayName, opt => opt.MapFrom(src => src.FullNameArabic));

        CreateMap<FundingMethod, FundingMethodDto>();
        CreateMap<FundingMethod, FundingMethodExcelDto>();

        CreateMap<MoneyTransaction, MoneyTransactionDto>();
        CreateMap<MoneyTransaction, MoneyTransactionExcelDto>();
        CreateMap<MoneyTransactionWithNavigationProperties, MoneyTransactionWithNavigationPropertiesDto>();
        CreateMap<FundingMethod, LookupDto<Guid>>().ForMember(dest => dest.DisplayName, opt => opt.MapFrom(src => src.Title));

        CreateMap<InvoicePayment, InvoicePaymentDto>();
        CreateMap<InvoicePayment, InvoicePaymentExcelDto>();
        CreateMap<InvoicePaymentWithNavigationProperties, InvoicePaymentWithNavigationPropertiesDto>();
        CreateMap<MoneyTransaction, LookupDto<Guid>>().ForMember(dest => dest.DisplayName, opt => opt.MapFrom(src => src.Notes));
    }
}