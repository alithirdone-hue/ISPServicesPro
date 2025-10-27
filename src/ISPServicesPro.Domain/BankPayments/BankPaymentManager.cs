using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using JetBrains.Annotations;
using Volo.Abp;
using Volo.Abp.Domain.Repositories;
using Volo.Abp.Domain.Services;
using Volo.Abp.Data;

namespace ISPServicesPro.BankPayments
{
    public abstract class BankPaymentManagerBase : DomainService
    {
        protected IBankPaymentRepository _bankPaymentRepository;

        public BankPaymentManagerBase(IBankPaymentRepository bankPaymentRepository)
        {
            _bankPaymentRepository = bankPaymentRepository;
        }

        public virtual async Task<BankPayment> CreateAsync(
        Guid bankBranchId, Guid personId, double paymentValue, DateTime paymentDate, string? subscriberMobile = null, string? notes = null, string? address = null, string? notificationNumber = null)
        {
            Check.NotNull(bankBranchId, nameof(bankBranchId));
            Check.NotNull(personId, nameof(personId));
            Check.NotNull(paymentDate, nameof(paymentDate));

            var bankPayment = new BankPayment(
             GuidGenerator.Create(),
             bankBranchId, personId, paymentValue, paymentDate, subscriberMobile, notes, address, notificationNumber
             );

            return await _bankPaymentRepository.InsertAsync(bankPayment);
        }

        public virtual async Task<BankPayment> UpdateAsync(
            Guid id,
            Guid bankBranchId, Guid personId, double paymentValue, DateTime paymentDate, string? subscriberMobile = null, string? notes = null, string? address = null, string? notificationNumber = null, [CanBeNull] string? concurrencyStamp = null
        )
        {
            Check.NotNull(bankBranchId, nameof(bankBranchId));
            Check.NotNull(personId, nameof(personId));
            Check.NotNull(paymentDate, nameof(paymentDate));

            var bankPayment = await _bankPaymentRepository.GetAsync(id);

            bankPayment.BankBranchId = bankBranchId;
            bankPayment.PersonId = personId;
            bankPayment.PaymentValue = paymentValue;
            bankPayment.PaymentDate = paymentDate;
            bankPayment.SubscriberMobile = subscriberMobile;
            bankPayment.Notes = notes;
            bankPayment.Address = address;
            bankPayment.NotificationNumber = notificationNumber;

            bankPayment.SetConcurrencyStampIfNotNull(concurrencyStamp);
            return await _bankPaymentRepository.UpdateAsync(bankPayment);
        }

    }
}