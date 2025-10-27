using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Volo.Abp.Application.Dtos;
using Volo.Abp.Application.Services;
using Volo.Abp.Content;
using ISPServicesPro.Shared;

namespace ISPServicesPro.Banks
{
    public partial interface IBanksAppService : IApplicationService
    {

        Task<PagedResultDto<BankDto>> GetListAsync(GetBanksInput input);

        Task<BankDto> GetAsync(Guid id);

        Task DeleteAsync(Guid id);

        Task<BankDto> CreateAsync(BankCreateDto input);

        Task<BankDto> UpdateAsync(Guid id, BankUpdateDto input);

        Task<IRemoteStreamContent> GetListAsExcelFileAsync(BankExcelDownloadDto input);
        Task DeleteByIdsAsync(List<Guid> bankIds);

        Task DeleteAllAsync(GetBanksInput input);
        Task<ISPServicesPro.Shared.DownloadTokenResultDto> GetDownloadTokenAsync();

    }
}