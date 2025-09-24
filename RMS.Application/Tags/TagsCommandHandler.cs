using MediatR;
using Microsoft.EntityFrameworkCore;
using RMS.Application.Common.Interfaces;
using RMS.Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RMS.Application.Tags
{
    #region Create User Handler
    public class CreateTagsCommandHandler : IRequestHandler<CreateTagsCommand, Guid>
    {

        private readonly IAppDbContext _context;
        public CreateTagsCommandHandler(IAppDbContext context)
        {
            _context = context;
        }
        public async Task<Guid> Handle(CreateTagsCommand cmd, CancellationToken ct)
        {
            if (await _context.Tags.AnyAsync(j => j.Name == cmd.Name, ct))
            {
                throw new FluentValidation.ValidationException("Name already exists");
            }
            var istZone = TimeZoneInfo.FindSystemTimeZoneById("India Standard Time");
            var tag = new Tag
            {
                Id              = Guid.NewGuid(),
                Name            = cmd.Name,    
                IsDeleted       = 0,
                CompanyId       = cmd.compId,
                CreatedAt       = TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, istZone),
                CreatedBy       = cmd.CreatedBy,
                ModifyAt        = TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, istZone),
                ModifyBy        = cmd.ModifyBy
            };

            _context.Tags.Add(tag);
            await _context.SaveChangesAsync(ct);

            return (Guid)tag.Id;
        }


    }
    #endregion
    #region  Get All Jobs Handler
    public class GetTagsQueryHandler : IRequestHandler<GetAllTagsQuery, List<RMS.Application.Tags.TagsDto>>
    {
        private readonly IAppDbContext _context;

        public GetTagsQueryHandler(IAppDbContext context)
        {
            _context = context;
        }

        public async Task<List<RMS.Application.Tags.TagsDto>> Handle(GetAllTagsQuery request, CancellationToken cancellationToken)
        {
            return await _context.Tags
                .AsNoTracking().Where(j=>j.CompanyId==request.compId)
                   .Select(j => new RMS.Application.Tags.TagsDto
                   {
                       Id = j.Id,
                       Name = j.Name,
                       CompanyID = j.CompanyId ?? Guid.Empty,
                       IsDeleted = j.IsDeleted, 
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
    public class GetTagsByIdQueryHandler : IRequestHandler<GetTagsByIdQuery, RMS.Application.Tags.TagsDto>
    {
        private readonly IAppDbContext _context;

        public GetTagsByIdQueryHandler(IAppDbContext context)
        {
            _context = context;
        }

        public async Task<RMS.Application.Tags.TagsDto> Handle(GetTagsByIdQuery request, CancellationToken cancellationToken)
        {
            var tags = await _context.Tags
                .AsNoTracking()
                .Where(j => j.Id == request.Id && j.CompanyId == request.compId)
                    .Select(j => new RMS.Application.Tags.TagsDto
                    {
                        Id = j.Id,
                        Name = j.Name, 
                        IsDeleted = j.IsDeleted,
                        CompanyID = j.CompanyId ?? Guid.Empty,
                        CreatedAt = j.CreatedAt,
                        CreatedBy = j.CreatedBy ?? Guid.Empty,
                        ModifyAt = j.ModifyAt,
                        ModifyBy = j.ModifyBy ?? Guid.Empty
                    })
                                    .FirstOrDefaultAsync(cancellationToken);

            if (tags == null)
                throw new KeyNotFoundException($"tags with Id {request.Id} not found");

            return tags;
        }
    }

    #endregion
    #region Delete Job Handler
    public class DeleteTagsCommandHandler : IRequestHandler<DeleteTagsCommand>
    {
        private readonly IAppDbContext _context;

        public DeleteTagsCommandHandler(IAppDbContext context)
        {
            _context = context;
        }

        public async Task<Unit> Handle(DeleteTagsCommand request, CancellationToken cancellationToken)
        {
            // Get IST timezone safely
            var istZone = TimeZoneInfo.FindSystemTimeZoneById("India Standard Time");

            // Fetch the job
            var tags = await _context.Tags.FindAsync(new object[] { request.Id,request.compId }, cancellationToken);
            if (tags == null)
                throw new KeyNotFoundException($"Tags with Id {request.Id} not found");

            // Soft delete (flag only, don't remove)
            tags.IsDeleted = 1;
            tags.ModifyAt = TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, istZone);
            tags.ModifyBy = request.DoneBy;

            await _context.SaveChangesAsync(cancellationToken);

            return Unit.Value;
        }
    }

    #endregion
    #region Update Job Handler
    public class UpdateTagsCommandHandler : IRequestHandler<UpdateTagsCommand>
    {
        private readonly IAppDbContext _context;

        public UpdateTagsCommandHandler(IAppDbContext context)
        {
            _context = context;
        }

        public async Task<Unit> Handle(UpdateTagsCommand request, CancellationToken cancellationToken)
        {
            var istZone = TimeZoneInfo.FindSystemTimeZoneById("India Standard Time");
            var tags = await _context.Tags.FindAsync(new object[] { request.Id,request.compId }, cancellationToken);
            if (tags == null)
                throw new KeyNotFoundException($"Tags with Id {request.Id} not found");

            // Update business fields
            tags.Name = request.Name;
            // ✅ Keep CreatedAt/CreatedBy as they are (don’t overwrite on update)
            // job.CreatedAt = job.CreatedAt;
            // job.CreatedBy = job.CreatedBy;

            // Update audit fields for modification
            tags.ModifyAt = TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, istZone);
            tags.ModifyBy = request.ModifyBy ?? Guid.Empty;

            await _context.SaveChangesAsync(cancellationToken);

            return Unit.Value;
        }
    }

    #endregion
}
