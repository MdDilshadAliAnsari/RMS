using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RMS.Application.Offers
{
    public class OffersDto
    {
        public Guid             Id              { get; set; }
        public Guid             ApplicationId   { get; set; }
        public decimal?          ProposedCTC     { get; set; }  
        public DateTime         JoiningDate     { get; set; } = DateTime.UtcNow;
        public int?             Status          { get; set; } 
        public DateTime         CreatedAt       { get; set; } = DateTime.UtcNow;
        public Guid             CreatedBy       { get; set; }
        public DateTime         ModifyAt        { get; set; } = DateTime.UtcNow;
        public Guid             ModifyBy        { get; set; }
        public int?             IsDeleted       { get; set; }
        public Guid CompanyID { get; set; }
    }
}
