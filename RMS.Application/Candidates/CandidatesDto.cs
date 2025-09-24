using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RMS.Application.Candidates
{
    public class CandidatesDto
    {
        public Guid             Id              { get; set; }
        public string?          Name            { get; set; }
        public string?          Email           { get; set; }
        public string?          Phone           { get; set; } 
        public string?          Skills          { get; set; }
        public int?             ExperienceYears { get; set; }  
        public decimal?          CurrentCTC      { get; set; }
        public decimal?          ExpectedCTC     { get; set; } 
        public string?          ResumeUrl       { get; set; } 
        public DateTime         CreatedAt       { get; set; } = DateTime.UtcNow;
        public Guid             CreatedBy       { get; set; }
        public DateTime         ModifyAt        { get; set; } = DateTime.UtcNow;
        public Guid             ModifyBy        { get; set; }
        public int?             IsDeleted       { get; set; }
        public Guid CompanyID { get; set; }
    }
}
