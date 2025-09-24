using RMS.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Net.Mime.MediaTypeNames;

namespace RMS.Application.Applications
{
    public class ApplicationsDto
    {
        public Guid         Id                  { get; set; }
        public Guid         JobId               { get; set; }
        public Guid         CandidateId         { get; set; }
        public int?         CurrentStage        { get; set; }
        public DateTime     AppliedOn           { get; set; } = DateTime.UtcNow;
        public string?      Source              { get; set; } = string.Empty;
        public int?         Score               { get; set; }
        public int?         Status              { get; set; }         
        public DateTime     CreatedAt           { get; set; } = DateTime.UtcNow;
        public Guid         CreatedBy           { get; set; }
        public DateTime     ModifyAt            { get; set; } = DateTime.UtcNow;
        public Guid         ModifyBy            { get; set; }

        public int?         IsDeleted { get; set; }
        public Guid         CompanyID { get; set; }
    }
}
