using MediatR;
using Microsoft.EntityFrameworkCore;
using RMS.Application.Applications;
using RMS.Application.Common.Interfaces;
using RMS.Application.Offers;
using RMS.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Formats.Asn1.AsnWriter;

namespace RMS.Application.Applications
{

    #region Offers Query
    public record GetAllApplicationQuery : IRequest<List<ApplicationsDto>>;
    public class GetOfferQueryHandler : IRequestHandler<GetAllApplicationsQuery, List<ApplicationsDto>>
    {
        private readonly IAppDbContext _context;

        public GetOfferQueryHandler(IAppDbContext context)
        {
            _context = context;
        }
        public async Task<List<ApplicationsDto>> Handle(GetAllApplicationsQuery request, CancellationToken cancellationToken)
        {
            return await _context.Applications
                .AsNoTracking().Where(j => j.CompanyId == request.CompId)
                .Select(j => new ApplicationsDto
                {
                    Id                  = j.Id, 
                    JobId               = j.JobId,
                    CandidateId         = j.CandidateId,
                    CurrentStage        = (int)(StageType)j.CurrentStage,
                    AppliedOn           = j.AppliedOn,
                    Source              = j.Source,
                    Score               = j.Score,
                    Status              = (int?)j.Status,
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
