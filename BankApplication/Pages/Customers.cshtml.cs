using BankApplication.Services;
using Microsoft.AspNetCore.Mvc.RazorPages;


namespace BankApplication.Pages
{
    public class CustomersModel : PageModel
    {
        private readonly ICustomerService _customerService;

        public CustomersModel(ICustomerService customerService)
        {
            _customerService = customerService;
        }

        public class CustomersViewModel
        {
            public int CustomerId { get; set; }
            public string Givenname { get; set; } = null!;
            public string Surname { get; set; } = null!;
            public string Streetaddress { get; set; } = null!;
            public string City { get; set; } = null!;
            public string? NationalId { get; set; }
        }

        public string Q { get; set; }


        public List<CustomersViewModel> Customers { get; set; } = new List<CustomersViewModel>();
        public string SortColumn { get; set; } = string.Empty;
        public string SortOrder { get; set; } = string.Empty;
        public int CurrentPage { get; set; }

        public void OnGet(int categoryId, string sortColumn,
            string sortOrder, int pageNo, string q)
        {
            Q = q;

            if (pageNo <= 0)
                pageNo = 1;

            CurrentPage = pageNo;
            SortColumn = sortColumn ?? "Givenname";
            SortOrder = sortOrder ?? "asc";

            var customers = _customerService.GetCustomers(SortColumn, SortOrder, pageNo, q);

            Customers = customers.Select(c => new CustomersViewModel
            {
                CustomerId = c.CustomerId,
                Givenname = c.Givenname,
                Surname = c.Surname,
                Streetaddress = c.Streetaddress,
                City = c.City,
                NationalId = c.NationalId
            }).ToList();
        }
    }
}
