using MediatR;
using Microsoft.EntityFrameworkCore;
using RMS.Application.Candidates;
using RMS.Application.Common.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory.Database;

namespace RMS.Application.CandidateTags
{
    #region Create CandidateTags Handler
    public class CreateCandidateTagsCommandHandler : IRequestHandler<CreateCandidateTagsCommand, Guid>
    {

        private readonly IAppDbContext _context;
        public CreateCandidateTagsCommandHandler(IAppDbContext context)
        {
            _context = context;
        }
        public async Task<Guid> Handle(CreateCandidateTagsCommand cmd, CancellationToken ct)
        {
            var istZone = TimeZoneInfo.FindSystemTimeZoneById("India Standard Time");
            var Candidatetag= new RMS.Domain.CandidateTag
            {
                Id          = Guid.NewGuid(),
                CandidateId = cmd.candidateid, 
                TagId       = cmd.TagId??Guid.Empty,
                IsDeleted    = 0,
                CompanyId   = cmd.compId,
                CreatedAt   = TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, istZone),
                CreatedBy   = cmd.CreatedBy,
                ModifyAt    = TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, istZone),
                ModifyBy    = cmd.ModifyBy
            };

            _context.CandidateTags.Add(Candidatetag);
            await _context.SaveChangesAsync(ct);

            return Candidatetag.CandidateId;
        }


    }
    #endregion
    #region  Get All CandidateTags Handler
    public class GetCandidateTagsQueryHandler : IRequestHandler<GetAllCandidateTagsQuery, List<CandidateTagsDto>>
    {
        private readonly IAppDbContext _context;

        public GetCandidateTagsQueryHandler(IAppDbContext context)
        {
            _context = context;
        }

        public async Task<List<CandidateTagsDto>> Handle(GetAllCandidateTagsQuery request, CancellationToken cancellationToken)
        {
            return await _context.CandidateTags
                .AsNoTracking().Where(j=>j.CompanyId==request.compId)
                   .Select(j => new CandidateTagsDto
                   {
                       Id               = j.Id,
                       candidateid      = j.CandidateId,
                       TagId            = j.TagId,
                       CompanyID        = j.CompanyId ?? Guid.Empty,
                       IsDeleted        = j.IsDeleted,
                       CreatedAt        = Convert.ToDateTime(j.CreatedAt),
                       CreatedBy        = j.CreatedBy ?? Guid.Empty,
                       ModifyAt         = Convert.ToDateTime(j.ModifyAt),
                       ModifyBy         = j.ModifyBy ?? Guid.Empty

                   }).ToListAsync(cancellationToken);
        }



    }





    #endregion
    #region Get Single CandidateTags Handler
    public class GetCandidateTagsByIdQueryHandler : IRequestHandler<GetCandidateTagsByIdQuery, CandidateTagsDto>
    {
        private readonly IAppDbContext _context;

        public GetCandidateTagsByIdQueryHandler(IAppDbContext context)
        {
            _context = context;
        }

        public async Task<CandidateTagsDto> Handle(GetCandidateTagsByIdQuery request, CancellationToken cancellationToken)
        {
            var istZone = TimeZoneInfo.FindSystemTimeZoneById("India Standard Time");
            var tags = await _context.CandidateTags
                .AsNoTracking()
                .Where(j => j.Id == request.id && j.CompanyId == request.compId)
                    .Select(j => new CandidateTagsDto
                    {
                        Id           = j.Id,
                        candidateid = j.CandidateId,
                        TagId       = j.TagId,
                        CompanyID   = j.CompanyId ?? Guid.Empty,
                        IsDeleted   = j.IsDeleted,
                        CreatedAt   = Convert.ToDateTime(j.CreatedAt),
                        CreatedBy   = j.CreatedBy ?? Guid.Empty,
                        ModifyAt    = Convert.ToDateTime(j.ModifyAt),
                        ModifyBy    = j.ModifyBy ?? Guid.Empty
                    }).FirstOrDefaultAsync(cancellationToken);
             


            if (tags == null)
                throw new KeyNotFoundException($"CandidatesTag with Id {request.id} not found");

            return tags;
        }
    }

    #endregion
    #region Delete CandidateTags Handler
    public class DeleteCandidateTagsCommandHandler : IRequestHandler<DeleteCandidateTagsCommand>
    {
        private readonly IAppDbContext _context;

        public DeleteCandidateTagsCommandHandler(IAppDbContext context)
        {
            _context = context;
        }

        public async Task<Unit> Handle(DeleteCandidateTagsCommand request, CancellationToken cancellationToken)
        {
            // Get IST timezone safely
            var istZone = TimeZoneInfo.FindSystemTimeZoneById("India Standard Time");

            // Fetch the job

            var tags = await _context.CandidateTags.FindAsync(new object[] {  request.CandidateId, request.TagId,request.compId}, cancellationToken);
             

            if (tags == null)
                throw new KeyNotFoundException($"CandidateTags with Id {request.id} not found");

            // Soft delete (flag only, don't remove)
            tags.IsDeleted = 1;
            tags.ModifyAt = TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, istZone);
            tags.ModifyBy = request.DoneBy;

            await _context.SaveChangesAsync(cancellationToken);

            return Unit.Value;
        }
    }

    #endregion
    #region Update CandidateTags Handler
    public class UpdateCandidateTagsCommandHandler : IRequestHandler<UpdCandidateTagsCommand>
    {
        private readonly IAppDbContext _context;

        public UpdateCandidateTagsCommandHandler(IAppDbContext context)
        {
            _context = context;
        }

        public async Task<Unit> Handle(UpdCandidateTagsCommand request, CancellationToken cancellationToken)
        {
            var istZone = TimeZoneInfo.FindSystemTimeZoneById("India Standard Time");
            var app = await _context.CandidateTags.FindAsync(new object[] { request.candidateid, request.TagId,request.compId }, cancellationToken);
            if (app == null)
                throw new KeyNotFoundException($"CandidateTags with Id {request.id} not found");

            app.IsDeleted = 0;
             app.TagId = request.TagId??Guid.Empty; 
            // Update audit fields for modification
            app.ModifyAt = TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, istZone);
            app.ModifyBy = request.ModifyBy;

            await _context.SaveChangesAsync(cancellationToken);

            return Unit.Value;
        }
    }

    #endregion
}
