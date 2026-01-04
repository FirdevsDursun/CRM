using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.Concretes.Entities
{
    public class ApplicationUser : IdentityUser
    {
        public string FirstName { get; set; } = null!;
        public string LastName { get; set; } = null!;
        public DateTime CreatedDate { get; set; } = DateTime.Now;
        public DateTime? LastLoginDate { get; set; }
        public bool IsDelete { get; set; } = false;
        public virtual ICollection<Customer> Customers { get; set; } = [];
        public virtual ICollection<Activity> Activities { get; set; } = [];
        public virtual ICollection<Opportunity> Opportunities { get; set; } = [];
        public virtual ICollection<Lead> Leads { get; set; } = [];

    }
}
