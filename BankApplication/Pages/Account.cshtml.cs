using BankApplication.BankAppData;
using BankApplication.Services;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Collections.Generic;
using System.Linq;

namespace BankApplication.Pages
{
    public class AccountModel : PageModel
    {
        private readonly IAccountService _accountService;

        public AccountModel(IAccountService accountService)
        {
            _accountService = accountService;
        }

        public List<AccountViewModel> Accounts { get; set; } = new List<AccountViewModel>();

        public class AccountViewModel
        {
            public int AccountId { get; set; }
            public decimal Balance { get; set; }
           

        }

        public void OnGet()
        {
            Accounts = _accountService.GetAccounts()
                .Select(a => new AccountViewModel
                {
                    AccountId = a.AccountId,
                    Balance = a.Balance
                }).ToList();
        }
    }
}
