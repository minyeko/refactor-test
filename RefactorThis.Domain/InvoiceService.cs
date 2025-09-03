using System;
using System.Linq;
using RefactorThis.Persistence;

namespace RefactorThis.Domain
{
    public static class InvoiceMessages
    {
        /// Centralized collection of all invoice-related messages to avoid duplication and ensure consistency.
        public const string NoInvoiceFound = "There is no invoice matching this payment";
        public const string NoPaymentNeeded = "no payment needed";
        public const string InvalidInvoiceState = "The invoice is in an invalid state, it has an amount of 0 and it has payments.";
        public const string AlreadyFullyPaid = "invoice was already fully paid";
        public const string GreaterThanPartialRemaining = "the payment is greater than the partial amount remaining";
        public const string FinalPartialPayment = "final partial payment received, invoice is now fully paid";
        public const string AnotherPartialPayment = "another partial payment received, still not fully paid";
        public const string GreaterThanInvoiceAmount = "the payment is greater than the invoice amount";
        public const string FullyPaid = "invoice is now fully paid";
        public const string PartiallyPaid = "invoice is now partially paid";
    }

    public class InvoiceService
    {
        private readonly InvoiceRepository _invoiceRepository;
        private const decimal TaxRate = 0.14m; // Single source of truth for tax rate

        public InvoiceService(InvoiceRepository invoiceRepository)
        {
            _invoiceRepository = invoiceRepository;
        }

        /// Refactor: reduced deeply nested if/else blocks and removed duplicate code
        public string ProcessPayment(Payment payment)
        {
            var inv = _invoiceRepository.GetInvoice(payment.Reference);

            if (inv == null)
                throw new InvalidOperationException(InvoiceMessages.NoInvoiceFound);

            // Case 1: Invoice has zero amount
            if (inv.Amount == 0)
            {
                if (inv.Payments == null || !inv.Payments.Any())
                    return InvoiceMessages.NoPaymentNeeded;

                throw new InvalidOperationException(InvoiceMessages.InvalidInvoiceState);
            }

            // Case 2: Invoice already has payments
            if (inv.Payments != null && inv.Payments.Any())
            {
                var totalPaid = inv.Payments.Sum(x => x.Amount);
                var remaining = inv.Amount - inv.AmountPaid;

                if (totalPaid != 0 && inv.Amount == totalPaid)
                    return InvoiceMessages.AlreadyFullyPaid;

                if (totalPaid != 0 && payment.Amount > remaining)
                    return InvoiceMessages.GreaterThanPartialRemaining;

                ApplyPayment(inv, payment, includeTax: inv.Type == InvoiceType.Commercial);
                return payment.Amount == remaining
                    ? InvoiceMessages.FinalPartialPayment
                    : InvoiceMessages.AnotherPartialPayment;
            }

            // Case 3: First payment
            if (payment.Amount > inv.Amount)
                return InvoiceMessages.GreaterThanInvoiceAmount;

            ApplyPayment(inv, payment, includeTax: true, overwrite: true);
            return payment.Amount == inv.Amount
                ? InvoiceMessages.FullyPaid
                : InvoiceMessages.PartiallyPaid;
        }

        /// Applies a payment to the invoice, with optional tax calculation and overwrite support.
        private void ApplyPayment(Invoice inv, Payment payment, bool includeTax, bool overwrite = false)
        {
            if (overwrite)
            {
                inv.AmountPaid = payment.Amount;
                inv.TaxAmount = includeTax ? payment.Amount * TaxRate : inv.TaxAmount;
            }
            else
            {
                inv.AmountPaid += payment.Amount;
                if (includeTax)
                {
                    inv.TaxAmount += payment.Amount * TaxRate;
                }
            }

            inv.Payments.Add(payment);
        }
    }
}
