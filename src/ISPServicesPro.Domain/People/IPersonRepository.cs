using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Volo.Abp.Domain.Repositories;

namespace ISPServicesPro.People
{
    public partial interface IPersonRepository : IRepository<Person, Guid>
    {

        Task DeleteAllAsync(
            string? filterText = null,
            string? userName = null,
            string? firstName = null,
            string? lastName = null,
            string? fullNameArabic = null,
            string? mobile = null,
            string? phone = null,
            DateOnly? birthDateMin = null,
            DateOnly? birthDateMax = null,
            int? minBalanceMin = null,
            int? minBalanceMax = null,
            int? balanceMin = null,
            int? balanceMax = null,
            string? address = null,
            string? posName = null,
            bool? isClosed = null,
            DateOnly? closedDateMin = null,
            DateOnly? closedDateMax = null,
            int? orderMin = null,
            int? orderMax = null,
            bool? isActive = null,
            Guid? regionId = null,
            Guid? identityUserId = null,
            Guid? identityRoleId = null,
            CancellationToken cancellationToken = default);
        Task<PersonWithNavigationProperties> GetWithNavigationPropertiesAsync(
            Guid id,
            CancellationToken cancellationToken = default
        );

        Task<List<PersonWithNavigationProperties>> GetListWithNavigationPropertiesAsync(
            string? filterText = null,
            string? userName = null,
            string? firstName = null,
            string? lastName = null,
            string? fullNameArabic = null,
            string? mobile = null,
            string? phone = null,
            DateOnly? birthDateMin = null,
            DateOnly? birthDateMax = null,
            int? minBalanceMin = null,
            int? minBalanceMax = null,
            int? balanceMin = null,
            int? balanceMax = null,
            string? address = null,
            string? posName = null,
            bool? isClosed = null,
            DateOnly? closedDateMin = null,
            DateOnly? closedDateMax = null,
            int? orderMin = null,
            int? orderMax = null,
            bool? isActive = null,
            Guid? regionId = null,
            Guid? identityUserId = null,
            Guid? identityRoleId = null,
            string? sorting = null,
            int maxResultCount = int.MaxValue,
            int skipCount = 0,
            CancellationToken cancellationToken = default
        );

        Task<List<Person>> GetListAsync(
                    string? filterText = null,
                    string? userName = null,
                    string? firstName = null,
                    string? lastName = null,
                    string? fullNameArabic = null,
                    string? mobile = null,
                    string? phone = null,
                    DateOnly? birthDateMin = null,
                    DateOnly? birthDateMax = null,
                    int? minBalanceMin = null,
                    int? minBalanceMax = null,
                    int? balanceMin = null,
                    int? balanceMax = null,
                    string? address = null,
                    string? posName = null,
                    bool? isClosed = null,
                    DateOnly? closedDateMin = null,
                    DateOnly? closedDateMax = null,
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
            string? userName = null,
            string? firstName = null,
            string? lastName = null,
            string? fullNameArabic = null,
            string? mobile = null,
            string? phone = null,
            DateOnly? birthDateMin = null,
            DateOnly? birthDateMax = null,
            int? minBalanceMin = null,
            int? minBalanceMax = null,
            int? balanceMin = null,
            int? balanceMax = null,
            string? address = null,
            string? posName = null,
            bool? isClosed = null,
            DateOnly? closedDateMin = null,
            DateOnly? closedDateMax = null,
            int? orderMin = null,
            int? orderMax = null,
            bool? isActive = null,
            Guid? regionId = null,
            Guid? identityUserId = null,
            Guid? identityRoleId = null,
            CancellationToken cancellationToken = default);
    }
}