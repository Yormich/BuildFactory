using BuildFactory.Models.DatabaseModels;
using Microsoft.EntityFrameworkCore;

namespace BuildFactory.Services
{
    public class PaymentTransactionService : IPaymentTransactionService
    {
        private readonly BuildFactoryDbContext _db;

        public PaymentTransactionService(BuildFactoryDbContext db)
        {
            _db = db;
        }

        public async Task<bool> AddPaymentTransaction(PaymentTransaction transaction)
        {
            try
            {
                var utcPaymentDate = transaction.PaymentDate.Kind == DateTimeKind.Utc
                    ? transaction.PaymentDate
                    : DateTime.SpecifyKind(transaction.PaymentDate, DateTimeKind.Utc);
                await _db.Database.ExecuteSqlInterpolatedAsync
                    (
                    $@"INSERT INTO payment_transaction (construction_application_id, sum, payment_date) VALUES 
                        ({transaction.ConstructionApplicationId}, {transaction.PaymentSum}, {utcPaymentDate})"
                    );
                return true;
            }
            catch(Exception e)
            {
                return false;
            }
        }

        public Task<IQueryable<PaymentTransaction>> GetCustomerPaymentTransactions(long customerId)
        {
            return Task.FromResult(
                _db.PaymentTransactions.FromSqlInterpolated
                (
                    $@"SELECT pt.* FROM payment_transaction pt
                        INNER JOIN construction_application ca ON ca.application_id = pt.construction_application_id
                        WHERE ca.customer_id = {customerId}
                        ORDER BY pt.payment_date"
                )
                );
        }

        public Task<IQueryable<PaymentTransaction>> GetPaymentTransactions()
        {
            return Task.FromResult(_db.PaymentTransactions
                .Include(pt => pt.ConstructionApplication)
                    .ThenInclude(ca => ca!.Customer)
                .OrderBy(pt => pt.PaymentDate)
                .AsQueryable());
        }
    }
}
