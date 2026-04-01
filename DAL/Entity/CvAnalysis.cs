using System;
using System.Collections.Generic;
using System.Text;

namespace DAL.Entity
{
    public class CvAnalysis
    {
        public int Id { get; set; }

        public string CvText { get; set; }

        public int Score { get; set; }

        public string Strengths { get; set; } // JSON string

        public string Weaknesses { get; set; }

        public string Suggestions { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}