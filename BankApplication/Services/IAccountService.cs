using BankApplication.BankAppData;

namespace BankApplication.Services
{
    public interface IAccountService
    {
        List<Account> GetAccounts();
        Account GetAccount(int accountId);
        void Update(Account account);
    }


}
