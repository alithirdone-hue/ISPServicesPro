using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Volo.Abp.Application.Dtos;
using Volo.Abp.Application.Services;
using Volo.Abp.Content;
using ISPServicesPro.Shared;

namespace ISPServicesPro.Provinces
{
    public partial interface IProvincesAppService : IApplicationService
    {

        Task<PagedResultDto<ProvinceDto>> GetListAsync(GetProvincesInput input);

        Task<ProvinceDto> GetAsync(Guid id);

        Task DeleteAsync(Guid id);

        Task<ProvinceDto> CreateAsync(ProvinceCreateDto input);

        Task<ProvinceDto> UpdateAsync(Guid id, ProvinceUpdateDto input);

        Task<IRemoteStreamContent> GetListAsExcelFileAsync(ProvinceExcelDownloadDto input);
        Task DeleteByIdsAsync(List<Guid> provinceIds);

        Task DeleteAllAsync(GetProvincesInput input);
        Task<ISPServicesPro.Shared.DownloadTokenResultDto> GetDownloadTokenAsync();

    }
}