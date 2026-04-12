using System;
using System.Collections.Generic;
using System.Text;

namespace DAL.Entity
{
    public class UserEntity
    {
        public int Id { get; set; }
        public string Email { get; set; }

        public ICollection<JobEntity> Jobs { get; set; }
    }
}
