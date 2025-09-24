using RMS.Domain.Entities;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RMS.Application.User
{ 
    public class UserDto
    {
        public Guid?            Id              { get; set; }
        public string?          Username        { get; set; } = string.Empty;
        public string?          Email           { get; set; } = string.Empty;
        public int?             Status          { get; set; }
        public DateTime?        CreatedAt       { get; set; } = DateTime.UtcNow;
        public Guid?            CreatedBy       { get; set; }
        public DateTime?        ModifyAt        { get; set; } = DateTime.UtcNow;
        public Guid?            ModifyBy        { get; set; }

        public int? IsDeleted { get; set; }      
       public Guid CompanyID { get; set; }
    }

}
