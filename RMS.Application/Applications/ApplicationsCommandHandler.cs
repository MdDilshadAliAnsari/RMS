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

namespace RMS.Application.Applications
{
    #region Create App Handler
    public class CreateApplicationsCommandHandler : IRequestHandler<CreateApplicationsCommand, Guid>
    {

        private readonly IAppDbContext _context;
        public CreateApplicationsCommandHandler(IAppDbContext context)
        {
            _context = context;
        }
        public async Task<Guid> Handle(CreateApplicationsCommand cmd, CancellationToken ct)
        {
    
            var istZone = TimeZoneInfo.FindSystemTimeZoneById("India Standard Time");
            var app = new App
            {
                Id              = Guid.NewGuid(),
                JobId           = cmd.JobId,
                CandidateId     = cmd.CandidateId,
                CurrentStage    = StageType.Applied,
                AppliedOn       = TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, istZone),
                Source          = cmd.Source ?? "NA",
                Score           = cmd.Score ?? 0,
                Status          = ApplicationStatus.Active,
                IsDeleted       = 0,
                CreatedAt       = TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, istZone),
                CreatedBy       = cmd.CreatedBy,
                ModifyAt        = TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, istZone),
                ModifyBy        = cmd.ModifyBy,
                CompanyId       = cmd.compId
            };

            _context.Applications.Add(app);
            await _context.SaveChangesAsync(ct);

            //////return app.Id;
            //var istZone = TimeZoneInfo.FindSystemTimeZoneById("India Standard Time");

            //var app = new RMS.Domain.App
            //{
            //    Id              = Guid.NewGuid(),
            //    JobId = cmd.JobId,
            //    CandidateId = cmd.CandidateId,
            //    CurrentStage = cmd.CurrentStage.HasValue
            //                   ? (StageType)cmd.CurrentStage.Value
            //                   : 0,
            //    AppliedOn = TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, istZone),
            //    Source = string.IsNullOrEmpty(cmd.Source) ? "NA" : cmd.Source,
            //    Score = cmd.Score ?? 0,
            //    Status = cmd.Status.HasValue
            //                   ? (ApplicationStatus)cmd.Status.Value
            //                   : 0,
            //    CreatedAt = TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, istZone),
            //    CreatedBy = cmd.CreatedBy,
            //    ModifyAt = TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, istZone),
            //    ModifyBy = cmd.ModifyBy
            //};

            //_context.Applications.Add(app);
            //await _context.SaveChangesAsync(ct);

          return app.Id;
        }


    }
    #endregion
    #region  Get All Offers Handler
    public class GetApplicationsQueryHandler : IRequestHandler<GetAllApplicationsQuery, List<ApplicationsDto>>
    {
        private readonly IAppDbContext _context;

        public GetApplicationsQueryHandler(IAppDbContext context)
        {
            _context = context;
        }

        public async Task<List<RMS.Application.Applications.ApplicationsDto>> Handle(GetAllApplicationsQuery request, CancellationToken cancellationToken)
        {
            return await _context.Applications
                .AsNoTracking().Where(j => j.CompanyId == request.CompId)
                   .Select(j => new RMS.Application.Applications.ApplicationsDto
                   { 
                       Id               = j.Id,
                       JobId            = j.JobId,
                       CandidateId      = j.CandidateId,
                       CurrentStage     = (int?)(StageType)j.CurrentStage,
                       AppliedOn        = j.AppliedOn,
                       Source           = j.Source,
                       Score            = j.Score ,
                       Status           = (int?)(ApplicationStatus)j.Status,
                       IsDeleted        = j.IsDeleted,
                       CreatedAt        = j.CreatedAt,
                       CreatedBy        = j.CreatedBy ?? Guid.Empty,
                       ModifyAt         = j.ModifyAt,
                       ModifyBy         = j.ModifyBy ?? Guid.Empty,
                       CompanyID        = j.CompanyId ?? Guid.Empty
                   })
                .ToListAsync(cancellationToken);
        } 
    }

    #endregion
    #region Get Single Offers Handler 
    public class GetApplicationsByIdQueryHandler : IRequestHandler<GetApplicationsByIdQuery, RMS.Application.Applications.ApplicationsDto>
    {
        private readonly IAppDbContext _context;

        public GetApplicationsByIdQueryHandler(IAppDbContext context)
        {
            _context = context;
        }

        public async Task<RMS.Application.Applications.ApplicationsDto> Handle(GetApplicationsByIdQuery request, CancellationToken cancellationToken)
        {
            var App = await _context.Applications
                .AsNoTracking()
                .Where(j => j.Id == request.Id && j.CompanyId == request.CompId)
                    .Select(j => new RMS.Application.Applications.ApplicationsDto
                    {
                        Id = j.Id,
                        JobId = j.JobId,
                        CandidateId = j.CandidateId,
                        CurrentStage = (int?)(StageType)j.CurrentStage,
                        AppliedOn = j.AppliedOn,
                        Source = j.Source,
                        Score = j.Score,
                        Status = (int?)(ApplicationStatus)j.Status,
                        IsDeleted = j.IsDeleted,
                        CreatedAt = j.CreatedAt,
                        CreatedBy = j.CreatedBy ?? Guid.Empty,
                        ModifyAt = j.ModifyAt,
                        ModifyBy = j.ModifyBy ?? Guid.Empty
                    }) .FirstOrDefaultAsync(cancellationToken);

 



            if (App == null)
                throw new KeyNotFoundException($"Applications with Id {request.Id} not found");

            return App;
        }
    }

    #endregion
    #region Delete Offers Handler
    public class DeleteApplicationsCommandHandler : IRequestHandler<DeleteApplicationsCommand>
    {
        private readonly IAppDbContext _context;

        public DeleteApplicationsCommandHandler(IAppDbContext context)
        {
            _context = context;
        }

        public async Task<Unit> Handle(DeleteApplicationsCommand request, CancellationToken cancellationToken)
        {
            // Get IST timezone safely
            var istZone = TimeZoneInfo.FindSystemTimeZoneById("India Standard Time");

            // Fetch the job
            var offers = await _context.Applications.FindAsync(new object[] { request.Id ,request.CompId}, cancellationToken);
            if (offers == null)
                throw new KeyNotFoundException($"Applications with Id {request.Id} not found");

            // Soft delete (flag only, don't remove)
            offers.CompanyId = request.CompId;
            offers.IsDeleted = 1;
            offers.ModifyAt = TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, istZone);
            offers.ModifyBy = request.DoneBy;

            await _context.SaveChangesAsync(cancellationToken);

            return Unit.Value;
        }
    }

    #endregion
    #region Update Offers Handler
    public class UpdateAppCommandHandler : IRequestHandler<UpdApplicationCommand>
    {
        private readonly IAppDbContext _context;

        public UpdateAppCommandHandler(IAppDbContext context)
        {
            _context = context;
        }

        public async Task<Unit> Handle(UpdApplicationCommand request, CancellationToken cancellationToken)
        {
            var istZone = TimeZoneInfo.FindSystemTimeZoneById("India Standard Time");
            var app = await _context.Applications.FindAsync(new object[] { request.Id,request.CompId }, cancellationToken);
            if (app == null)
                throw new KeyNotFoundException($"Applications with Id {request.Id} not found");


            app.JobId           = request.JobId;
            app.CandidateId     = request.CandidateId;
            app.CurrentStage    = (StageType)request.CurrentStage;
            app.AppliedOn       = request.AppliedOn;
            app.Source          = request.Source;
            app.CompanyId       = request.CompId;
            app.Score           = request.Score ?? 0;
            app.Status          = (ApplicationStatus)request.Status; 

            // Update audit fields for modification
            app.ModifyAt        = TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, istZone);
            app.ModifyBy        = request.ModifyBy;

            await _context.SaveChangesAsync(cancellationToken);

            return Unit.Value;
        }
    }

    #endregion
}
