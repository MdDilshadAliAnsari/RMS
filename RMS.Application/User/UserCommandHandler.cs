using MediatR;
using RMS.Application.User;
using RMS.Domain.Entities;
using RMS.Domain; 
using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;
using RMS.Application.Common.Interfaces;
using FluentValidation;
using RMS.Application.Jobs;



#region Create User Handler
public class CreateUserCommandHandler : IRequestHandler<CreateUserCommand, Guid>
{

    private readonly IAppDbContext _context;
    public CreateUserCommandHandler(IAppDbContext context)
    {
        _context = context;
    }
    public async Task<Guid> Handle(CreateUserCommand cmd, CancellationToken ct)
    {
        if (await _context.Users.AnyAsync(j => j.Email == cmd.Email, ct))
        {
            throw new FluentValidation.ValidationException("Email already exists");

        }
       

        var istZone = TimeZoneInfo.FindSystemTimeZoneById("India Standard Time");
        var User = new User
        {
            Id          = Guid.NewGuid(), 
            Email       = cmd.Email,
            Username    = cmd.Username,
            Status      = cmd.Status,
            CompanyId   = cmd.compId,
            IsDeleted   = 0,
            CreatedAt = TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, istZone),
            CreatedBy = cmd.CreatedBy,
            ModifyAt = TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, istZone),
            ModifyBy = cmd.ModifyBy 
        };

        _context.Users.Add(User);
        await _context.SaveChangesAsync(ct);

        return (Guid)User.Id;
    }


}
#endregion
#region  Get All Jobs Handler
public class GetUserQueryHandler : IRequestHandler<GetAllUserQuery, List<RMS.Application.User.UserDto>>
{
    private readonly IAppDbContext _context;

    public GetUserQueryHandler(IAppDbContext context)
    {
        _context = context;
    }

    public async Task<List<RMS.Application.User.UserDto>> Handle(GetAllUserQuery request, CancellationToken cancellationToken)
    {
        return await _context.Users
            .AsNoTracking().Where(j=>j.CompanyId==request.compId)
               .Select(j => new RMS.Application.User.UserDto
               {
                   Id = j.Id,
                   Email = j.Email,
                   CompanyID = j.CompanyId ?? Guid.Empty,
                   Username = j.Username,
                   IsDeleted = j.IsDeleted, 
                   Status = j.Status,
                   CreatedAt = j.CreatedAt,
                   CreatedBy = j.CreatedBy ?? Guid.Empty,
                   ModifyAt = j.ModifyAt,
                   ModifyBy = j.ModifyBy ?? Guid.Empty
               })
            .ToListAsync(cancellationToken);
    }
}

#endregion
#region Get Single Job Handler
public class GetuserByIdQueryHandler : IRequestHandler<GetUserByIdQuery, RMS.Application.User.UserDto>
{
    private readonly IAppDbContext _context;

    public GetuserByIdQueryHandler(IAppDbContext context)
    {
        _context = context;
    }

    public async Task<RMS.Application.User.UserDto> Handle(GetUserByIdQuery request, CancellationToken cancellationToken)
    {
        var job = await _context.Users
            .AsNoTracking()
            .Where(j => j.Id == request.Id && j.CompanyId == request.compId)
                .Select(j => new RMS.Application.User.UserDto
                {
                    Id = j.Id,
                    Email = j.Email,
                    Username = j.Username,
                    CompanyID = j.CompanyId ?? Guid.Empty,
                    IsDeleted = j.IsDeleted,
                    Status = j.Status,
                    CreatedAt = j.CreatedAt,
                    CreatedBy = j.CreatedBy ?? Guid.Empty,
                    ModifyAt = j.ModifyAt,
                    ModifyBy = j.ModifyBy ?? Guid.Empty
                })
                                .FirstOrDefaultAsync(cancellationToken);

        if (job == null)
            throw new KeyNotFoundException($"User with Id {request.Id} not found");

        return job;
    }
}

#endregion
#region Delete Job Handler
public class DeleteuserCommandHandler : IRequestHandler<DeleteuserCommand>
{
    private readonly IAppDbContext _context;

    public DeleteuserCommandHandler(IAppDbContext context)
    {
        _context = context;
    }

    public async Task<Unit> Handle(DeleteuserCommand request, CancellationToken cancellationToken)
    {
        // Get IST timezone safely
        var istZone = TimeZoneInfo.FindSystemTimeZoneById("India Standard Time");

        // Fetch the job
        var usr = await _context.Users.FindAsync(new object[] { request.Id,request.compId }, cancellationToken);
        if (usr == null)
            throw new KeyNotFoundException($"User with Id {request.Id} not found");

        // Soft delete (flag only, don't remove)
        usr.IsDeleted = 1;
        usr.ModifyAt = TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, istZone);
        usr.ModifyBy = request.DoneBy;

        await _context.SaveChangesAsync(cancellationToken);

        return Unit.Value;
    }
}

#endregion
#region Update Job Handler
public class UpdateuserCommandHandler : IRequestHandler<UpdateuserCommand>
{
    private readonly IAppDbContext _context;

    public UpdateuserCommandHandler(IAppDbContext context)
    {
        _context = context;
    }

    public async Task<Unit> Handle(UpdateuserCommand request, CancellationToken cancellationToken)
    {
        var istZone = TimeZoneInfo.FindSystemTimeZoneById("India Standard Time");
        var job = await _context.Users.FindAsync(new object[] { request.Id, request.compId }, cancellationToken);
        if (job == null)
            throw new KeyNotFoundException($"User with Id {request.Id} not found");

        // Update business fields
        job.Username = request.UserName;
        job.Email = request.Email;
        job.Status = request.Status; 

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