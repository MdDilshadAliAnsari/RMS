using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using RMS.Application.Common.Interfaces;
using MediatR;

namespace RMS.Application.Jobs
{
    #region Jobs Query
    public record GetAllJobQuery : IRequest<List<jobDto>>;
    public class GetAllJobQueryHandler : IRequestHandler<GetAllJobsQuery, List<jobDto>>
    {
        private readonly IAppDbContext _context;

        public GetAllJobQueryHandler(IAppDbContext context)
        {
            _context = context;
        } 
        public async Task<List<jobDto>> Handle(GetAllJobsQuery request, CancellationToken cancellationToken)
        {
            return await _context.Jobs
                .AsNoTracking().Where(j=> j.CompanyId == request.compId)
                .Select(j => new jobDto
                {
                    Id          = j.Id,
                    Code        = j.Code,
                    Title       = j.Title,
                    Dept        = j.Dept,
                    Location    = j.Location,
                    Description = j.Description,
                    MinExp      = j.MinExp ?? 0,
                    MaxExp      = j.MaxExp ?? 0,
                    SalaryRange = j.SalaryRange,
                    Status      = j.Status,
                    CreatedAt   = j.CreatedAt,
                    CreatedBy   = j.CreatedBy ?? Guid.Empty,
                    ModifyAt    = j.ModifyAt,
                    ModifyBy    = j.ModifyBy ?? Guid.Empty 
                }).ToListAsync(cancellationToken);
        }

    }
    #endregion

}
