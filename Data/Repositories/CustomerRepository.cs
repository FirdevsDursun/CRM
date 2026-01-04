using Core.Concretes.Entities;
using Core.Repositories;
using Data.Contexts;
using Utilities.Generics;

namespace Data.Repositories
{
    public partial class CustomerRepository: Repository<Customer>, ICustomerRepository
    {
        public CustomerRepository(ApplicationContext context) : base(context)
        {
        }
       
        

    }
}
