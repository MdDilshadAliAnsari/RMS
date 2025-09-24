using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RMS.Application.CandidateTags
{
    public class CandidateTagsDto
    {
        public Guid         Id           { get; set; }
        public Guid         candidateid { get; set; }
        public Guid         TagId           { get; set; }
        
        public DateTime     CreatedAt       { get; set; } = DateTime.UtcNow;
        public Guid         CreatedBy       { get; set; }
        public DateTime     ModifyAt        { get; set; } = DateTime.UtcNow;
        public Guid         ModifyBy        { get; set; }

        public int?         IsDeleted       { get; set; }
        public Guid CompanyID { get; set; }
    }
}
