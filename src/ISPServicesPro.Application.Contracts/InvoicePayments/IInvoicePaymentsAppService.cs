using ISPServicesPro.Shared;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Volo.Abp.Application.Dtos;
using Volo.Abp.Application.Services;
using Volo.Abp.Content;
using ISPServicesPro.Shared;

namespace ISPServicesPro.InvoicePayments
{
    public partial interface IInvoicePaymentsAppService : IApplicationService
    {

        Task<PagedResultDto<InvoicePaymentWithNavigationPropertiesDto>> GetListAsync(GetInvoicePaymentsInput input);

        Task<InvoicePaymentWithNavigationPropertiesDto> GetWithNavigationPropertiesAsync(Guid id);

        Task<InvoicePaymentDto> GetAsync(Guid id);

        Task<PagedResultDto<LookupDto<Guid>>> GetPersonLookupAsync(LookupRequestDto input);

        Task<PagedResultDto<LookupDto<Guid>>> GetMoneyTransactionLookupAsync(LookupRequestDto input);

        Task DeleteAsync(Guid id);

        Task<InvoicePaymentDto> CreateAsync(InvoicePaymentCreateDto input);

        Task<InvoicePaymentDto> UpdateAsync(Guid id, InvoicePaymentUpdateDto input);

        Task<IRemoteStreamContent> GetListAsExcelFileAsync(InvoicePaymentExcelDownloadDto input);
        Task DeleteByIdsAsync(List<Guid> invoicepaymentIds);

        Task DeleteAllAsync(GetInvoicePaymentsInput input);
        Task<ISPServicesPro.Shared.DownloadTokenResultDto> GetDownloadTokenAsync();

    }
}