using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using RMS.Application.Common.Interfaces;
using MediatR;
using RMS.Domain.Entities;

namespace RMS.Application.ApplicationStages
{
    #region Offers Query
    public record GetAppstageQuery : IRequest<List<ApplicationStagesDto>>;
    public class GetAllAppstageQueryHandler : IRequestHandler<GetAllAppstageQuery, List<ApplicationStagesDto>>
    {
        private readonly IAppDbContext _context;

        public GetAllAppstageQueryHandler(IAppDbContext context)
        {
            _context = context;
        }
        public async Task<List<ApplicationStagesDto>> Handle(GetAllAppstageQuery request, CancellationToken cancellationToken)
        {
            return await _context.ApplicationStages
                .AsNoTracking().Where(j=>j.CompanyId==request.compId)
                .Select(j => new ApplicationStagesDto
                {
                    Id                  = j.Id,
                    ApplicationId       = j.ApplicationId,
                    StageType           = (int?)(StageType)j.StageType,
                    ScheduledAt         = Convert.ToDateTime(j.ScheduledAt),
                    InterviewerId       = j.InterviewerId,
                    Feedback            = j.Feedback,
                    Outcome             = (int?)(StageOutcome)j.Outcome,
                    IsDeleted           = j.IsDeleted,
                    CreatedAt           = j.CreatedAt,
                    CreatedBy           = j.CreatedBy ?? Guid.Empty,
                    ModifyAt            = j.ModifyAt,
                    ModifyBy            = j.ModifyBy ?? Guid.Empty
                }).ToListAsync(cancellationToken);
        }

    }
    #endregion
}
