using ISPServicesPro.Shared;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Volo.Abp.Application.Dtos;
using Volo.Abp.Application.Services;
using Volo.Abp.Content;
using ISPServicesPro.Shared;

namespace ISPServicesPro.BankPayments
{
    public partial interface IBankPaymentsAppService : IApplicationService
    {

        Task<PagedResultDto<BankPaymentWithNavigationPropertiesDto>> GetListAsync(GetBankPaymentsInput input);

        Task<BankPaymentWithNavigationPropertiesDto> GetWithNavigationPropertiesAsync(Guid id);

        Task<BankPaymentDto> GetAsync(Guid id);

        Task<PagedResultDto<LookupDto<Guid>>> GetBankBranchLookupAsync(LookupRequestDto input);

        Task<PagedResultDto<LookupDto<Guid>>> GetPersonLookupAsync(LookupRequestDto input);

        Task DeleteAsync(Guid id);

        Task<BankPaymentDto> CreateAsync(BankPaymentCreateDto input);

        Task<BankPaymentDto> UpdateAsync(Guid id, BankPaymentUpdateDto input);

        Task<IRemoteStreamContent> GetListAsExcelFileAsync(BankPaymentExcelDownloadDto input);
        Task DeleteByIdsAsync(List<Guid> bankpaymentIds);

        Task DeleteAllAsync(GetBankPaymentsInput input);
        Task<ISPServicesPro.Shared.DownloadTokenResultDto> GetDownloadTokenAsync();

    }
}