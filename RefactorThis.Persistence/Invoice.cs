using System.Collections.Generic;

namespace RefactorThis.Persistence
{
    public class Invoice
    {
        private readonly InvoiceRepository _repository;

        public Invoice(InvoiceRepository repository)
        {
            _repository = repository;
            Payments = new List<Payment>(); // avoid null references
            Type = InvoiceType.Standard;    // default invoice type
        }

        public Invoice Save()
        {
            _repository.SaveInvoice(this);
            return this; // optional chaining
        }

        public decimal Amount { get; set; }
        public decimal AmountPaid { get; set; }
        public decimal TaxAmount { get; set; }
        public List<Payment> Payments { get; set; }
        public InvoiceType Type { get; set; }
    }

    public enum InvoiceType
    {
        Standard,
        Commercial
    }
}
