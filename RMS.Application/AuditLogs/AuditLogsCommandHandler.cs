using MediatR;
using Microsoft.EntityFrameworkCore;
using RMS.Application.ApplicationStages;
using RMS.Application.Common.Interfaces;
using RMS.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace RMS.Application.AuditLogs
{
    #region Create AuditLogs Handler
    public class CreateAuditLogsCommandHandler : IRequestHandler<CreateAuditLogsCommand, Guid>
    {

        private readonly IAppDbContext _context;
        public CreateAuditLogsCommandHandler(IAppDbContext context)
        {
            _context = context;
        }
        public async Task<Guid> Handle(CreateAuditLogsCommand cmd, CancellationToken ct)
        {
            var istZone = TimeZoneInfo.FindSystemTimeZoneById("India Standard Time");
            var LOG = new RMS.Domain.AuditLog
            {
                Id              = Guid.NewGuid(),
                Entity          = cmd.Entity, 
                EntityId        = cmd.EntityId,
                Action          = cmd.Action,
                Data            = cmd.Data,
                CompanyId       = cmd.compId,
                IsDeleted       = 0,
                CreatedAt       = TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, istZone),
                CreatedBy       = cmd.CreatedBy,
                ModifyAt        = TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, istZone),
                ModifyBy        = cmd.ModifyBy
            };

            _context.AuditLogs.Add(LOG);
            await _context.SaveChangesAsync(ct);

            return LOG.Id;
        }


    }
    #endregion
    #region  Get All AuditLogs Handler
    public class GetAuditLogsQueryHandler : IRequestHandler<GetAllAuditLogsQuery, List<AuditLogsDto>>
    {
        private readonly IAppDbContext _context;

        public GetAuditLogsQueryHandler(IAppDbContext context)
        {
            _context = context;
        }

        public async Task<List<AuditLogsDto>> Handle(GetAllAuditLogsQuery request, CancellationToken cancellationToken)
        {
            return await _context.AuditLogs
                .AsNoTracking().Where(j=>j.CompanyId==request.compId)
                   .Select(j => new AuditLogsDto
                   {
                       Id           = j.Id,
                       Entity       = j.Entity,
                       EntityId     = j.EntityId,
                       Action       = j.Action,
                       Data         = j.Data, 
                       IsDeleted    = j.IsDeleted,
                       CreatedAt    = j.CreatedAt,
                       CreatedBy    = j.CreatedBy ?? Guid.Empty,
                       ModifyAt     = j.ModifyAt,
                       ModifyBy     = j.ModifyBy ?? Guid.Empty
                   }).ToListAsync(cancellationToken);
        }



    }



 

    #endregion
    #region Get Single AuditLogs Handler
    public class GetAuditLogsByIdQueryHandler : IRequestHandler<GetAuditLogsByIdQuery, AuditLogsDto>
    {
        private readonly IAppDbContext _context;

        public GetAuditLogsByIdQueryHandler(IAppDbContext context)
        {
            _context = context;
        }

        public async Task<AuditLogsDto> Handle(GetAuditLogsByIdQuery request, CancellationToken cancellationToken)
        {
            var istZone = TimeZoneInfo.FindSystemTimeZoneById("India Standard Time");
            var logs = await _context.AuditLogs
                .AsNoTracking()
                .Where(j => j.Id == request.Id && j.CompanyId == request.compId)
                    .Select(j => new AuditLogsDto
                    {
                        Id          = j.Id,
                        Entity      = j.Entity,
                        EntityId    = j.EntityId,
                        Action      = j.Action,
                        Data        = j.Data,
                        IsDeleted   = j.IsDeleted,
                        CreatedAt   = j.CreatedAt,
                        CreatedBy   = j.CreatedBy ?? Guid.Empty,
                        ModifyAt    = j.ModifyAt,
                        ModifyBy    = j.ModifyBy ?? Guid.Empty
                    }).FirstOrDefaultAsync(cancellationToken);





            if (logs == null)
                throw new KeyNotFoundException($"AuditLogs with Id {request.Id} not found");

            return logs;
        }
    }

    #endregion
    #region Delete AuditLogs Handler
    public class DeleteAuditLogsCommandHandler : IRequestHandler<DeleteAuditLogsCommand>
    {
        private readonly IAppDbContext _context;

        public DeleteAuditLogsCommandHandler(IAppDbContext context)
        {
            _context = context;
        }

        public async Task<Unit> Handle(DeleteAuditLogsCommand request, CancellationToken cancellationToken)
        {
            // Get IST timezone safely
            var istZone = TimeZoneInfo.FindSystemTimeZoneById("India Standard Time");

            // Fetch the job
            var offers = await _context.AuditLogs.FindAsync(new object[] { request.Id,request.compId }, cancellationToken);
            if (offers == null)
                throw new KeyNotFoundException($"AuditLogs with Id {request.Id} not found");

            // Soft delete (flag only, don't remove)
            offers.IsDeleted = 1;
            offers.ModifyAt = TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, istZone);
            offers.ModifyBy = request.DoneBy;

            await _context.SaveChangesAsync(cancellationToken);

            return Unit.Value;
        }
    }

    #endregion
    #region Update AuditLogs Handler
    public class UpdateAuditLogsCommandHandler : IRequestHandler<UpdAuditLogsCommand>
    {
        private readonly IAppDbContext _context;

        public UpdateAuditLogsCommandHandler(IAppDbContext context)
        {
            _context = context;
        }

        public async Task<Unit> Handle(UpdAuditLogsCommand request, CancellationToken cancellationToken)
        {
            var istZone = TimeZoneInfo.FindSystemTimeZoneById("India Standard Time");
            var app = await _context.AuditLogs.FindAsync(new object[] { request.Id,request.compId }, cancellationToken);
            if (app == null)
                throw new KeyNotFoundException($"AuditLogs with Id {request.Id} not found"); 

            app.Entity        = request.Entity;
            app.EntityId      = request.EntityId;
            app.Action        = request.Action;
            app.Data          = request.Data;
            app.CompanyId     = request.compId;
            app.IsDeleted     =0;
            // Update audit fields for modification
            app.ModifyAt      = TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, istZone);
            app.ModifyBy      = request.ModifyBy;

            await _context.SaveChangesAsync(cancellationToken);

            return Unit.Value;
        }
    }

    #endregion
}
