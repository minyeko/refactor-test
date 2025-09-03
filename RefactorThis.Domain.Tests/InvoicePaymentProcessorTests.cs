using NUnit.Framework;
using RefactorThis.Persistence;
using System.Collections.Generic;
using System;

namespace RefactorThis.Domain.Tests
{
    [TestFixture]
    public class InvoicePaymentProcessorTests
    {
        private InvoiceRepository _repo;
        private InvoiceService _paymentProcessor;

        // added constants to avoid magic numbers and improve readability
        private const decimal PartialPaymentAmount = 5;
        private const decimal FullPaymentAmount = 10;
        private const decimal SmallPaymentAmount = 1;

        [SetUp]
        public void Setup()
        {
            _repo = new InvoiceRepository();
            _paymentProcessor = new InvoiceService(_repo);
        }

        //helper method to create payment objects, reduces repetition
        private Payment CreatePayment(string reference, decimal amount) => new Payment
        {
            Reference = reference,
            Amount = amount
        };

        //helper method to add invoice objects with optional payments
        private Invoice AddInvoice(decimal amount, decimal amountPaid = 0, List<Payment> payments = null)
        {
            var invoice = new Invoice(_repo)
            {
                Amount = amount,
                AmountPaid = amountPaid,
                Payments = payments ?? new List<Payment>() // ensure payments list is always initialized
            };
            _repo.Add(invoice);
            return invoice;
        }

        [Test]
        public void ProcessPayment_Should_ThrowException_When_NoInvoiceFoundForPaymentReference()
        {
            //uses helper method CreatePayment with random GUID for non-existing invoice
            var payment = CreatePayment(Guid.NewGuid().ToString(), PartialPaymentAmount);
            var failureMessage = "";

            try
            {
                _paymentProcessor.ProcessPayment(payment);
            }
            catch (InvalidOperationException e)
            {
                failureMessage = e.Message;
            }

            Assert.AreEqual(InvoiceMessages.NoInvoiceFound, failureMessage);
        }

        [Test]
        public void ProcessPayment_Should_ReturnFailureMessage_When_NoPaymentNeeded()
        {
            //uses helper AddInvoice and CreatePayment, sets amount to 0
            var invoice = AddInvoice(0, 0, null);
            var payment = CreatePayment("valid reference id", 0);

            var result = _paymentProcessor.ProcessPayment(payment);

            Assert.AreEqual(InvoiceMessages.NoPaymentNeeded, result);
        }

        [Test]
        public void ProcessPayment_Should_ReturnFailureMessage_When_InvoiceAlreadyFullyPaid()
        {
            //reused helper methods and constants for clarity
            var invoice = AddInvoice(FullPaymentAmount, FullPaymentAmount, new List<Payment> { CreatePayment("any", FullPaymentAmount) });
            var payment = CreatePayment("valid reference id", PartialPaymentAmount);

            var result = _paymentProcessor.ProcessPayment(payment);

            Assert.AreEqual(InvoiceMessages.AlreadyFullyPaid, result);
        }

        [Test]
        public void ProcessPayment_Should_ReturnFailureMessage_When_PartialPaymentExistsAndAmountPaidExceedsAmountDue()
        {
            var invoice = AddInvoice(FullPaymentAmount, PartialPaymentAmount, new List<Payment> { CreatePayment("any", PartialPaymentAmount) });
            var payment = CreatePayment("valid reference id", 6); // Refactor: constant could be used if desired

            var result = _paymentProcessor.ProcessPayment(payment);

            Assert.AreEqual(InvoiceMessages.GreaterThanPartialRemaining, result);
        }

        [Test]
        public void ProcessPayment_Should_ReturnFailureMessage_When_NoPartialPaymentExistsAndAmountPaidExceedsInvoiceAmount()
        {
            var invoice = AddInvoice(FullPaymentAmount);
            var payment = CreatePayment("valid reference id", 6);

            var result = _paymentProcessor.ProcessPayment(payment);

            Assert.AreEqual(InvoiceMessages.GreaterThanInvoiceAmount, result);
        }

        [Test]
        public void ProcessPayment_Should_ReturnFullyPaidMessage_When_PartialPaymentExistsAndAmountPaidEqualsAmountDue()
        {
            var invoice = AddInvoice(FullPaymentAmount, PartialPaymentAmount, new List<Payment> { CreatePayment("any", PartialPaymentAmount) });
            var payment = CreatePayment("valid reference id", PartialPaymentAmount);

            var result = _paymentProcessor.ProcessPayment(payment);

            Assert.AreEqual(InvoiceMessages.FinalPartialPayment, result);
        }

        [Test]
        public void ProcessPayment_Should_ReturnFullyPaidMessage_When_NoPartialPaymentExistsAndAmountPaidEqualsInvoiceAmount()
        {
            var invoice = AddInvoice(FullPaymentAmount);
            var payment = CreatePayment("valid reference id", FullPaymentAmount);

            var result = _paymentProcessor.ProcessPayment(payment);

            Assert.AreEqual(InvoiceMessages.FullyPaid, result);
        }

        [Test]
        public void ProcessPayment_Should_ReturnPartiallyPaidMessage_When_PartialPaymentExistsAndAmountPaidIsLessThanAmountDue()
        {
            var invoice = AddInvoice(FullPaymentAmount, PartialPaymentAmount, new List<Payment> { CreatePayment("any", PartialPaymentAmount) });
            var payment = CreatePayment("valid reference id", SmallPaymentAmount);

            var result = _paymentProcessor.ProcessPayment(payment);

            Assert.AreEqual(InvoiceMessages.AnotherPartialPayment, result);
        }

        [Test]
        public void ProcessPayment_Should_ReturnPartiallyPaidMessage_When_NoPartialPaymentExistsAndAmountPaidIsLessThanInvoiceAmount()
        {
            var invoice = AddInvoice(FullPaymentAmount);
            var payment = CreatePayment("valid reference id", SmallPaymentAmount);

            var result = _paymentProcessor.ProcessPayment(payment);

            Assert.AreEqual(InvoiceMessages.PartiallyPaid, result);
        }
    }
}
