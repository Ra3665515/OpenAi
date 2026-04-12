using System;
using System.Collections.Generic;
using System.Text;

namespace DAL.Entity
{
    public class JobEntity
    {
        public int Id { get; set; }
        public int OwnerId { get; set; }
        public string Description { get; set; }
        public int Status { get; set; }
        public bool IsDeleted { get; set; }
        public int? MinOverAllExperience { get; set; }

        public UserEntity Owner { get; set; }
    }
}
