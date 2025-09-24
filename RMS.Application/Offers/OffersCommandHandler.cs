using MediatR;
using Microsoft.EntityFrameworkCore;
using RMS.Application.Common.Interfaces;
using RMS.Application.Tags;
using RMS.Domain;
using RMS.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RMS.Application.Offers
{
    #region Create Offers Handler
    public class CreateOffersCommandHandler : IRequestHandler<CreateOffersCommand, Guid>
    {

        private readonly IAppDbContext _context;
        public CreateOffersCommandHandler(IAppDbContext context)
        {
            _context = context;
        }
        public async Task<Guid> Handle(CreateOffersCommand cmd, CancellationToken ct)
        {
            //if (await _context.Offers.AnyAsync(j => j.ApplicationId == cmd.ApplicationId, ct))
            //{
            //    throw new FluentValidation.ValidationException("Offer  already exists");
            //}
            var istZone = TimeZoneInfo.FindSystemTimeZoneById("India Standard Time"); 
            var offer = new Offer
            {
                Id = Guid.NewGuid(),
                ApplicationId = cmd.ApplicationId,
                ProposedCTC = cmd.ProposedCTC,
                JoiningDate = TimeZoneInfo.ConvertTimeFromUtc(DateTime.SpecifyKind(cmd.JoiningDate, DateTimeKind.Utc), istZone),  
                Status = (OfferStatus)cmd.Status,
                IsDeleted = 0,
                CompanyId = cmd.compId,
                CreatedAt = TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, istZone),
                CreatedBy = cmd.CreatedBy,
                ModifyAt = TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, istZone),
                ModifyBy = cmd.ModifyBy
            };

            _context.Offers.Add(offer);
            await _context.SaveChangesAsync(ct);

            return offer.Id;
        }


    }
    #endregion
    #region  Get All Offers Handler
    public class GetOffersQueryHandler : IRequestHandler<GetAllOffersQuery, List<RMS.Application.Offers.OffersDto>>
    {
        private readonly IAppDbContext _context;

        public GetOffersQueryHandler(IAppDbContext context)
        {
            _context = context;
        }

        public async Task<List<RMS.Application.Offers.OffersDto>> Handle(GetAllOffersQuery request, CancellationToken cancellationToken)
        {
            return await _context.Offers
                .AsNoTracking().Where(j=>j.CompanyId==request.compId)
                   .Select(j => new RMS.Application.Offers.OffersDto
                   {
                       Id               = j.Id,
                       ApplicationId    = j.ApplicationId,
                       ProposedCTC      = j.ProposedCTC,
                       CompanyID        = j.CompanyId ?? Guid.Empty, 
                       JoiningDate      = j.JoiningDate,
                       IsDeleted        = j.IsDeleted,
                       Status           = (int?)(OfferStatus)j.Status,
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
    public class GetOffersByIdQueryHandler : IRequestHandler<GetOffersByIdQuery, RMS.Application.Offers.OffersDto>
    {
        private readonly IAppDbContext _context;

        public GetOffersByIdQueryHandler(IAppDbContext context)
        {
            _context = context;
        }

        public async Task<RMS.Application.Offers.OffersDto> Handle(GetOffersByIdQuery request, CancellationToken cancellationToken)
        {
            var tags = await _context.Offers
                .AsNoTracking()
                .Where(j => j.Id == request.Id && j.CompanyId == request.compId)
                    .Select(j => new RMS.Application.Offers.OffersDto
                    {
                        Id = j.Id,
                        ApplicationId = j.ApplicationId,
                        ProposedCTC = j.ProposedCTC,
                        JoiningDate = j.JoiningDate,
                        CompanyID = j.CompanyId ?? Guid.Empty,
                        IsDeleted = j.IsDeleted,
                        Status = (int?)(OfferStatus)j.Status,
                        CreatedAt = j.CreatedAt,
                        CreatedBy = j.CreatedBy ?? Guid.Empty,
                        ModifyAt = j.ModifyAt,
                        ModifyBy = j.ModifyBy ?? Guid.Empty
                    })
                                    .FirstOrDefaultAsync(cancellationToken);

            if (tags == null)
                throw new KeyNotFoundException($"Offers with Id {request.Id} not found");

            return tags;
        }
    }

    #endregion
    #region Delete Offers Handler
    public class DeleteOffersCommandHandler : IRequestHandler<DeleteOffersCommand>
    {
        private readonly IAppDbContext _context;

        public DeleteOffersCommandHandler(IAppDbContext context)
        {
            _context = context;
        }

        public async Task<Unit> Handle(DeleteOffersCommand request, CancellationToken cancellationToken)
        {
            // Get IST timezone safely
            var istZone = TimeZoneInfo.FindSystemTimeZoneById("India Standard Time");

            // Fetch the job
            var offers = await _context.Offers.FindAsync(new object[] { request.Id,request.compId }, cancellationToken);
            if (offers == null)
                throw new KeyNotFoundException($"offers with Id {request.Id} not found");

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
    public class UpdateOffersCommandHandler : IRequestHandler<UpdateOffersCommand>
    {
        private readonly IAppDbContext _context;

        public UpdateOffersCommandHandler(IAppDbContext context)
        {
            _context = context;
        }

        public async Task<Unit> Handle(UpdateOffersCommand request, CancellationToken cancellationToken)
        {
            var istZone = TimeZoneInfo.FindSystemTimeZoneById("India Standard Time");
            var offers = await _context.Offers.FindAsync(new object[] { request.Id,request.compId }, cancellationToken);
            if (offers == null)
                throw new KeyNotFoundException($"offers with Id {request.Id} not found");

            // Update business fields
            offers.ProposedCTC = request.ProposedCTC;
            offers.JoiningDate = TimeZoneInfo.ConvertTimeFromUtc(Convert.ToDateTime(request.JoiningDate), istZone);
            offers.Status = (OfferStatus)request.Status;
            offers.CompanyId =request.compId ?? Guid.Empty; ;

            offers.IsDeleted = 0;
            // Update audit fields for modification
            offers.ModifyAt = TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, istZone);
            offers.ModifyBy = request.ModifyBy ?? Guid.Empty;

            await _context.SaveChangesAsync(cancellationToken);

            return Unit.Value;
        }
    }

    #endregion
}
