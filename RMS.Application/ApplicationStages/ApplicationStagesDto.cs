using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RMS.Application.ApplicationStages
{
    public class ApplicationStagesDto
    {
        public Guid         Id              { get; set; }
        public Guid         ApplicationId   { get; set; }
        public int?         StageType       { get; set; }
        public DateTime     ScheduledAt     { get; set; } = DateTime.UtcNow;
        public Guid?        InterviewerId   { get; set; }
        public string?      Feedback        { get; set; } = string.Empty;
     
        public int?         Outcome         { get; set; }
        public DateTime     CreatedAt       { get; set; } = DateTime.UtcNow;
        public Guid         CreatedBy       { get; set; }
        public DateTime     ModifyAt        { get; set; } = DateTime.UtcNow;
        public Guid         ModifyBy        { get; set; }

        public int?         IsDeleted       { get; set; }
        public Guid CompanyID { get; set; }
    }
}
