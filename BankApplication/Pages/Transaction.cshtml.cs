using BankApplication.BankAppData;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System;
using System.Linq;

namespace BankApplication.Pages
{
    public class TransactionModel : PageModel
    {
        private readonly BankAppDataContext _dbContext;

        public TransactionModel(BankAppDataContext dbContext)
        {
            _dbContext = dbContext;
        }

        [BindProperty]
        public int AccountId { get; set; }

        [BindProperty]
        public string? DestinationAccount { get; set; }

        [BindProperty]
        public decimal Amount { get; set; }

        public IActionResult OnGet(int accountId)
        {
            AccountId = accountId;
            var account = _dbContext.Accounts.FirstOrDefault(a => a.AccountId == accountId);
            if (account == null)
            {
                return NotFound();
            }

            return Page();
        }

        public IActionResult OnPost()
        {
            var sourceAccount = _dbContext.Accounts.FirstOrDefault(a => a.AccountId == AccountId);
            var destinationAccount = _dbContext.Accounts.FirstOrDefault(a => a.AccountId.ToString() == DestinationAccount);

            if (sourceAccount == null || destinationAccount == null)
            {
                ModelState.AddModelError(string.Empty, "One or both accounts do not exist.");
                return Page();
            }

            if (sourceAccount.Balance < Amount)
            {
                ModelState.AddModelError("Amount", "Insufficient funds in the source account.");
                return Page();
            }

           
            sourceAccount.Balance -= Amount;
            destinationAccount.Balance += Amount;

            
            var debitTransaction = new Transaction
            {
                AccountId = AccountId,
                Date = DateOnly.FromDateTime(DateTime.Now),
                Type = "Debit",
                Operation = "Transfer",
                Amount = -Amount,
                Balance = sourceAccount.Balance,
                AccountNavigation = sourceAccount
            };

            var creditTransaction = new Transaction
            {
                AccountId = destinationAccount.AccountId,
                Date = DateOnly.FromDateTime(DateTime.Now),
                Type = "Credit",
                Operation = "Transfer",
                Amount = Amount,
                Balance = destinationAccount.Balance,
                AccountNavigation = destinationAccount 
            };

            
            _dbContext.Transactions.Add(debitTransaction);
            _dbContext.Transactions.Add(creditTransaction);

            
            _dbContext.SaveChanges();

            return RedirectToPage("CustomerAccount", new { id = AccountId });
        }
    }
}
