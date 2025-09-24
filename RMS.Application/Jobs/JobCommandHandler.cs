using MediatR;
using RMS.Application.Jobs;
using RMS.Domain.Entities;
using RMS.Domain; 
using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;
using RMS.Application.Common.Interfaces;
using FluentValidation;


#region Create Job Handler
public class CreateJobCommandHandler : IRequestHandler<CreateJobCommand, Guid>
{

    private readonly IAppDbContext _context;
    public CreateJobCommandHandler(IAppDbContext context)
    {
        _context = context;
    }
    public async Task<Guid> Handle(CreateJobCommand cmd, CancellationToken ct)
    {
        if (await _context.Jobs.AnyAsync(j => j.Code == cmd.Code, ct))
            throw new FluentValidation.ValidationException("Job code already exists");

        var istZone = TimeZoneInfo.FindSystemTimeZoneById("India Standard Time");
        var job = new Job
        {
            Id              = Guid.NewGuid(),
            Code            = cmd.Code,
            Title           = cmd.Title,
            Dept            = cmd.Dept,
            Location        = cmd.Location,
            Description     = cmd.Description,
            MinExp          = cmd.MinExp,
            MaxExp          = cmd.MaxExp,
            SalaryRange     = cmd.SalaryRange,
            Status          = JobStatus.Open,
            CreatedAt       = TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, istZone),
            CreatedBy       = cmd.CreatedBy,
            ModifyAt        = TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, istZone),
            ModifyBy        = cmd.ModifyBy,
            IsDeleted       = 0,
            CompanyId       = cmd.compId
        };

        _context.Jobs.Add(job);
        await _context.SaveChangesAsync(ct);

        return job.Id;
    }


}
#endregion
#region  Get All Jobs Handler
public class GetJobsQueryHandler : IRequestHandler<GetAllJobsQuery, List<jobDto>>
{
    private readonly IAppDbContext _context;

    public GetJobsQueryHandler(IAppDbContext context)
    {
        _context = context;
    }

    public async Task<List<jobDto>> Handle(GetAllJobsQuery request, CancellationToken cancellationToken)
    {
        return await _context.Jobs
            .AsNoTracking().Where(j=>j.CompanyId==request.compId)
               .Select(j => new jobDto
               {
                   Id = j.Id,
                   Code = j.Code,
                   Title = j.Title,
                   Dept = j.Dept,
                   Location = j.Location,
                   Description = j.Description,
                   MinExp = j.MinExp ?? 0,
                   MaxExp = j.MaxExp ?? 0,
                   SalaryRange = j.SalaryRange,
                   Status = j.Status,
                   CreatedAt = j.CreatedAt,
                   CreatedBy = j.CreatedBy ?? Guid.Empty,
                   ModifyAt = j.ModifyAt,
                   ModifyBy = j.ModifyBy ?? Guid.Empty,
                   CompanyID = j.CompanyId ?? Guid.Empty,
               })
            .ToListAsync(cancellationToken);
    }
}

#endregion
#region Get Single Job Handler
public class GetJobByIdQueryHandler : IRequestHandler<GetJobByIdQuery, jobDto>
{
    private readonly IAppDbContext _context;

    public GetJobByIdQueryHandler(IAppDbContext context)
    {
        _context = context;
    }

    public async Task<jobDto> Handle(GetJobByIdQuery request, CancellationToken cancellationToken)
    {
        var job = await _context.Jobs
            .AsNoTracking()
            .Where(j => j.Id == request.Id && j.CompanyId == request.compId)
                .Select(j => new jobDto
                {
                    Id = j.Id,
                    Code = j.Code,
                    Title = j.Title,
                    Dept = j.Dept,
                    Location = j.Location,
                    Description = j.Description,
                    MinExp = j.MinExp ?? 0,
                    MaxExp = j.MaxExp ?? 0,
                    SalaryRange = j.SalaryRange,
                    Status = j.Status,
                    CreatedAt = j.CreatedAt,
                    CreatedBy = j.CreatedBy ?? Guid.Empty,
                    ModifyAt = j.ModifyAt,
                    ModifyBy = j.ModifyBy ?? Guid.Empty,
                    CompanyID = j.CompanyId??Guid.Empty
                })
                                .FirstOrDefaultAsync(cancellationToken);

        if (job == null)
            throw new KeyNotFoundException($"Job with Id {request.Id} not found");

        return job;
    }
}

#endregion
#region Delete Job Handler
public class DeleteJobCommandHandler : IRequestHandler<DeleteJobCommand>
{
    private readonly IAppDbContext _context;

    public DeleteJobCommandHandler(IAppDbContext context)
    {
        _context = context;
    }

    public async Task<Unit> Handle(DeleteJobCommand request, CancellationToken cancellationToken)
    {
        // Get IST timezone safely
        var istZone = TimeZoneInfo.FindSystemTimeZoneById("India Standard Time");

        // Fetch the job
        var job = await _context.Jobs.FindAsync(new object[] { request.Id ,request.compId}, cancellationToken);
        if (job == null)
            throw new KeyNotFoundException($"Job with Id {request.Id} not found");

        // Soft delete (flag only, don't remove)
        job.IsDeleted = 1;
        job.ModifyAt = TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, istZone);
        job.ModifyBy = request.DoneBy; 
        
        await _context.SaveChangesAsync(cancellationToken);

        return Unit.Value;
    }
}

#endregion
#region Update Job Handler
public class UpdateJobCommandHandler : IRequestHandler<UpdateJobCommand>
{
    private readonly IAppDbContext _context;

    public UpdateJobCommandHandler(IAppDbContext context)
    {
        _context = context;
    }

    public async Task<Unit> Handle(UpdateJobCommand request, CancellationToken cancellationToken)
    {
        var istZone = TimeZoneInfo.FindSystemTimeZoneById("India Standard Time");
        var job = await _context.Jobs.FindAsync(new object[] { request.Id ,request.compId}, cancellationToken);
        if (job == null)
            throw new KeyNotFoundException($"Job with Id {request.Id} not found");

        // Update business fields
        job.Code = request.Code;
        job.Title = request.Title;
        job.Dept = request.Dept;
        job.Location = request.Location;
        job.Description = request.Description;
        job.MinExp = request.MinExp;
        job.MaxExp = request.MaxExp;
        job.SalaryRange = request.SalaryRange;
        job.Status = (JobStatus)(request.Status ?? 0);
        job.CompanyId = request.compId;
        // ✅ Keep CreatedAt/CreatedBy as they are (don’t overwrite on update)
        // job.CreatedAt = job.CreatedAt;
        // job.CreatedBy = job.CreatedBy;

        // Update audit fields for modification
        job.ModifyAt = TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, istZone);
        job.ModifyBy = request.ModifyBy ?? Guid.Empty;
        

        await _context.SaveChangesAsync(cancellationToken);

        return Unit.Value;
    }
}

#endregion
