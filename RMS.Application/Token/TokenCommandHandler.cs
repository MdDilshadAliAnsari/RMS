using MediatR;
using Microsoft.EntityFrameworkCore;
using RMS.Application.Common.Interfaces;
using RMS.Application.Tags;
using RMS.Domain;
using RMS.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;

namespace RMS.Application.Token
{
    #region Create Token Handler
    public class CreateTokenCommandHandler : IRequestHandler<CreateTokenCommand, Guid>
    {

        private readonly IAppDbContext _context;
        public CreateTokenCommandHandler(IAppDbContext context)
        {
            _context = context;
        }
        public async Task<Guid> Handle(CreateTokenCommand cmd, CancellationToken ct)
        { 
            var istZone = TimeZoneInfo.FindSystemTimeZoneById("India Standard Time"); 
            var Authtokendata = new AUTHTOKEN
            { 
                Id                  = Guid.NewGuid(),
                UserId              = cmd.UserId,
                TOKEN               = cmd.TOKEN,
                CompanyId           = cmd.compId,
                REFRESHTOKEN        = cmd.REFRESHTOKEN,
                TOKENTYPE           = cmd.TOKENTYPE,
                ISSUEDAT            = cmd.ISSUEDAT,
                EXPIREDAT           = cmd.EXPIREDAT,
                ISREVOKED           = cmd.ISREVOKED??0,
                IPADDRESS           = cmd.IPADDRESS,
                USERAGENT           = cmd.USERAGENT,
                IsDeleted           = 0,
                CreatedAt           = TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, istZone),
                CreatedBy           = cmd.CreatedBy ?? Guid.Empty,
                ModifyAt            = TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, istZone),
                ModifyBy            = cmd.CreatedBy??Guid.Empty

            };
            _context.AUTHTOKENS.Add(Authtokendata);
            await _context.SaveChangesAsync(ct);

            return Authtokendata.Id; 
             
        }


    }
    #endregion
    #region  Get All Token Handler
    public class GetTokenQueryHandler : IRequestHandler<GetAllTokenQuery, List<RMS.Application.Token.TokenDTO>>
    {
        private readonly IAppDbContext _context;

        public GetTokenQueryHandler(IAppDbContext context)
        {
            _context = context;
        }

        public async Task<List<RMS.Application.Token.TokenDTO>> Handle(GetAllTokenQuery request, CancellationToken cancellationToken)
        {
            return await _context.AUTHTOKENS
                .AsNoTracking().Where(j=>j.CompanyId==request.compId)
                   .Select(j => new RMS.Application.Token.TokenDTO
                   {
                       Id                   = j.Id,
                       UserId               = j.UserId,
                       TOKEN                = j.TOKEN,
                       CompanyID            = j.CompanyId ?? Guid.Empty,
                       REFRESHTOKEN         = j.REFRESHTOKEN,
                       TOKENTYPE            = j.TOKENTYPE,
                       ISSUEDAT             = j.ISSUEDAT,
                       EXPIREDAT            = j.EXPIREDAT,
                       USERAGENT            = j.USERAGENT,
                       ISREVOKED            =  j.ISREVOKED,
                       IPADDRESS            = j.IPADDRESS,
                       IsDeleted            = j.IsDeleted,
                       CreatedAt            = j.CreatedAt,
                       CreatedBy            = j.CreatedBy ?? Guid.Empty,
                       ModifyAt             = j.ModifyAt,
                       ModifyBy             = j.ModifyBy ?? Guid.Empty
                   })
                .ToListAsync(cancellationToken);
        }
        //public Guid UserId { get; set; }
        //public string TOKEN { get; set; } = string.Empty;
        //public string REFRESHTOKEN { get; set; } = string.Empty;
        //public string TOKENTYPE { get; set; } = string.Empty;
        //public DateTime ISSUEDAT { get; set; } = DateTime.UtcNow;
        //public DateTime EXPIREDAT { get; set; } = DateTime.UtcNow;
        //public int? ISREVOKED { get; set; }
        //public string IPADDRESS { get; set; } = string.Empty;
        //public string USERAGENT { get; set; } = string.Empty;


    }

    #endregion
    #region Get Single Token Handler
    public class GetTokenByIdQueryHandler : IRequestHandler<GetTokenByIdQuery, RMS.Application.Token.TokenDTO>
    {
        private readonly IAppDbContext _context;

        public GetTokenByIdQueryHandler(IAppDbContext context)
        {
            _context = context;
        }

        public async Task<RMS.Application.Token.TokenDTO> Handle(GetTokenByIdQuery request, CancellationToken cancellationToken)
        {
            var tags = await _context.AUTHTOKENS
                .AsNoTracking()
                .Where(j => j.Id == request.Id && j.CompanyId == request.compId)
                    .Select(j => new RMS.Application.Token.TokenDTO
                    {
                        Id              = j.Id,
                        UserId          = j.UserId,
                        TOKEN           = j.TOKEN,
                        REFRESHTOKEN    = j.REFRESHTOKEN,
                        CompanyID       = j.CompanyId ?? Guid.Empty,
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
                    })  .FirstOrDefaultAsync(cancellationToken);

            if (tags == null)
                throw new KeyNotFoundException($"Token with Id {request.Id} not found");

            return tags;
        }
    }

    #endregion
    #region Delete Token Handler
    public class DeleteTokenCommandHandler : IRequestHandler<DeleteTokenCommand>
    {
        private readonly IAppDbContext _context;

        public DeleteTokenCommandHandler(IAppDbContext context)
        {
            _context = context;
        }

        public async Task<Unit> Handle(DeleteTokenCommand request, CancellationToken cancellationToken)
        {
            // Get IST timezone safely
            var istZone = TimeZoneInfo.FindSystemTimeZoneById("India Standard Time");

            // Fetch the job
            var Tokens = await _context.AUTHTOKENS.FindAsync(new object[] { request.Id,request.compId }, cancellationToken);
            if (Tokens == null)
                throw new KeyNotFoundException($"Token with Id {request.Id} not found");

            // Soft delete (flag only, don't remove)
            Tokens.ISREVOKED = 1;
            Tokens.IsDeleted = 1;
            Tokens.ModifyAt = TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, istZone);
            Tokens.ModifyBy = request.DoneBy;

            await _context.SaveChangesAsync(cancellationToken);

            return Unit.Value;
        }
    }

    #endregion
    #region Update Token Handler
    public class UpdateTokenCommandHandler : IRequestHandler<UpdateTokenCommand>
    {
        private readonly IAppDbContext _context;

        public UpdateTokenCommandHandler(IAppDbContext context)
        {
            _context = context;
        }

        public async Task<Unit> Handle(UpdateTokenCommand request, CancellationToken cancellationToken)
        {
            var istZone = TimeZoneInfo.FindSystemTimeZoneById("India Standard Time");
            var offers = await _context.AUTHTOKENS.FindAsync(new object[] { request.Id, request.compId }, cancellationToken);
            if (offers == null)
                throw new KeyNotFoundException($"offers with Id {request.Id} not found");

            // Update business fields
            offers.UserId       = request.UserId;
            offers.TOKEN        = request.TOKEN;
            offers.REFRESHTOKEN = request.REFRESHTOKEN;
            offers.TOKENTYPE    = request.TOKENTYPE;
            offers.ISSUEDAT     = request.ISSUEDAT;
            offers.EXPIREDAT    = request.EXPIREDAT;
            offers.ISREVOKED    = request.ISREVOKED ?? 0;
            offers.IPADDRESS    = request.IPADDRESS;
            offers.USERAGENT    = request.USERAGENT;
            offers.IsDeleted    = 0;

            offers.IsDeleted = 0;
            // Update audit fields for modification
            offers.ModifyAt = TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, istZone);
            offers.ModifyBy = request.ModifyBy ?? Guid.Empty;

            await _context.SaveChangesAsync(cancellationToken);

            return Unit.Value;
        }
    }

    #endregion
  
}
