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

namespace RMS.Application.AuditLogs
{
    #region   AuditLogs
    public record GetAuditLogQuery : IRequest<List<AuditLogsDto>>;
    public class GetAllAuditLogsQueryHandler : IRequestHandler<GetAllAuditLogsQuery, List<AuditLogsDto>>
    {
        private readonly IAppDbContext _context;

        public GetAllAuditLogsQueryHandler(IAppDbContext context)
        {
            _context = context;
        }
        public async Task<List<AuditLogsDto>> Handle(GetAllAuditLogsQuery request, CancellationToken cancellationToken)
        {
            return await _context.AuditLogs
                .AsNoTracking().Where(j=>j.CompanyId==request.compId)
                .Select(j => new AuditLogsDto
                {
                    Id          =      j.Id,
                    Entity      = j.Entity,
                    EntityId    = j.EntityId,
                    Action      = j.Action,
                    Data        = j.Data,
                    IsDeleted   = j.IsDeleted,
                    CreatedAt   = j.CreatedAt,
                    CreatedBy   = j.CreatedBy ?? Guid.Empty,
                    ModifyAt    = j.ModifyAt,
                    ModifyBy    = j.ModifyBy ?? Guid.Empty
                }).ToListAsync(cancellationToken);
        }

    }
    #endregion
}
