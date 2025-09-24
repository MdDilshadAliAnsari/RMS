using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RMS.Application.Notes
{
    public class NotesDto
    {
        public Guid             Id               { get; set; }
        public string?           EntityType      { get; set; } = string.Empty;
        public Guid             EntityId         { get; set; }
        public string?          Text             { get; set; } = string.Empty;
        public DateTime         CreatedAt        { get; set; } = DateTime.UtcNow;
        public Guid             CreatedBy        { get; set; }
        public DateTime         ModifyAt         { get; set; } = DateTime.UtcNow;
        public Guid             ModifyBy         { get; set; }
        public int?             IsDeleted        { get; set; }
        public Guid CompanyID { get; set; }
    }
}
