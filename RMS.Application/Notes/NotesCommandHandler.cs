using MediatR;
using RMS.Application.Common.Interfaces;
using RMS.Domain.Entities;
using RMS.Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using RMS.Application.Notes;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using static System.Net.Mime.MediaTypeNames;

namespace RMS.Application.Notes
{
    #region Create Notes Handler
    public class CreateNotesCommandHandler : IRequestHandler<CreateNotesCommand, Guid>
    {

        private readonly IAppDbContext _context;
        public CreateNotesCommandHandler(IAppDbContext context)
        {
            _context = context;
        }
        public async Task<Guid> Handle(CreateNotesCommand cmd, CancellationToken ct)
        {
            if (await _context.Notes.AnyAsync(j => j.Id == cmd.Id, ct))
                throw new FluentValidation.ValidationException("Notes code already exists");

            var istZone = TimeZoneInfo.FindSystemTimeZoneById("India Standard Time");
            var note = new Note
            {
                Id              = Guid.NewGuid(),
                EntityType      = cmd.EntityType,
                EntityId        = cmd.EntityId,
                Text            = cmd.Text,
                CompanyId       = cmd.compId,
                CreatedAt       = TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, istZone),
                CreatedBy       = cmd.CreatedBy,
                ModifyAt        = TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, istZone),
                ModifyBy        = cmd.ModifyBy,
                IsDeleted       = 0
            };

            _context.Notes.Add(note);
            await _context.SaveChangesAsync(ct);

            return note.Id;
        }


    }
    #endregion
    #region  Get All Notes Handler
    public class GetNoteQueryHandler : IRequestHandler<GetAllNotesQuery, List<NotesDto>>
    {
        private readonly IAppDbContext _context;

        public GetNoteQueryHandler(IAppDbContext context)
        {
            _context = context;
        }

        public async Task<List<NotesDto>> Handle(GetAllNotesQuery request, CancellationToken cancellationToken)
        {
            return await _context.Notes
                .AsNoTracking().Where(j=>j.CompanyId==request.compId)
                   .Select(j => new NotesDto
                   {
                       Id           = j.Id,
                       EntityType   = j.EntityType,
                       EntityId     = j.EntityId,
                       Text         = j.Text,
                       CompanyID    = j.CompanyId ?? Guid.Empty,
                       CreatedAt    = j.CreatedAt,
                       CreatedBy    = j.CreatedBy ?? Guid.Empty,
                       ModifyAt     = j.ModifyAt,
                       ModifyBy     = j.ModifyBy ?? Guid.Empty
                   })
                .ToListAsync(cancellationToken);
        }
    }

    #endregion
    #region Get Single Notes Handler
    public class GetNoteByIdQueryHandler : IRequestHandler<GetNotesByIdQuery, NotesDto>
    {
        private readonly IAppDbContext _context;

        public GetNoteByIdQueryHandler(IAppDbContext context)
        {
            _context = context;
        }

        public async Task<NotesDto> Handle(GetNotesByIdQuery request, CancellationToken cancellationToken)
        {
            var notes = await _context.Notes
                .AsNoTracking()
                .Where(j => j.Id == request.Id && j.CompanyId==request.compId)
                    .Select(j => new NotesDto
                    {
                        Id = j.Id,
                        EntityType = j.EntityType,
                        EntityId = j.EntityId,
                        Text = j.Text,
                        CompanyID = j.CompanyId ?? Guid.Empty,
                        CreatedAt = j.CreatedAt,
                        CreatedBy = j.CreatedBy ?? Guid.Empty,
                        ModifyAt = j.ModifyAt,
                        ModifyBy = j.ModifyBy ?? Guid.Empty
                    })
                                    .FirstOrDefaultAsync(cancellationToken);

            if (notes == null)
                throw new KeyNotFoundException($"Notes with Id {request.Id} not found");

            return notes;
        }
    }

    #endregion
    #region Delete Notes Handler
    public class DeleteNotesCommandHandler : IRequestHandler<DeleteNotesCommand>
    {
        private readonly IAppDbContext _context;

        public DeleteNotesCommandHandler(IAppDbContext context)
        {
            _context = context;
        }

        public async Task<Unit> Handle(DeleteNotesCommand request, CancellationToken cancellationToken)
        {
            // Get IST timezone safely
            var istZone = TimeZoneInfo.FindSystemTimeZoneById("India Standard Time");

            // Fetch the job
            var notes = await _context.Notes.FindAsync(new object[] { request.Id,request.compId }, cancellationToken);
            if (notes == null)
                throw new KeyNotFoundException($"Job with Id {request.Id} not found");

            // Soft delete (flag only, don't remove)
            notes.IsDeleted = 1;
            notes.ModifyAt = TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, istZone);
            notes.ModifyBy = request.DoneBy;

            await _context.SaveChangesAsync(cancellationToken);

            return Unit.Value;
        }
    }

    #endregion
    #region Update Notes Handler
    public class UpdateNoteCommandHandler : IRequestHandler<UpdateNotesCommand>
    {
        private readonly IAppDbContext _context;

        public UpdateNoteCommandHandler(IAppDbContext context)
        {
            _context = context;
        }

        public async Task<Unit> Handle(UpdateNotesCommand request, CancellationToken cancellationToken)
        {
            var istZone = TimeZoneInfo.FindSystemTimeZoneById("India Standard Time");
            var notes = await _context.Notes.FindAsync(new object[] { request.Id,request.compId }, cancellationToken);
            if (notes == null)
                throw new KeyNotFoundException($"Notes with Id {request.Id} not found"); 

            notes.EntityType    = request.EntityType;
            notes.EntityId      = request.EntityId;
            notes.Text          = request.Text; 
            // Update audit fields for modification
            notes.ModifyAt = TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, istZone);
            notes.ModifyBy = request.ModifyBy ?? Guid.Empty;
            notes.CompanyId = request.compId ?? Guid.Empty;
            await _context.SaveChangesAsync(cancellationToken);

            return Unit.Value;
        }
    }

    #endregion
}
