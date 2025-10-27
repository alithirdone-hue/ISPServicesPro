using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using JetBrains.Annotations;
using Volo.Abp;
using Volo.Abp.Domain.Repositories;
using Volo.Abp.Domain.Services;
using Volo.Abp.Data;

namespace ISPServicesPro.MoneyTransactions
{
    public abstract class MoneyTransactionManagerBase : DomainService
    {
        protected IMoneyTransactionRepository _moneyTransactionRepository;

        public MoneyTransactionManagerBase(IMoneyTransactionRepository moneyTransactionRepository)
        {
            _moneyTransactionRepository = moneyTransactionRepository;
        }

        public virtual async Task<MoneyTransaction> CreateAsync(
        Guid fundingMethodId, Guid personId, double value, double creditBefore, double creditAfter, bool smsStatus, string? notes = null, string? msg = null)
        {
            Check.NotNull(fundingMethodId, nameof(fundingMethodId));
            Check.NotNull(personId, nameof(personId));

            var moneyTransaction = new MoneyTransaction(
             GuidGenerator.Create(),
             fundingMethodId, personId, value, creditBefore, creditAfter, smsStatus, notes, msg
             );

            return await _moneyTransactionRepository.InsertAsync(moneyTransaction);
        }

        public virtual async Task<MoneyTransaction> UpdateAsync(
            Guid id,
            Guid fundingMethodId, Guid personId, double value, double creditBefore, double creditAfter, bool smsStatus, string? notes = null, string? msg = null, [CanBeNull] string? concurrencyStamp = null
        )
        {
            Check.NotNull(fundingMethodId, nameof(fundingMethodId));
            Check.NotNull(personId, nameof(personId));

            var moneyTransaction = await _moneyTransactionRepository.GetAsync(id);

            moneyTransaction.FundingMethodId = fundingMethodId;
            moneyTransaction.PersonId = personId;
            moneyTransaction.Value = value;
            moneyTransaction.CreditBefore = creditBefore;
            moneyTransaction.CreditAfter = creditAfter;
            moneyTransaction.SmsStatus = smsStatus;
            moneyTransaction.Notes = notes;
            moneyTransaction.Msg = msg;

            moneyTransaction.SetConcurrencyStampIfNotNull(concurrencyStamp);
            return await _moneyTransactionRepository.UpdateAsync(moneyTransaction);
        }

    }
}