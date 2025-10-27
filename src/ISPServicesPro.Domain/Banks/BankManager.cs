using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using JetBrains.Annotations;
using Volo.Abp;
using Volo.Abp.Domain.Repositories;
using Volo.Abp.Domain.Services;
using Volo.Abp.Data;

namespace ISPServicesPro.Banks
{
    public abstract class BankManagerBase : DomainService
    {
        protected IBankRepository _bankRepository;

        public BankManagerBase(IBankRepository bankRepository)
        {
            _bankRepository = bankRepository;
        }

        public virtual async Task<Bank> CreateAsync(
        string name, int order, bool isActive)
        {
            Check.NotNullOrWhiteSpace(name, nameof(name));

            var bank = new Bank(
             GuidGenerator.Create(),
             name, order, isActive
             );

            return await _bankRepository.InsertAsync(bank);
        }

        public virtual async Task<Bank> UpdateAsync(
            Guid id,
            string name, int order, bool isActive, [CanBeNull] string? concurrencyStamp = null
        )
        {
            Check.NotNullOrWhiteSpace(name, nameof(name));

            var bank = await _bankRepository.GetAsync(id);

            bank.Name = name;
            bank.Order = order;
            bank.IsActive = isActive;

            bank.SetConcurrencyStampIfNotNull(concurrencyStamp);
            return await _bankRepository.UpdateAsync(bank);
        }

    }
}