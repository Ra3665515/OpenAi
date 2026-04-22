using System;
using System.Collections.Generic;
using System.Text;
using static Azure.Core.HttpHeader;

namespace DAL.Entity
{
    public class JobApplicant 
    {
        public int Id { get; set; }

        public int JobId { get; set; }
        public int UserId { get; set; }

        public int Status { get; set; } // Applied / Shortlisted / Rejected

        // 🔥 AI SCORE
        public int Score { get; set; }

        public int SkillsScore { get; set; }
        public int ExperienceScore { get; set; }
        public int TechnicalScore { get; set; }
        public int FitScore { get; set; }

        // 🔥 AI Insights
        public string StrengthsJson { get; set; }
        public string WeaknessesJson { get; set; }
        public string Explanation { get; set; }

        // 🔥 Metadata
        public DateTime AppliedAt { get; set; }
        public DateTime? ScoredAt { get; set; }

        public Job Job { get; set; }
        public User User { get; set; }
    }
}
