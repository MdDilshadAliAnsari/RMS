using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RMS.Application.AuditLogs
{
    public class AuditLogsDto
    {
        public Guid             Id              { get; set; }
        public string?          Entity          { get; set; }
        public Guid             EntityId        { get; set; } 
        public string           Action          { get; set; } = string.Empty; 
        public string           Data            { get; set; } = string.Empty;  
        public DateTime         CreatedAt       { get; set; } = DateTime.UtcNow;
        public Guid             CreatedBy       { get; set; }
        public DateTime         ModifyAt        { get; set; } = DateTime.UtcNow;
        public Guid             ModifyBy        { get; set; } 
        public int?             IsDeleted       { get; set; }
        public Guid CompanyID { get; set; }
    }
}
