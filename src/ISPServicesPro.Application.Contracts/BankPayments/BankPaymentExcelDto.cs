using System;

namespace ISPServicesPro.BankPayments
{
    public abstract class BankPaymentExcelDtoBase
    {
        public string? SubscriberMobile { get; set; }
        public double PaymentValue { get; set; }
        public DateTime PaymentDate { get; set; }
        public string? Notes { get; set; }
        public string? Address { get; set; }
        public string? NotificationNumber { get; set; }
    }
}