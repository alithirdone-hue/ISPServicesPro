using System;
using System.ComponentModel.DataAnnotations;
using System.Collections.Generic;

namespace ISPServicesPro.BankPayments
{
    public abstract class BankPaymentCreateDtoBase
    {
        public string? SubscriberMobile { get; set; }
        public double PaymentValue { get; set; }
        public DateTime PaymentDate { get; set; }
        public string? Notes { get; set; }
        public string? Address { get; set; }
        public string? NotificationNumber { get; set; }
        public Guid BankBranchId { get; set; }
        public Guid PersonId { get; set; }
    }
}