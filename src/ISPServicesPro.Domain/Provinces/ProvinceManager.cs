using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using JetBrains.Annotations;
using Volo.Abp;
using Volo.Abp.Domain.Repositories;
using Volo.Abp.Domain.Services;
using Volo.Abp.Data;

namespace ISPServicesPro.Provinces
{
    public abstract class ProvinceManagerBase : DomainService
    {
        protected IProvinceRepository _provinceRepository;

        public ProvinceManagerBase(IProvinceRepository provinceRepository)
        {
            _provinceRepository = provinceRepository;
        }

        public virtual async Task<Province> CreateAsync(
        string name, int order, bool isActive)
        {
            Check.NotNullOrWhiteSpace(name, nameof(name));

            var province = new Province(
             GuidGenerator.Create(),
             name, order, isActive
             );

            return await _provinceRepository.InsertAsync(province);
        }

        public virtual async Task<Province> UpdateAsync(
            Guid id,
            string name, int order, bool isActive, [CanBeNull] string? concurrencyStamp = null
        )
        {
            Check.NotNullOrWhiteSpace(name, nameof(name));

            var province = await _provinceRepository.GetAsync(id);

            province.Name = name;
            province.Order = order;
            province.IsActive = isActive;

            province.SetConcurrencyStampIfNotNull(concurrencyStamp);
            return await _provinceRepository.UpdateAsync(province);
        }

    }
}