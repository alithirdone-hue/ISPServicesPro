using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Volo.Abp.Domain.Repositories;

namespace ISPServicesPro.BankPayments
{
    public partial interface IBankPaymentRepository : IRepository<BankPayment, Guid>
    {

        Task DeleteAllAsync(
            string? filterText = null,
            string? subscriberMobile = null,
            double? paymentValueMin = null,
            double? paymentValueMax = null,
            DateTime? paymentDateMin = null,
            DateTime? paymentDateMax = null,
            string? notes = null,
            string? address = null,
            string? notificationNumber = null,
            Guid? bankBranchId = null,
            Guid? personId = null,
            CancellationToken cancellationToken = default);
        Task<BankPaymentWithNavigationProperties> GetWithNavigationPropertiesAsync(
            Guid id,
            CancellationToken cancellationToken = default
        );

        Task<List<BankPaymentWithNavigationProperties>> GetListWithNavigationPropertiesAsync(
            string? filterText = null,
            string? subscriberMobile = null,
            double? paymentValueMin = null,
            double? paymentValueMax = null,
            DateTime? paymentDateMin = null,
            DateTime? paymentDateMax = null,
            string? notes = null,
            string? address = null,
            string? notificationNumber = null,
            Guid? bankBranchId = null,
            Guid? personId = null,
            string? sorting = null,
            int maxResultCount = int.MaxValue,
            int skipCount = 0,
            CancellationToken cancellationToken = default
        );

        Task<List<BankPayment>> GetListAsync(
                    string? filterText = null,
                    string? subscriberMobile = null,
                    double? paymentValueMin = null,
                    double? paymentValueMax = null,
                    DateTime? paymentDateMin = null,
                    DateTime? paymentDateMax = null,
                    string? notes = null,
                    string? address = null,
                    string? notificationNumber = null,
                    string? sorting = null,
                    int maxResultCount = int.MaxValue,
                    int skipCount = 0,
                    CancellationToken cancellationToken = default
                );

        Task<long> GetCountAsync(
            string? filterText = null,
            string? subscriberMobile = null,
            double? paymentValueMin = null,
            double? paymentValueMax = null,
            DateTime? paymentDateMin = null,
            DateTime? paymentDateMax = null,
            string? notes = null,
            string? address = null,
            string? notificationNumber = null,
            Guid? bankBranchId = null,
            Guid? personId = null,
            CancellationToken cancellationToken = default);
    }
}