using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Dynamic.Core;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Volo.Abp.Domain.Repositories.EntityFrameworkCore;
using Volo.Abp.EntityFrameworkCore;
using ISPServicesPro.EntityFrameworkCore;

namespace ISPServicesPro.MoneyTransactions
{
    public class EfCoreMoneyTransactionRepository : EfCoreMoneyTransactionRepositoryBase, IMoneyTransactionRepository
    {
        public EfCoreMoneyTransactionRepository(IDbContextProvider<ISPServicesProDbContext> dbContextProvider)
            : base(dbContextProvider)
        {
        }
    }
}