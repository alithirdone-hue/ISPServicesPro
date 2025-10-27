using ISPServicesPro.InvoicePayments;
using ISPServicesPro.MoneyTransactions;
using ISPServicesPro.FundingMethods;
using ISPServicesPro.BankPayments;
using ISPServicesPro.People;
using ISPServicesPro.BankBranches;
using ISPServicesPro.Banks;
using ISPServicesPro.Regions;
using Volo.Abp.AutoMapper;
using ISPServicesPro.Provinces;
using AutoMapper;

namespace ISPServicesPro.Blazor;

public class ISPServicesProBlazorAutoMapperProfile : Profile
{
    public ISPServicesProBlazorAutoMapperProfile()
    {
        //Define your AutoMapper configuration here for the Blazor project.

        CreateMap<ProvinceDto, ProvinceUpdateDto>();

        CreateMap<RegionDto, RegionUpdateDto>();

        CreateMap<BankDto, BankUpdateDto>();

        CreateMap<BankBranchDto, BankBranchUpdateDto>();

        CreateMap<PersonDto, PersonUpdateDto>();

        CreateMap<BankPaymentDto, BankPaymentUpdateDto>();

        CreateMap<FundingMethodDto, FundingMethodUpdateDto>();

        CreateMap<MoneyTransactionDto, MoneyTransactionUpdateDto>();

        CreateMap<InvoicePaymentDto, InvoicePaymentUpdateDto>();
    }
}