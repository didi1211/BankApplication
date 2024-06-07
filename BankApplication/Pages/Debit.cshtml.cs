using BankApplication.BankAppData;
using BankApplication.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.ComponentModel.DataAnnotations;

namespace BankApplication.Pages
{
    public class DebitModel : PageModel
    {
        private readonly ITransactionService _transactionService;
        private readonly BankAppDataContext _dbContext;

        public DebitModel(ITransactionService transactionService, BankAppDataContext dbContext)
        {
            _transactionService = transactionService;
            _dbContext = dbContext;
        }

        [BindProperty]
        public int AccountId { get; set; }

        [BindProperty]
        [Required]
        public decimal Amount { get; set; }

        [BindProperty]
        [Required]
        public DateOnly Date { get; set; } = DateOnly.FromDateTime(DateTime.Now);

        [BindProperty]
        [Required(ErrorMessage = "You forgot to write a comment!")]
        [MinLength(5, ErrorMessage = "Comments must be at least 5 characters long")]
        [MaxLength(250, ErrorMessage = "OK, that's just too many words")]
        public string Comment { get; set; } = string.Empty;

        public void OnGet(int accountId)
        {
            AccountId = accountId;
        }

        public IActionResult OnPost()
        {
            if (Date < DateOnly.FromDateTime(DateTime.Now))
            {
                ModelState.AddModelError("Date", "Cannot deposit money in the past!");
            }

            if (ModelState.IsValid)
            {
                var accountDb = _dbContext.Accounts.FirstOrDefault(a => a.AccountId == AccountId);
                if (accountDb == null)
                {
                    return NotFound();
                }

                accountDb.Balance += Amount;

                var transaction = new Transaction
                {
                    AccountId = AccountId,
                    Amount = Amount,
                    Date = Date,
                    Operation = "Debit",
                    Type = "Credit", // or "Debit" depending on your logic
                    Balance = accountDb.Balance,
                    Symbol = "",
                    Bank = "",
                    Account = AccountId.ToString()
                };

                _dbContext.Transactions.Add(transaction);
                _dbContext.SaveChanges();

                return RedirectToPage("CustomerAccount", new { id = AccountId });
            }

            return Page();
        }
    }
}
