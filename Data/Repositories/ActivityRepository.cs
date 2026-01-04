using Core.Concretes.Entities;
using Core.Repositories;
using Data.Contexts;
using Utilities.Generics;

namespace Data.Repositories
{
        public class ActivityRepository: Repository<Activity>, IActivityRepository
        {
            public ActivityRepository(ApplicationContext context) : base(context)
            {
            }
        }
}
