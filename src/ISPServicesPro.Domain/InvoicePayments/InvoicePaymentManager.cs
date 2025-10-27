using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using JetBrains.Annotations;
using Volo.Abp;
using Volo.Abp.Domain.Repositories;
using Volo.Abp.Domain.Services;
using Volo.Abp.Data;

namespace ISPServicesPro.InvoicePayments
{
    public abstract class InvoicePaymentManagerBase : DomainService
    {
        protected IInvoicePaymentRepository _invoicePaymentRepository;

        public InvoicePaymentManagerBase(IInvoicePaymentRepository invoicePaymentRepository)
        {
            _invoicePaymentRepository = invoicePaymentRepository;
        }

        public virtual async Task<InvoicePayment> CreateAsync(
        Guid personId, Guid moneyTransactionId, string phoneNumberPaidFor, double value, string? subscriberMobile = null, string? notes = null)
        {
            Check.NotNull(personId, nameof(personId));
            Check.NotNull(moneyTransactionId, nameof(moneyTransactionId));
            Check.NotNullOrWhiteSpace(phoneNumberPaidFor, nameof(phoneNumberPaidFor));

            var invoicePayment = new InvoicePayment(
             GuidGenerator.Create(),
             personId, moneyTransactionId, phoneNumberPaidFor, value, subscriberMobile, notes
             );

            return await _invoicePaymentRepository.InsertAsync(invoicePayment);
        }

        public virtual async Task<InvoicePayment> UpdateAsync(
            Guid id,
            Guid personId, Guid moneyTransactionId, string phoneNumberPaidFor, double value, string? subscriberMobile = null, string? notes = null, [CanBeNull] string? concurrencyStamp = null
        )
        {
            Check.NotNull(personId, nameof(personId));
            Check.NotNull(moneyTransactionId, nameof(moneyTransactionId));
            Check.NotNullOrWhiteSpace(phoneNumberPaidFor, nameof(phoneNumberPaidFor));

            var invoicePayment = await _invoicePaymentRepository.GetAsync(id);

            invoicePayment.PersonId = personId;
            invoicePayment.MoneyTransactionId = moneyTransactionId;
            invoicePayment.PhoneNumberPaidFor = phoneNumberPaidFor;
            invoicePayment.Value = value;
            invoicePayment.SubscriberMobile = subscriberMobile;
            invoicePayment.Notes = notes;

            invoicePayment.SetConcurrencyStampIfNotNull(concurrencyStamp);
            return await _invoicePaymentRepository.UpdateAsync(invoicePayment);
        }

    }
}