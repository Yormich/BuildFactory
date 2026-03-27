using BuildFactory.Models.DatabaseModels;

namespace BuildFactory.Services
{
    public interface IPaymentTransactionService
    {
        public Task<IQueryable<PaymentTransaction>> GetCustomerPaymentTransactions(long customerId);

        public Task<IQueryable<PaymentTransaction>> GetPaymentTransactions();

        public Task<bool> AddPaymentTransaction(PaymentTransaction transaction);
    }
}
