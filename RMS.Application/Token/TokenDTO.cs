using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RMS.Application.Token
{
    public class TokenDTO
    {
        public Guid                 Id              { get; set; }
        public Guid                 UserId          { get; set; }
        public string               TOKEN           { get; set; } = string.Empty;
        public string               REFRESHTOKEN    { get; set; } = string.Empty;
        public string               TOKENTYPE       { get; set; } = string.Empty;
        public DateTime             ISSUEDAT        { get; set; } = DateTime.UtcNow;
        public DateTime             EXPIREDAT       { get; set; } = DateTime.UtcNow;
        public int?                 ISREVOKED       { get; set; }
        public string               IPADDRESS       { get; set; } = string.Empty;
        public string               USERAGENT       { get; set; } = string.Empty;
        public DateTime             CreatedAt       { get; set; } = DateTime.UtcNow;
        public Guid?                CreatedBy       { get; set; }
        public DateTime             ModifyAt        { get; set; } = DateTime.UtcNow;
        public Guid?                ModifyBy        { get; set; }
        public int?                 IsDeleted       { get; set; }
        public Guid CompanyID { get; set; }
    }
}
 
 
 
 
 