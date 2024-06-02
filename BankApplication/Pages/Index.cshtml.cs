
using BankApplication.BankAppData;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;


namespace BankApplication.Pages
{
    public class IndexModel : PageModel
    {
        private readonly BankAppDataContext _dbContext;
        public IndexModel(BankAppDataContext dbContext)
        {
            _dbContext = dbContext;
        }

         
            public int CustomerCount { get; set; }
            public int AccountCount { get; set; }
            public decimal TotalBalance { get; set; }

        public async Task OnGetAsync()
        {
            CustomerCount = await _dbContext.Customers.CountAsync();
            AccountCount = await _dbContext.Accounts.CountAsync();
            TotalBalance = await _dbContext.Accounts.SumAsync(a => a.Balance);



        }




    }
}
