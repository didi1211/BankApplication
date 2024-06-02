using BankApplication.BankAppData;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Collections.Generic;
using System.Linq;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;

namespace BankApplication.Pages
{
    public class CustomersModel : PageModel
    {
        private readonly BankAppDataContext _dbContext;

        public CustomersModel(BankAppDataContext dbContext)
        {
            _dbContext = dbContext;
        }

        // CustomerViewModel.cs
        public class CustomersViewModel
        {
            public int CustomerId { get; set; }
            public string Givenname { get; set; } = null!;
            public string Surname { get; set; } = null!;
            public string Streetaddress { get; set; } = null!;
            public string City { get; set; } = null!;
            public string? NationalId { get; set; }
        }

        public List<CustomersViewModel> Customers { get; set; } = new List<CustomersViewModel>();

        public void OnGet(string sortColumn, string sortOrder)
        {
            var query = _dbContext.Customers.Select(c => new CustomersViewModel
            {
                CustomerId = c.CustomerId,
                Givenname = c.Givenname,
                Surname = c.Surname,
                Streetaddress = c.Streetaddress,
                City = c.City,
                NationalId = c.NationalId
            });

            if (sortColumn == "Givenname")
            {
                if (sortOrder == "asc")
                    query = query.OrderBy(c => c.Givenname);
                else if (sortOrder == "desc")
                    query = query.OrderByDescending(c => c.Givenname);
            }
            else if (sortColumn == "Surname")
            {
                if (sortOrder == "asc")
                    query = query.OrderBy(c => c.Surname);
                else if (sortOrder == "desc")
                    query = query.OrderByDescending(c => c.Surname);
            }
            else if (sortColumn == "Streetaddress")
            {
                if (sortOrder == "asc")
                    query = query.OrderBy(c => c.Streetaddress);
                else if (sortOrder == "desc")
                    query = query.OrderByDescending(c => c.Streetaddress);
            }
            else if (sortColumn == "City")
            {
                if (sortOrder == "asc")
                    query = query.OrderBy(c => c.City);
                else if (sortOrder == "desc")
                    query = query.OrderByDescending(c => c.City);
            }
           
            else if (sortColumn == "NationalId")
            {
                if (sortOrder == "asc")
                    query = query.OrderBy(c => c.NationalId);
                else if (sortOrder == "desc")
                    query = query.OrderByDescending(c => c.NationalId);
            }

            Customers = query.ToList();

        }


    }

    
}
