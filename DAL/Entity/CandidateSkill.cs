using System;
using System.Collections.Generic;
using System.Text;

namespace DAL.Entity
{
    public class CandidateSkill
    {
        public int Id { get; set; }

        public int CandidateProfileId { get; set; }
        public int SkillId { get; set; }

        public CandidateProfile CandidateProfile { get; set; }
        public Skill Skill { get; set; }
    }
}
