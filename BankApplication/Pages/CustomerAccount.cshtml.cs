using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using BankApplication.BankAppData;

namespace BankApplication.Pages
{
    public class CustomerAccountModel : PageModel
    {
        private readonly BankAppDataContext _dbContext;

        public CustomerAccountModel(BankAppDataContext dbContext)
        {
            _dbContext = dbContext;
        }

        public class TransactionModel
        {
            public int TransactionId { get; set; }
            public DateOnly Date { get; set; }
            public string Type { get; set; }
            public string Operation { get; set; }
            public decimal Amount { get; set; }
            public decimal Balance { get; set; }
            public string? Symbol { get; set; }
            public string? Bank { get; set; }
            public string? Account { get; set; }
        }

        public int AccountId { get; set; }
        public decimal AccountBalance { get; set; }
        public List<TransactionModel> Transactions { get; set; } = new List<TransactionModel>();

        public IActionResult OnGet(int id)
        {
            var account = _dbContext.Accounts
                .Include(a => a.Transactions)
                .FirstOrDefault(a => a.AccountId == id);

            if (account == null)
            {
                return NotFound();
            }

            AccountId = account.AccountId;
            AccountBalance = account.Balance;

            
            Transactions = account.Transactions
                .OrderByDescending(t => t.Date)
                .Select(t => new TransactionModel
                {
                    TransactionId = t.TransactionId,
                    Date = t.Date,
                    Type = t.Type,
                    Operation = t.Operation,
                    Amount = t.Amount,
                    Balance = t.Balance,
                    Symbol = t.Symbol,
                    Bank = t.Bank,
                    Account = t.Account
                }).ToList();

            return Page();
        }

    }
}
