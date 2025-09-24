using MediatR;
using Microsoft.EntityFrameworkCore;
using RMS.Application.Candidates;
using RMS.Application.Common.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RMS.Application.Candidates
{
    #region   Candidates
    public record GetAllCandidateQuery : IRequest<List<CandidatesDto>>;
    public class GetAllCandidateQueryHandler : IRequestHandler<GetAllCandidatesQuery, List<CandidatesDto>>
    {
        private readonly IAppDbContext _context;

        public GetAllCandidateQueryHandler(IAppDbContext context)
        {
            _context = context;
        }
        public async Task<List<CandidatesDto>> Handle(GetAllCandidatesQuery request, CancellationToken cancellationToken)
        {
            return await _context.Candidates
                .AsNoTracking().Where(j=>j.CompanyId==request.compId)
                .Select(j => new CandidatesDto
                {
                    Id              = j.Id,
                    Name            = j.Name,
                    Email           = j.Email,
                    Phone           = j.Phone,
                    Skills          = j.Skills,
                    ExperienceYears = j.ExperienceYears,
                    CurrentCTC      = j.CurrentCTC,
                    ExpectedCTC     = j.ExpectedCTC,
                    ResumeUrl       = j.ResumeUrl, 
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
