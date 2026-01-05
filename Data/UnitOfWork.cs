using Core.Abstracts;
using Core.Repositories;
using Data.Contexts;
using Data.Repositories;


namespace Data
{
    public class UnitOfWork: IUnitOfWork
    {
        private readonly ApplicationContext context;

        public UnitOfWork(ApplicationContext context)
        {
            this.context = context;
        }

        private ICustomerRepository? customerRepository;
        public ICustomerRepository CustomerRepository => customerRepository??= new CustomerRepository(context);

        private IActivityRepository? activityRepository;

        public IActivityRepository ActivityRepository => activityRepository??= new ActivityRepository(context);

        private IContactRepository? contactRepository;

        public IContactRepository ContactRepository => contactRepository??= new ContactRepository(context);

        private ILeadRepository? leadRepository;

        public ILeadRepository LeadRepository => leadRepository??= new LeadRepository(context);

        private IOpportunityRepository? opportunityRepository;

        public IOpportunityRepository OpportunityRepository => opportunityRepository??= new OpportunityRepository(context);

        public async Task ComitAsync()
        {
            try
            {
                await context.SaveChangesAsync();
            }
            catch (Exception ex)
            {

                await DisposeAsync();
                throw ex;
            }
            
        }

        public async ValueTask DisposeAsync()
        {
            await context.DisposeAsync();
        }
    }
}
