using ISPServicesPro.Shared;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Volo.Abp.Application.Dtos;
using Volo.Abp.Application.Services;
using Volo.Abp.Content;
using ISPServicesPro.Shared;

namespace ISPServicesPro.People
{
    public partial interface IPeopleAppService : IApplicationService
    {

        Task<PagedResultDto<PersonWithNavigationPropertiesDto>> GetListAsync(GetPeopleInput input);

        Task<PersonWithNavigationPropertiesDto> GetWithNavigationPropertiesAsync(Guid id);

        Task<PersonDto> GetAsync(Guid id);

        Task<PagedResultDto<LookupDto<Guid>>> GetRegionLookupAsync(LookupRequestDto input);

        Task<PagedResultDto<LookupDto<Guid>>> GetIdentityUserLookupAsync(LookupRequestDto input);

        Task<PagedResultDto<LookupDto<Guid>>> GetIdentityRoleLookupAsync(LookupRequestDto input);

        Task DeleteAsync(Guid id);

        Task<PersonDto> CreateAsync(PersonCreateDto input);

        Task<PersonDto> UpdateAsync(Guid id, PersonUpdateDto input);

        Task<IRemoteStreamContent> GetListAsExcelFileAsync(PersonExcelDownloadDto input);
        Task DeleteByIdsAsync(List<Guid> personIds);

        Task DeleteAllAsync(GetPeopleInput input);
        Task<ISPServicesPro.Shared.DownloadTokenResultDto> GetDownloadTokenAsync();

    }
}