using MediatR;
using Microsoft.EntityFrameworkCore;
using RMS.Application.Common.Interfaces;
using RMS.Application.Tags;
using RMS.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RMS.Application.Token
{
    #region Offers Query
    public record GetTokensQuery : IRequest<List<TokenDTO>>;
    public class GetTokensQueryHandler : IRequestHandler<GetAllTokenQuery, List<TokenDTO>>
    {
        private readonly IAppDbContext _context;

        public GetTokensQueryHandler(IAppDbContext context)
        {
            _context = context;
        }
        public async Task<List<TokenDTO>> Handle(GetAllTokenQuery request, CancellationToken cancellationToken)
        {
            return await _context.AUTHTOKENS
                .AsNoTracking().Where(j => j.CompanyId == request.compId)
                .Select(j => new TokenDTO
                {
                    Id              = j.Id,
                    UserId          = j.UserId,
                    TOKEN           = j.TOKEN,
                    REFRESHTOKEN    = j.REFRESHTOKEN,
                    TOKENTYPE       = j.TOKENTYPE,
                    ISSUEDAT        = j.ISSUEDAT,
                    EXPIREDAT       = j.EXPIREDAT,
                    USERAGENT       = j.USERAGENT,
                    ISREVOKED       = j.ISREVOKED,
                    IPADDRESS       = j.IPADDRESS,
                    IsDeleted       = j.IsDeleted,
                    CreatedAt       = j.CreatedAt,
                    CreatedBy       = j.CreatedBy ?? Guid.Empty,
                    ModifyAt        = j.ModifyAt,
                    ModifyBy        = j.ModifyBy ?? Guid.Empty
                }).ToListAsync(cancellationToken);
        }

    }
    #endregion
}
 
