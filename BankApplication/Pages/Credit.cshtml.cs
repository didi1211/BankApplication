using BankApplication.BankAppData;
using BankApplication.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.ComponentModel.DataAnnotations;

namespace BankApplication.Pages
{
    public class CreditModel : PageModel
    {
        private readonly ITransactionService _transactionService;
        private readonly BankAppDataContext _dbContext;

        public CreditModel(ITransactionService transactionService, BankAppDataContext dbContext)
        {
            _transactionService = transactionService;
            _dbContext = dbContext;
        }

        [BindProperty]
        [Required]
        public decimal Amount { get; set; }

        [BindProperty]
        public decimal Balance { get; set; }

        public void OnGet(int accountId)
        {
            var accountDb = _dbContext.Accounts.FirstOrDefault(a => a.AccountId == accountId);
            if (accountDb != null)
            {
                Balance = accountDb.Balance;
            }
        }

        public IActionResult OnPost(int accountId)
        {
            var accountDb = _dbContext.Accounts.FirstOrDefault(a => a.AccountId == accountId);
            if (accountDb == null)
            {
                return NotFound();
            }

            if (accountDb.Balance < Amount)
            {
                ModelState.AddModelError("Amount", "You don't have that much money!");
            }

            if (ModelState.IsValid)
            {
                accountDb.Balance -= Amount;

                var transaction = new Transaction
                {
                    AccountId = accountId,
                    Amount = -Amount, // Negativt belopp för uttag
                    Date = DateOnly.FromDateTime(DateTime.Now),
                    Operation = "Credit",
                    Type = "Debit",
                    Balance = accountDb.Balance,
                    Symbol = "",
                    Bank = "",
                    Account = accountId.ToString()
                };

                _dbContext.Transactions.Add(transaction);
                _dbContext.SaveChanges();

                return RedirectToPage("CustomerAccount", new { id = accountId });
            }

            return Page();
        }
    }
}
