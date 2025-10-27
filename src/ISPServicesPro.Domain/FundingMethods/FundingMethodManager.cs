using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using JetBrains.Annotations;
using Volo.Abp;
using Volo.Abp.Domain.Repositories;
using Volo.Abp.Domain.Services;
using Volo.Abp.Data;

namespace ISPServicesPro.FundingMethods
{
    public abstract class FundingMethodManagerBase : DomainService
    {
        protected IFundingMethodRepository _fundingMethodRepository;

        public FundingMethodManagerBase(IFundingMethodRepository fundingMethodRepository)
        {
            _fundingMethodRepository = fundingMethodRepository;
        }

        public virtual async Task<FundingMethod> CreateAsync(
        string title, int order, bool isActive)
        {
            Check.NotNullOrWhiteSpace(title, nameof(title));

            var fundingMethod = new FundingMethod(
             GuidGenerator.Create(),
             title, order, isActive
             );

            return await _fundingMethodRepository.InsertAsync(fundingMethod);
        }

        public virtual async Task<FundingMethod> UpdateAsync(
            Guid id,
            string title, int order, bool isActive, [CanBeNull] string? concurrencyStamp = null
        )
        {
            Check.NotNullOrWhiteSpace(title, nameof(title));

            var fundingMethod = await _fundingMethodRepository.GetAsync(id);

            fundingMethod.Title = title;
            fundingMethod.Order = order;
            fundingMethod.IsActive = isActive;

            fundingMethod.SetConcurrencyStampIfNotNull(concurrencyStamp);
            return await _fundingMethodRepository.UpdateAsync(fundingMethod);
        }

    }
}