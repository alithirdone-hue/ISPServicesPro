using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Volo.Abp.Application.Dtos;
using Volo.Abp.Application.Services;
using Volo.Abp.Content;
using ISPServicesPro.Shared;

namespace ISPServicesPro.FundingMethods
{
    public partial interface IFundingMethodsAppService : IApplicationService
    {

        Task<PagedResultDto<FundingMethodDto>> GetListAsync(GetFundingMethodsInput input);

        Task<FundingMethodDto> GetAsync(Guid id);

        Task DeleteAsync(Guid id);

        Task<FundingMethodDto> CreateAsync(FundingMethodCreateDto input);

        Task<FundingMethodDto> UpdateAsync(Guid id, FundingMethodUpdateDto input);

        Task<IRemoteStreamContent> GetListAsExcelFileAsync(FundingMethodExcelDownloadDto input);
        Task DeleteByIdsAsync(List<Guid> fundingmethodIds);

        Task DeleteAllAsync(GetFundingMethodsInput input);
        Task<ISPServicesPro.Shared.DownloadTokenResultDto> GetDownloadTokenAsync();

    }
}