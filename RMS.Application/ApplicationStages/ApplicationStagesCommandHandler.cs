using MediatR;
using Microsoft.EntityFrameworkCore;
using RMS.Application.Common.Interfaces;
using RMS.Domain;
using RMS.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RMS.Application.ApplicationStages
{
    #region Create Appstage Handler
    public class CreateAppstageCommandHandler : IRequestHandler<CreateAppstageCommand, Guid>
    {

        private readonly IAppDbContext _context;
        public CreateAppstageCommandHandler(IAppDbContext context)
        {
            _context = context;
        }
        public async Task<Guid> Handle(CreateAppstageCommand cmd, CancellationToken ct)
        { 
            var istZone = TimeZoneInfo.FindSystemTimeZoneById("India Standard Time");
            var app = new RMS.Domain.AppStage
            {
                Id              = Guid.NewGuid(),
                ApplicationId   = cmd.ApplicationId,
                StageType       = (StageType)cmd.StageType,
                ScheduledAt     = cmd.ScheduledAt,
                InterviewerId   = cmd.InterviewerId,
                Feedback        = cmd.Feedback,
                Outcome         = (StageOutcome)cmd.Outcome,
                IsDeleted       = 0,
                CompanyId       = cmd.compId,
                CreatedAt       = TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, istZone),
                CreatedBy       = cmd.CreatedBy,
                ModifyAt        = TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, istZone),
                ModifyBy        = cmd.ModifyBy
            };

            _context.ApplicationStages.Add(app);
            await _context.SaveChangesAsync(ct);

            return app.Id;
        }


    }
    #endregion
    #region  Get All Appstage Handler
    public class GetAppstageQueryHandler : IRequestHandler<GetAllAppstageQuery, List<ApplicationStagesDto>>
    {
        private readonly IAppDbContext _context;

        public GetAppstageQueryHandler(IAppDbContext context)
        {
            _context = context;
        }

        public async Task<List<ApplicationStagesDto>> Handle(GetAllAppstageQuery request, CancellationToken cancellationToken)
        {
            return await _context.ApplicationStages
                .AsNoTracking()
                   .Select(j => new ApplicationStagesDto
                   {
                       Id               = j.Id,
                       ApplicationId    = j.ApplicationId,
                       StageType        = (int?)(StageType)j.StageType,
                       ScheduledAt      = Convert.ToDateTime(j.ScheduledAt),
                       InterviewerId    = j.InterviewerId,
                       Feedback         = j.Feedback,
                       Outcome          = (int?)(StageOutcome)j.Outcome,
                       IsDeleted        = j.IsDeleted,
                       CreatedAt        = j.CreatedAt,
                       CreatedBy        = j.CreatedBy ?? Guid.Empty,
                       ModifyAt         = j.ModifyAt,
                       ModifyBy         = j.ModifyBy ?? Guid.Empty
                   }).Where(j=>j.CompanyID==request.compId)
                .ToListAsync(cancellationToken);
        }



    }

    #endregion
    #region Get Single Appstage Handler
    public class GetAppstageByIdQueryHandler : IRequestHandler<GetAppstageByIdQuery, ApplicationStagesDto>
    {
        private readonly IAppDbContext _context;

        public GetAppstageByIdQueryHandler(IAppDbContext context)
        {
            _context = context;
        }

        public async Task<ApplicationStagesDto> Handle(GetAppstageByIdQuery request, CancellationToken cancellationToken)
        {
            var istZone = TimeZoneInfo.FindSystemTimeZoneById("India Standard Time");
            var App = await _context.ApplicationStages
                .AsNoTracking()
                .Where(j => j.Id == request.Id && j.CompanyId == request.compId)
                    .Select(j => new ApplicationStagesDto
                    {
                        Id              = j.Id,
                        ApplicationId   = j.ApplicationId,
                        StageType       = (int?)(StageType)j.StageType,
                        ScheduledAt     = Convert.ToDateTime(j.ScheduledAt),   
                        InterviewerId   =  j.InterviewerId ?? Guid.Empty,
                        Feedback        = j.Feedback,
                        Outcome         = (int?)(StageOutcome)j.Outcome,
                        IsDeleted       = j.IsDeleted,
                        CreatedAt       = j.CreatedAt,
                        CreatedBy       = j.CreatedBy ?? Guid.Empty,
                        ModifyAt        = j.ModifyAt,
                        ModifyBy        = j.ModifyBy ?? Guid.Empty
                    }).FirstOrDefaultAsync(cancellationToken);





            if (App == null)
                throw new KeyNotFoundException($"ApplicationStages with Id {request.Id} not found");

            return App;
        }
    }

    #endregion
    #region Delete Appstage Handler
    public class DeleteAppstageCommandHandler : IRequestHandler<DeleteAppstageCommand>
    {
        private readonly IAppDbContext _context;

        public DeleteAppstageCommandHandler(IAppDbContext context)
        {
            _context = context;
        }

        public async Task<Unit> Handle(DeleteAppstageCommand request, CancellationToken cancellationToken)
        {
            // Get IST timezone safely
            var istZone = TimeZoneInfo.FindSystemTimeZoneById("India Standard Time");

            // Fetch the job
            var offers = await _context.ApplicationStages.FindAsync(new object[] { request.Id, request.compId }, cancellationToken);
            if (offers == null)
                throw new KeyNotFoundException($"Applicationstages with Id {request.Id} not found");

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
    public class UpdateAppstageCommandHandler : IRequestHandler<UpdAppstageCommand>
    {
        private readonly IAppDbContext _context;

        public UpdateAppstageCommandHandler(IAppDbContext context)
        {
            _context = context;
        }

        public async Task<Unit> Handle(UpdAppstageCommand request, CancellationToken cancellationToken)
        {
            var istZone = TimeZoneInfo.FindSystemTimeZoneById("India Standard Time");
            var app = await _context.ApplicationStages.FindAsync(new object[] { request.Id, request.compId }, cancellationToken);
            if (app == null)
                throw new KeyNotFoundException($"Applicationstage with Id {request.Id} not found");

            app.ApplicationId   = request.ApplicationId;
            app.StageType       = (StageType)request.StageType;
            app.ScheduledAt     = Convert.ToDateTime(request.ScheduledAt);
            app.InterviewerId   = request.InterviewerId;
            app.Feedback        = request.Feedback;
            app.Outcome         = (StageOutcome)request.Outcome;
            // Update audit fields for modification
            app.ModifyAt        = TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, istZone);
            app.ModifyBy        = request.ModifyBy;
            app.CompanyId       = request.compId;

            await _context.SaveChangesAsync(cancellationToken);

            return Unit.Value;
        }
    }

    #endregion
}
