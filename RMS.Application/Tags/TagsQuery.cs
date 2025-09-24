using MediatR;
using Microsoft.EntityFrameworkCore;
using RMS.Application.Common.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RMS.Application.Tags
{
    #region Jobs Query
    public record GetTagsQuery : IRequest<List<TagsDto>>;
    public class GetTagQueryHandler : IRequestHandler<GetAllTagsQuery, List<TagsDto>>
    {
        private readonly IAppDbContext _context;

        public GetTagQueryHandler(IAppDbContext context)
        {
            _context = context;
        }
        public async Task<List<TagsDto>> Handle(GetAllTagsQuery request, CancellationToken cancellationToken)
        {
            return await _context.Tags
                .AsNoTracking().Where(j=>j.CompanyId==request.compId)
                .Select(j => new TagsDto
                {
                    Id = j.Id,
                    IsDeleted = j.IsDeleted,
                    CreatedAt = j.CreatedAt,
                    CreatedBy = j.CreatedBy ?? Guid.Empty,
                    ModifyAt = j.ModifyAt,
                    ModifyBy = j.ModifyBy ?? Guid.Empty
                })
                .ToListAsync(cancellationToken);
        }

    }
    #endregion
}
