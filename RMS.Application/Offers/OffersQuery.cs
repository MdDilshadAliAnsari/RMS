using MediatR;
using Microsoft.EntityFrameworkCore;
using RMS.Application.Common.Interfaces;
using RMS.Application.Tags;
using RMS.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RMS.Application.Offers
{
    #region Offers Query
    public record GetOffersQuery : IRequest<List<OffersDto>>;
    public class GetOfferQueryHandler : IRequestHandler<GetAllOffersQuery, List<OffersDto>>
    {
        private readonly IAppDbContext _context;

        public GetOfferQueryHandler(IAppDbContext context)
        {
            _context = context;
        }
        public async Task<List<OffersDto>> Handle(GetAllOffersQuery request, CancellationToken cancellationToken)
        {
            return await _context.Offers
                .AsNoTracking().Where(j=>j.CompanyId==request.compId)
                .Select(j => new OffersDto
                {
                    Id = j.Id,

                    ApplicationId   = j.ApplicationId,
                    ProposedCTC     = j.ProposedCTC ,
                    JoiningDate     = j.JoiningDate ,
                    CompanyID       = j.CompanyId ?? Guid.Empty,
                    Status          = (int?)j.Status,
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
 
