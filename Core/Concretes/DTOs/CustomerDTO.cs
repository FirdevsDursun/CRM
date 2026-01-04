using Core.Concretes.Entities;
using Core.Concretes.Enums;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.Concretes.DTOs
{
    public class CustomerListItemDTO
    {
        public int Id { get; set; }
        public string Name { get; set; } = null!;
        public bool IsPerson { get; set; }
        public CustomerStatus Status { get; set; }
        public string? AssignedUserId { get; set; }
        public string? AssignedUserName { get; set; }
        public int ActivitiesCount { get; set; }
        public int OpportunitiesCount { get; set; }

    }

}
