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

namespace ISPServicesPro.InvoicePayments
{
    public class EfCoreInvoicePaymentRepository : EfCoreInvoicePaymentRepositoryBase, IInvoicePaymentRepository
    {
        public EfCoreInvoicePaymentRepository(IDbContextProvider<ISPServicesProDbContext> dbContextProvider)
            : base(dbContextProvider)
        {
        }
    }
}