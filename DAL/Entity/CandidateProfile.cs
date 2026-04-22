using System;
using System.Collections.Generic;
using System.Text;

namespace DAL.Entity
{
    public class CandidateProfile
    {
        public int Id { get; set; }

        public int UserId { get; set; }

        public string SkillsJson { get; set; }   // [".NET","SQL","Docker"]
        public string JobTitlesJson { get; set; } // ["Backend Developer"]
        public int ExperienceYears { get; set; }

        public string? Summary { get; set; }
        public string? Education { get; set; }

        // 🔥 Metadata
        public DateTime LastUpdated { get; set; }

        public User User { get; set; }
    }
}