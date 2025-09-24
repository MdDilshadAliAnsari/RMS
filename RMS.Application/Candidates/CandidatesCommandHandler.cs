using MediatR;
using Microsoft.EntityFrameworkCore;
using RMS.Application.AuditLogs;
using RMS.Application.Common.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Text;
using System.Threading.Tasks;

namespace RMS.Application.Candidates
{
    #region Create Candidates Handler
    public class CreateCandidatesCommandHandler : IRequestHandler<CreateCandidatesCommand, Guid>
    {

        private readonly IAppDbContext _context;
        public CreateCandidatesCommandHandler(IAppDbContext context)
        {
            _context = context;
        }
        public async Task<Guid> Handle(CreateCandidatesCommand cmd, CancellationToken ct)
        {
            var istZone = TimeZoneInfo.FindSystemTimeZoneById("India Standard Time");
            var Candidate = new RMS.Domain.Candidate
            {
                Id              = Guid.NewGuid(),
                Name            = cmd.Name,
                Email           = cmd.Email,
                Phone           = cmd.Phone,
                Skills          = cmd.Skills,
                ExperienceYears = (int)cmd.ExperienceYears,
                CurrentCTC      = (decimal)cmd.CurrentCTC,
                ExpectedCTC     = (decimal)cmd.ExpectedCTC,
                ResumeUrl       = cmd.ResumeUrl,
                IsDeleted       = 0,
                CompanyId       = cmd.compId,
                CreatedAt       = TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, istZone),
                CreatedBy       = cmd.CreatedBy,
                ModifyAt        = TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, istZone),
                ModifyBy        = cmd.ModifyBy
            };

            _context.Candidates.Add(Candidate);
            await _context.SaveChangesAsync(ct);

            return Candidate.Id;
        }


    }
    #endregion
    #region  Get All Candidates Handler
    public class GetCandidatesQueryHandler : IRequestHandler<GetAllCandidatesQuery, List<CandidatesDto>>
    {
        private readonly IAppDbContext _context;

        public GetCandidatesQueryHandler(IAppDbContext context)
        {
            _context = context;
        }

        public async Task<List<CandidatesDto>> Handle(GetAllCandidatesQuery request, CancellationToken cancellationToken)
        {
            return await _context.Candidates
                .AsNoTracking().Where(j=>j.CompanyId== request.compId)
                   .Select(j => new CandidatesDto
                   {
                       Id                   = j.Id, 
                       Name                 = j.Name,
                       Email                = j.Email,
                       Phone                = j.Phone,
                       Skills               = j.Skills,
                       ExperienceYears      = j.ExperienceYears,
                       CurrentCTC           = j.CurrentCTC,
                       ExpectedCTC          = j.ExpectedCTC,
                       ResumeUrl            = j.ResumeUrl,
                       IsDeleted            = j.IsDeleted,
                       CreatedAt            = Convert.ToDateTime(j.CreatedAt),
                       CreatedBy            = j.CreatedBy??Guid.Empty,
                       ModifyAt             = Convert.ToDateTime(j.ModifyAt),
                       ModifyBy             = j.ModifyBy ?? Guid.Empty

                   }).ToListAsync(cancellationToken);
        }



    }





    #endregion
    #region Get Single Candidates Handler
    public class GetCandidatesByIdQueryHandler : IRequestHandler<GetCandidatesByIdQuery, CandidatesDto>
    {
        private readonly IAppDbContext _context;

        public GetCandidatesByIdQueryHandler(IAppDbContext context)
        {
            _context = context;
        }

        public async Task<CandidatesDto> Handle(GetCandidatesByIdQuery request, CancellationToken cancellationToken)
        {
            var istZone = TimeZoneInfo.FindSystemTimeZoneById("India Standard Time");
            var logs = await _context.Candidates
                .AsNoTracking()
                .Where(j => j.Id == request.Id && j.CompanyId == request.compId)
                    .Select(j => new CandidatesDto
                    {

                        Id = j.Id,
                        Name = j.Name,
                        Email = j.Email,
                        Phone = j.Phone,
                        Skills = j.Skills,
                        ExperienceYears = j.ExperienceYears,
                        CurrentCTC = j.CurrentCTC,
                        ExpectedCTC = j.ExpectedCTC,
                        ResumeUrl = j.ResumeUrl,
                        IsDeleted = j.IsDeleted,
                        CreatedAt = Convert.ToDateTime(j.CreatedAt),
                        CreatedBy = j.CreatedBy ?? Guid.Empty,
                        ModifyAt = Convert.ToDateTime(j.ModifyAt),
                        ModifyBy = j.ModifyBy ?? Guid.Empty
                    }).FirstOrDefaultAsync(cancellationToken);





            if (logs == null)
                throw new KeyNotFoundException($"Candidates with Id {request.Id} not found");

            return logs;
        }
    }

    #endregion
    #region Delete Candidates Handler
    public class DeleteCandidatesCommandHandler : IRequestHandler<DeleteCandidatesCommand>
    {
        private readonly IAppDbContext _context;

        public DeleteCandidatesCommandHandler(IAppDbContext context)
        {
            _context = context;
        }

        public async Task<Unit> Handle(DeleteCandidatesCommand request, CancellationToken cancellationToken)
        {
            // Get IST timezone safely
            var istZone = TimeZoneInfo.FindSystemTimeZoneById("India Standard Time");

            // Fetch the job
            var offers = await _context.Candidates.FindAsync(new object[] { request.Id ,request.compId }, cancellationToken);
            if (offers == null)
                throw new KeyNotFoundException($"Candidates with Id {request.Id} not found");

            // Soft delete (flag only, don't remove)
            offers.IsDeleted = 1;
            offers.ModifyAt = TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, istZone);
            offers.ModifyBy = request.DoneBy;

            await _context.SaveChangesAsync(cancellationToken);

            return Unit.Value;
        }
    }

    #endregion
    #region Update Candidates Handler
    public class UpdateCandidatesCommandHandler : IRequestHandler<UpdCandidatesCommand>
    {
        private readonly IAppDbContext _context;

        public UpdateCandidatesCommandHandler(IAppDbContext context)
        {
            _context = context;
        }

        public async Task<Unit> Handle(UpdCandidatesCommand request, CancellationToken cancellationToken)
        {
            var istZone = TimeZoneInfo.FindSystemTimeZoneById("India Standard Time");
            var app = await _context.Candidates.FindAsync(new object[] { request.Id, request.compId }, cancellationToken);
            if (app == null)
                throw new KeyNotFoundException($"Candidates with Id {request.Id} not found");

            app.Name            = request.Name;
            app.Email           = request.Email;
            app.Phone           = request.Phone;
            app.Skills          = request.Skills;
            app.ExperienceYears = (int)request.ExperienceYears;
            app.CurrentCTC      = (decimal)request.CurrentCTC;
            app.ExpectedCTC     = (decimal)request.ExpectedCTC;
            app.ResumeUrl       = request.ResumeUrl;
            app.CompanyId       = request.compId;

            // Update audit fields for modification
            app.ModifyAt = TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, istZone);
            app.ModifyBy = request.ModifyBy;

            await _context.SaveChangesAsync(cancellationToken);

            return Unit.Value;
        }
    }

    #endregion
}
