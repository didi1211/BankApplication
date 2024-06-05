using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using BankApplication.BankAppData;


namespace BankApplication.Pages
{
    public class CustomerPageModel : PageModel
    {
        private readonly BankAppDataContext _context;

        public CustomerPageModel(BankAppDataContext context)
        {
            _context = context;
        }

        public Customer Customer { get; set; }
        public IList<Account> Accounts { get; set; }

        public async Task<IActionResult> OnGetAsync(int id)
        {
            Customer = await _context.Customers.FindAsync(id);

            if (Customer == null)
            {
                return NotFound();
            }

            Accounts = await _context.Accounts
                .Where(a => a.Dispositions.Any(d => d.CustomerId == id))
                .ToListAsync();

            return Page();
        }
    }
}
