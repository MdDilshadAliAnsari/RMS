using MediatR;
using Microsoft.EntityFrameworkCore;
using RMS.Application.Candidates;
using RMS.Application.Common.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RMS.Application.CandidateTags
{
    #region   Candidates
    public record GetAllCandidatesQuery : IRequest<List<CandidateTagsDto>>;
    public class GetAllCandidatesTagQueryHandler : IRequestHandler<GetAllCandidateTagsQuery, List<CandidateTagsDto>>
    {
        private readonly IAppDbContext _context;

        public GetAllCandidatesTagQueryHandler(IAppDbContext context)
        {
            _context = context;
        }
        public async Task<List<CandidateTagsDto>> Handle(GetAllCandidateTagsQuery request, CancellationToken cancellationToken)
        {
            return await _context.CandidateTags
                .AsNoTracking().Where(j => j.CompanyId == request.compId)
                .Select(j => new CandidateTagsDto
                {
                    candidateid     = j.CandidateId,
                    CompanyID       = j.CompanyId ?? Guid.Empty,
                    TagId           = j.TagId, 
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
