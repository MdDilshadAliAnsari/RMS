using RMS.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RMS.Application.OTP
{
    public class OTPDto
    {
        public Guid                 Id                  { get; set; }
        public UserType?            UserType            { get; set; }
        public string               Email               { get; set; } = string.Empty;
        public string               OTP                 { get; set; } = string.Empty;
        public int                  IsValidateOTP       { get; set; }
        public DateTime             OTPCreatedAt        { get; set; } = DateTime.UtcNow;
        public DateTime             OTPValidateAt       { get; set; } = DateTime.UtcNow;
        public DateTime             CreatedAt           { get; set; } = DateTime.UtcNow;
        public Guid?                CreatedBy           { get; set; }
        public DateTime             ModifyAt            { get; set; } = DateTime.UtcNow;
        public Guid?                ModifyBy            { get; set; }
        public int?                 IsDeleted           { get; set; }
        public Guid CompanyId { get; set; }
    }
}

 
