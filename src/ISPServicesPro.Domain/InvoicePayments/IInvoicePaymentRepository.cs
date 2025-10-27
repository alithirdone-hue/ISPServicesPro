using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Volo.Abp.Domain.Repositories;

namespace ISPServicesPro.InvoicePayments
{
    public partial interface IInvoicePaymentRepository : IRepository<InvoicePayment, Guid>
    {

        Task DeleteAllAsync(
            string? filterText = null,
            string? phoneNumberPaidFor = null,
            string? subscriberMobile = null,
            double? valueMin = null,
            double? valueMax = null,
            string? notes = null,
            Guid? personId = null,
            Guid? moneyTransactionId = null,
            CancellationToken cancellationToken = default);
        Task<InvoicePaymentWithNavigationProperties> GetWithNavigationPropertiesAsync(
            Guid id,
            CancellationToken cancellationToken = default
        );

        Task<List<InvoicePaymentWithNavigationProperties>> GetListWithNavigationPropertiesAsync(
            string? filterText = null,
            string? phoneNumberPaidFor = null,
            string? subscriberMobile = null,
            double? valueMin = null,
            double? valueMax = null,
            string? notes = null,
            Guid? personId = null,
            Guid? moneyTransactionId = null,
            string? sorting = null,
            int maxResultCount = int.MaxValue,
            int skipCount = 0,
            CancellationToken cancellationToken = default
        );

        Task<List<InvoicePayment>> GetListAsync(
                    string? filterText = null,
                    string? phoneNumberPaidFor = null,
                    string? subscriberMobile = null,
                    double? valueMin = null,
                    double? valueMax = null,
                    string? notes = null,
                    string? sorting = null,
                    int maxResultCount = int.MaxValue,
                    int skipCount = 0,
                    CancellationToken cancellationToken = default
                );

        Task<long> GetCountAsync(
            string? filterText = null,
            string? phoneNumberPaidFor = null,
            string? subscriberMobile = null,
            double? valueMin = null,
            double? valueMax = null,
            string? notes = null,
            Guid? personId = null,
            Guid? moneyTransactionId = null,
            CancellationToken cancellationToken = default);
    }
}