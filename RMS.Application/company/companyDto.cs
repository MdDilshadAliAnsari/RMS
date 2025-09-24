using RMS.Domain.Entities;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Net.Mime.MediaTypeNames;

namespace RMS.Application.company
{
   
    public class CompanyDto
    {
        public Guid Id { get; set; } 
 
        public string CompCode { get; set; } 
 
        public string CompName { get; set; }

        public DateTime CreatedAt { get; set; }

        public Guid? CreatedBy { get; set; }

        public DateTime ModifyAt { get; set; } 

        public Guid? ModifyBy { get; set; }

        public int? IsDeleted { get; set; }
    }
}
