using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;
using BankApplication.BankAppData;
using BankApplication.Data;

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
        public Account Account { get; set; }

       


        public async Task<IActionResult> OnGetAsync(int id)
        {
            Customer = await _context.Customers.FindAsync(id);

            if (Customer == null)
            {
                return NotFound();
            }

            Account = await _context.Accounts.FindAsync(id);

            if (Account == null)
            {
                return NotFound();
            }





            return Page();
        }
    }
}
