using Core.Concretes.Entities;
using Core.Repositories;
using Data.Contexts;
using Utilities.Generics;

namespace Data.Repositories
{
        public class ContactRepository: Repository<Contact>, IContactRepository
        {
            public ContactRepository(ApplicationContext context) : base(context)
            { }
        }

}
