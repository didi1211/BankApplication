using BankApplication.BankAppData;

namespace BankApplication.Services
{
    
        public interface ICustomerService
        {
            List<Customer> GetCustomers(string sortColumn, string sortOrder, int pageNo, string q);
        }
    

}
