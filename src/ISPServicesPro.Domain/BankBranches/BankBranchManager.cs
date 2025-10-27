using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using JetBrains.Annotations;
using Volo.Abp;
using Volo.Abp.Domain.Repositories;
using Volo.Abp.Domain.Services;
using Volo.Abp.Data;

namespace ISPServicesPro.BankBranches
{
    public abstract class BankBranchManagerBase : DomainService
    {
        protected IBankBranchRepository _bankBranchRepository;

        public BankBranchManagerBase(IBankBranchRepository bankBranchRepository)
        {
            _bankBranchRepository = bankBranchRepository;
        }

        public virtual async Task<BankBranch> CreateAsync(
        Guid bankId, string name, string address, int order, bool isActive)
        {
            Check.NotNull(bankId, nameof(bankId));
            Check.NotNullOrWhiteSpace(name, nameof(name));
            Check.NotNullOrWhiteSpace(address, nameof(address));

            var bankBranch = new BankBranch(
             GuidGenerator.Create(),
             bankId, name, address, order, isActive
             );

            return await _bankBranchRepository.InsertAsync(bankBranch);
        }

        public virtual async Task<BankBranch> UpdateAsync(
            Guid id,
            Guid bankId, string name, string address, int order, bool isActive, [CanBeNull] string? concurrencyStamp = null
        )
        {
            Check.NotNull(bankId, nameof(bankId));
            Check.NotNullOrWhiteSpace(name, nameof(name));
            Check.NotNullOrWhiteSpace(address, nameof(address));

            var bankBranch = await _bankBranchRepository.GetAsync(id);

            bankBranch.BankId = bankId;
            bankBranch.Name = name;
            bankBranch.Address = address;
            bankBranch.Order = order;
            bankBranch.IsActive = isActive;

            bankBranch.SetConcurrencyStampIfNotNull(concurrencyStamp);
            return await _bankBranchRepository.UpdateAsync(bankBranch);
        }

    }
}