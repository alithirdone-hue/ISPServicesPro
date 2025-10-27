using ISPServicesPro.Shared;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Volo.Abp.Application.Dtos;
using Volo.Abp.Application.Services;
using Volo.Abp.Content;
using ISPServicesPro.Shared;

namespace ISPServicesPro.BankBranches
{
    public partial interface IBankBranchesAppService : IApplicationService
    {

        Task<PagedResultDto<BankBranchWithNavigationPropertiesDto>> GetListAsync(GetBankBranchesInput input);

        Task<BankBranchWithNavigationPropertiesDto> GetWithNavigationPropertiesAsync(Guid id);

        Task<BankBranchDto> GetAsync(Guid id);

        Task<PagedResultDto<LookupDto<Guid>>> GetBankLookupAsync(LookupRequestDto input);

        Task DeleteAsync(Guid id);

        Task<BankBranchDto> CreateAsync(BankBranchCreateDto input);

        Task<BankBranchDto> UpdateAsync(Guid id, BankBranchUpdateDto input);

        Task<IRemoteStreamContent> GetListAsExcelFileAsync(BankBranchExcelDownloadDto input);
        Task DeleteByIdsAsync(List<Guid> bankbranchIds);

        Task DeleteAllAsync(GetBankBranchesInput input);
        Task<ISPServicesPro.Shared.DownloadTokenResultDto> GetDownloadTokenAsync();

    }
}