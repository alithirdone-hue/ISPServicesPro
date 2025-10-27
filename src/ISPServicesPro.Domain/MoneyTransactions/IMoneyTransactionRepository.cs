using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Volo.Abp.Domain.Repositories;

namespace ISPServicesPro.MoneyTransactions
{
    public partial interface IMoneyTransactionRepository : IRepository<MoneyTransaction, Guid>
    {

        Task DeleteAllAsync(
            string? filterText = null,
            double? valueMin = null,
            double? valueMax = null,
            double? creditBeforeMin = null,
            double? creditBeforeMax = null,
            double? creditAfterMin = null,
            double? creditAfterMax = null,
            string? notes = null,
            bool? smsStatus = null,
            string? msg = null,
            Guid? fundingMethodId = null,
            Guid? personId = null,
            CancellationToken cancellationToken = default);
        Task<MoneyTransactionWithNavigationProperties> GetWithNavigationPropertiesAsync(
            Guid id,
            CancellationToken cancellationToken = default
        );

        Task<List<MoneyTransactionWithNavigationProperties>> GetListWithNavigationPropertiesAsync(
            string? filterText = null,
            double? valueMin = null,
            double? valueMax = null,
            double? creditBeforeMin = null,
            double? creditBeforeMax = null,
            double? creditAfterMin = null,
            double? creditAfterMax = null,
            string? notes = null,
            bool? smsStatus = null,
            string? msg = null,
            Guid? fundingMethodId = null,
            Guid? personId = null,
            string? sorting = null,
            int maxResultCount = int.MaxValue,
            int skipCount = 0,
            CancellationToken cancellationToken = default
        );

        Task<List<MoneyTransaction>> GetListAsync(
                    string? filterText = null,
                    double? valueMin = null,
                    double? valueMax = null,
                    double? creditBeforeMin = null,
                    double? creditBeforeMax = null,
                    double? creditAfterMin = null,
                    double? creditAfterMax = null,
                    string? notes = null,
                    bool? smsStatus = null,
                    string? msg = null,
                    string? sorting = null,
                    int maxResultCount = int.MaxValue,
                    int skipCount = 0,
                    CancellationToken cancellationToken = default
                );

        Task<long> GetCountAsync(
            string? filterText = null,
            double? valueMin = null,
            double? valueMax = null,
            double? creditBeforeMin = null,
            double? creditBeforeMax = null,
            double? creditAfterMin = null,
            double? creditAfterMax = null,
            string? notes = null,
            bool? smsStatus = null,
            string? msg = null,
            Guid? fundingMethodId = null,
            Guid? personId = null,
            CancellationToken cancellationToken = default);
    }
}