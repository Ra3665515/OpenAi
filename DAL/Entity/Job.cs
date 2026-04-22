using System;
using System.Collections.Generic;
using System.Text;
using static Azure.Core.HttpHeader;

namespace DAL.Entity
{
    public class Job 
    {
        public int Id { get; set; }

        public int OwnerId { get; set; }
        public User Owner { get; set; }

        public string Title { get; set; }
        public string Description { get; set; }

        // 🔥 AI Matching
        public string RequiredSkillsJson { get; set; } // [".NET","API","SQL"]

        public int MinExperience { get; set; }
        public int MaxExperience { get; set; }

        public double? SalaryFrom { get; set; }
        public double? SalaryTo { get; set; }

        public int Status { get; set; }

        public DateTime CreatedAt { get; set; }

        public ICollection<JobApplicant> Applicants { get; set; }
    }
}
