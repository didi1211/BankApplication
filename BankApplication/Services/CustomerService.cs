using BankApplication.BankAppData;

namespace BankApplication.Services
{
    public class CustomerService : ICustomerService
    {
        private readonly BankAppDataContext _dbContext;

        public CustomerService(BankAppDataContext dbContext)
        {
            _dbContext = dbContext;
        }

        public List<Customer> GetCustomers(string sortColumn, string sortOrder, int pageNo, string q)
        {
            var query = _dbContext.Customers.AsQueryable();

            if (!string.IsNullOrEmpty(q))
            {
                query = query
                    .Where(c => c.Givenname.Contains(q) ||
                                c.Surname.Contains(q) ||
                                c.Streetaddress.Contains(q) ||
                                c.City.Contains(q) ||
                                c.NationalId.Contains(q));
            }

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

            var pageSize = 50;
            var firstItemIndex = (pageNo - 1) * pageSize;

            query = query.Skip(firstItemIndex).Take(pageSize);

            return query.ToList();
        }
    }
}
