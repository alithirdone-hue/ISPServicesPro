using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Volo.Abp.Domain.Repositories;

namespace ISPServicesPro.BankBranches
{
    public partial interface IBankBranchRepository : IRepository<BankBranch, Guid>
    {

        Task DeleteAllAsync(
            string? filterText = null,
            string? name = null,
            string? address = null,
            int? orderMin = null,
            int? orderMax = null,
            bool? isActive = null,
            Guid? bankId = null,
            CancellationToken cancellationToken = default);
        Task<BankBranchWithNavigationProperties> GetWithNavigationPropertiesAsync(
            Guid id,
            CancellationToken cancellationToken = default
        );

        Task<List<BankBranchWithNavigationProperties>> GetListWithNavigationPropertiesAsync(
            string? filterText = null,
            string? name = null,
            string? address = null,
            int? orderMin = null,
            int? orderMax = null,
            bool? isActive = null,
            Guid? bankId = null,
            string? sorting = null,
            int maxResultCount = int.MaxValue,
            int skipCount = 0,
            CancellationToken cancellationToken = default
        );

        Task<List<BankBranch>> GetListAsync(
                    string? filterText = null,
                    string? name = null,
                    string? address = null,
                    int? orderMin = null,
                    int? orderMax = null,
                    bool? isActive = null,
                    string? sorting = null,
                    int maxResultCount = int.MaxValue,
                    int skipCount = 0,
                    CancellationToken cancellationToken = default
                );

        Task<long> GetCountAsync(
            string? filterText = null,
            string? name = null,
            string? address = null,
            int? orderMin = null,
            int? orderMax = null,
            bool? isActive = null,
            Guid? bankId = null,
            CancellationToken cancellationToken = default);
    }
}