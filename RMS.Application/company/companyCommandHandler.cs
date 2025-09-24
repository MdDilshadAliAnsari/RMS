using MediatR;
using RMS.Application.Common.Interfaces;
using RMS.Domain.Entities;
using RMS.Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Formats.Asn1.AsnWriter;
using Microsoft.EntityFrameworkCore;
using RMS.Application.Applications;

namespace RMS.Application.company
{
    #region Create App Handler
    public class CreatecCompanyCommandHandler : IRequestHandler<CreatecompanyCommand, Guid>
    {

        private readonly IAppDbContext _context;
        public CreatecCompanyCommandHandler(IAppDbContext context)
        {
            _context = context;
        }
        public async Task<Guid> Handle(CreatecompanyCommand cmd, CancellationToken ct)
        {
    
            var istZone = TimeZoneInfo.FindSystemTimeZoneById("India Standard Time");
            var comp = new CompanyMaster
            {
                Id              = Guid.NewGuid(),
                CompCode        = cmd.CompCode,
                CompName        = cmd.CompName,
                IsDeleted       = 0,
                CreatedAt       = TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, istZone),
                CreatedBy       = cmd.CreatedBy 
             
            };

            _context.CompanyMasters.Add(comp);
            await _context.SaveChangesAsync(ct);

            

          return comp.Id;
        }


    }
    #endregion
    #region  Get All Offers Handler
    public class GetAllcompanyQueryHandler : IRequestHandler<GetAllcompanyQuery, List<CompanyDto>>
    {
        private readonly IAppDbContext _context;

        public GetAllcompanyQueryHandler(IAppDbContext context)
        {
            _context = context;
        }

        public async Task<List<RMS.Application.company.CompanyDto>> Handle(GetAllcompanyQuery request, CancellationToken cancellationToken)
        {
            return await _context.CompanyMasters
                .AsNoTracking()
                   .Select(j => new CompanyDto
                   { 
                       Id               = j.Id, 
                       CompName        = j.CompName,
                       CompCode           = j.CompCode, 
                       IsDeleted        = j.IsDeleted,
                       CreatedAt        = j.CreatedAt,
                       CreatedBy        = j.CreatedBy ?? Guid.Empty,
                       ModifyAt         = j.ModifyAt,
                       ModifyBy         = j.ModifyBy ?? Guid.Empty 
                       
                   })
                .ToListAsync(cancellationToken);
        } 
    }

    #endregion
    #region Get Single Offers Handler 
    public class GetcompanyByIdQueryHandler : IRequestHandler<GetcompanyByIdQuery, RMS.Application.company.CompanyDto>
    {
        private readonly IAppDbContext _context;

        public GetcompanyByIdQueryHandler(IAppDbContext context)
        {
            _context = context;
        }

        public async Task<RMS.Application.company.CompanyDto> Handle(GetcompanyByIdQuery request, CancellationToken cancellationToken)
        {
            var App = await _context.CompanyMasters
                .AsNoTracking()
                .Where(j => j.Id == request.Id  )
                    .Select(j => new RMS.Application.company.CompanyDto
                    {

                        Id = j.Id,
                        CompName = j.CompName,
                        CompCode = j.CompCode,
                        IsDeleted = j.IsDeleted,
                        CreatedAt = j.CreatedAt,
                        CreatedBy = j.CreatedBy ?? Guid.Empty,
                        ModifyAt = j.ModifyAt,
                        ModifyBy = j.ModifyBy ?? Guid.Empty
                    }) .FirstOrDefaultAsync(cancellationToken);

 



            if (App == null)
                throw new KeyNotFoundException($"Company with Id {request.Id} not found");

            return App;
        }
    }

    #endregion
    #region Delete Offers Handler
    public class DeletecompanyCommandHandler : IRequestHandler<DeletecompanyCommand>
    {
        private readonly IAppDbContext _context;

        public DeletecompanyCommandHandler(IAppDbContext context)
        {
            _context = context;
        }

        public async Task<Unit> Handle(DeletecompanyCommand request, CancellationToken cancellationToken)
        {
            // Get IST timezone safely
            var istZone = TimeZoneInfo.FindSystemTimeZoneById("India Standard Time");

            // Fetch the job
            var offers = await _context.CompanyMasters.FindAsync(new object[] { request.Id  }, cancellationToken);
            if (offers == null)
                throw new KeyNotFoundException($"Company with Id {request.Id} not found");

            // Soft delete (flag only, don't remove)
             
            offers.IsDeleted = 1;
            offers.ModifyAt = TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, istZone);
            offers.ModifyBy = request.DoneBy;

            await _context.SaveChangesAsync(cancellationToken);

            return Unit.Value;
        }
    }

    #endregion
    #region Update Offers Handler
    public class UpdcompanyCommandHandler : IRequestHandler<UpdcompanyCommand>
    {
        private readonly IAppDbContext _context;

        public UpdcompanyCommandHandler(IAppDbContext context)
        {
            _context = context;
        }

        public async Task<Unit> Handle(UpdcompanyCommand request, CancellationToken cancellationToken)
        {
            var istZone = TimeZoneInfo.FindSystemTimeZoneById("India Standard Time");
            var app = await _context.CompanyMasters.FindAsync(new object[] { request.Id  }, cancellationToken);
            if (app == null)
                throw new KeyNotFoundException($"Applications with Id {request.Id} not found");


            app.CompCode        = request.CompCode;
            app.CompName        = request.CompName; 

            // Update audit fields for modification
            app.ModifyAt        = TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, istZone);
            app.ModifyBy        = request.ModifyBy;

            await _context.SaveChangesAsync(cancellationToken);

            return Unit.Value;
        }
    }

    #endregion
}
