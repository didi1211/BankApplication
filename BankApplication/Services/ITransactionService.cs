using BankApplication.BankAppData;


namespace BankApplication.Services
{

    public interface ITransactionService
    {
        List<Transaction> GetTransactions();
        Transaction GetTransaction(int transactionId);
        void Update(Transaction transaction);
    }




}

