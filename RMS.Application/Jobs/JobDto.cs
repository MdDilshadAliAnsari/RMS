using RMS.Domain.Entities;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RMS.Application.Jobs
{ 
    public class jobDto
    {
        public Guid         Id { get; set; }
        public string       Code { get; set; } = string.Empty;
        public string       Title { get; set; } = string.Empty;
        public string       Dept { get; set; } = string.Empty;
        public string       Location { get; set; } = string.Empty;
        public string       Description { get; set; } = string.Empty;
        public int          MinExp { get; set; }
        public int          MaxExp { get; set; }
        public string       SalaryRange { get; set; } = string.Empty;
        public JobStatus    Status { get; set; }
        public DateTime     CreatedAt { get; set; } = DateTime.UtcNow;
        public Guid         CreatedBy { get; set; }
        public DateTime     ModifyAt { get; set; } = DateTime.UtcNow;
        public Guid         ModifyBy { get; set; }
        public Guid CompanyID { get; set; }
    }

}
