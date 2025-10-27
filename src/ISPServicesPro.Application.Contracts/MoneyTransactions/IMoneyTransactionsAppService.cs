using ISPServicesPro.Shared;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Volo.Abp.Application.Dtos;
using Volo.Abp.Application.Services;
using Volo.Abp.Content;
using ISPServicesPro.Shared;

namespace ISPServicesPro.MoneyTransactions
{
    public partial interface IMoneyTransactionsAppService : IApplicationService
    {

        Task<PagedResultDto<MoneyTransactionWithNavigationPropertiesDto>> GetListAsync(GetMoneyTransactionsInput input);

        Task<MoneyTransactionWithNavigationPropertiesDto> GetWithNavigationPropertiesAsync(Guid id);

        Task<MoneyTransactionDto> GetAsync(Guid id);

        Task<PagedResultDto<LookupDto<Guid>>> GetFundingMethodLookupAsync(LookupRequestDto input);

        Task<PagedResultDto<LookupDto<Guid>>> GetPersonLookupAsync(LookupRequestDto input);

        Task DeleteAsync(Guid id);

        Task<MoneyTransactionDto> CreateAsync(MoneyTransactionCreateDto input);

        Task<MoneyTransactionDto> UpdateAsync(Guid id, MoneyTransactionUpdateDto input);

        Task<IRemoteStreamContent> GetListAsExcelFileAsync(MoneyTransactionExcelDownloadDto input);
        Task DeleteByIdsAsync(List<Guid> moneytransactionIds);

        Task DeleteAllAsync(GetMoneyTransactionsInput input);
        Task<ISPServicesPro.Shared.DownloadTokenResultDto> GetDownloadTokenAsync();

    }
}