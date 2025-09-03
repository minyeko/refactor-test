using System;
using System.Collections.Generic;

namespace RefactorThis.Persistence
{
    public class InvoiceRepository
    {
        private Invoice _invoice;

        public Invoice GetInvoice(string reference)
        {
            return _invoice;
        }

        public void Add(Invoice invoice)
        {
            _invoice = invoice;
        }

        public void SaveInvoice(Invoice invoice)
        {
            // In a real DB, update or insert logic would go here
            // Currently, nothing needed for in-memory storage
        }
    }
}
