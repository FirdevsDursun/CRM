using Core.Concretes.Entities;
using Core.Repositories;
using Data.Contexts;
using Utilities.Generics;

namespace Data.Repositories
{
    
        public class OpportunityRepository: Repository<Opportunity>, IOpportunityRepository
        {
            public OpportunityRepository(ApplicationContext context) : base(context) { }
            
        }


    
}
