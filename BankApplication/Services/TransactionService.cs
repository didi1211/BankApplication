using BankApplication.BankAppData;


namespace BankApplication.Services
{
    public class TransactionService : ITransactionService
    {
        private readonly BankAppDataContext _dbContext;

        public TransactionService(BankAppDataContext dbContext)
        {
            _dbContext = dbContext;
        }

        public List<Transaction> GetTransactions()
        {
            return _dbContext.Transactions.ToList();
        }

        public Transaction GetTransaction(int transactionId)
        {
            return _dbContext.Transactions.First(t => t.TransactionId == transactionId);
        }

        public void Update(Transaction transaction)
        {
            _dbContext.Transactions.Update(transaction);
            _dbContext.SaveChanges();
        }
    }
}
