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

namespace RMS.Application.company
{

    #region Offers Query
    public record GetAllcompQuery : IRequest<List<CompanyDto>>;
    public class AllcompanyQueryHandler : IRequestHandler<GetAllcompanyQuery, List<CompanyDto>>
    {
        private readonly IAppDbContext _context;

        public AllcompanyQueryHandler(IAppDbContext context)
        {
            _context = context;
        }
        public async Task<List<CompanyDto>> Handle(GetAllcompanyQuery request, CancellationToken cancellationToken)
        {
            return await _context.CompanyMasters
                .AsNoTracking() 
                .Select(j => new CompanyDto
                {
                    Id = j.Id,
                    CompName = j.CompName,
                    CompCode = j.CompCode,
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
