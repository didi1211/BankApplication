using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace BankApplication.Pages
{
    public class TransactionModel : PageModel
    {
        public decimal Amount { get; set; }
        public DateOnly Date { get; set; }
        public string Type { get; set; } = null!;

        public void OnGet(int accountId)
        {
           
        }

    }
}
