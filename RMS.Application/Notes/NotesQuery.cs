using MediatR;
using Microsoft.EntityFrameworkCore;
using RMS.Application.Common.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RMS.Application.Notes
{
    #region Jobs Notes
    public record GetNotesQuery : IRequest<List<NotesDto>>;
    public class GetNotesQueryHandler : IRequestHandler<GetAllNotesQuery, List<NotesDto>>
    {
        private readonly IAppDbContext _context;

        public GetNotesQueryHandler(IAppDbContext context)
        {
            _context = context;
        }
        public async Task<List<NotesDto>> Handle(GetAllNotesQuery request, CancellationToken cancellationToken)
        {
            return await _context.Notes
                .AsNoTracking().Where(j=>j.CompanyId==request.compId)
                .Select(j => new NotesDto
                {
                    Id = j.Id,
                    EntityType = j.EntityType,
                    EntityId = j.EntityId,
                    Text = j.Text,
                    CompanyID = j.CompanyId ?? Guid.Empty,
                    IsDeleted = j.IsDeleted,
                    CreatedAt = j.CreatedAt,
                    CreatedBy = j.CreatedBy ?? Guid.Empty,
                    ModifyAt = j.ModifyAt,
                    ModifyBy = j.ModifyBy ?? Guid.Empty
                }).ToListAsync(cancellationToken);
        }

    }
    #endregion
}


