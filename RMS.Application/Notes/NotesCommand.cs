using FluentValidation;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RMS.Application.Notes
{
    #region Create Notes
    public record CreateNotesCommand( Guid Id, string? EntityType, Guid EntityId, string? Text,  DateTime? CreatedAt,  Guid? CreatedBy,  DateTime? ModifyAt,  Guid? ModifyBy, Guid? compId) : IRequest<Guid>;


    public class CreateNotesCommandValidator : AbstractValidator<CreateNotesCommand>
    {
        public CreateNotesCommandValidator()
        {

            RuleFor(x => x.compId)
                .NotEmpty();
            RuleFor(x => x.EntityType)
                .NotEmpty()
                .MaximumLength(50); 
            RuleFor(x => x.EntityId)
                .NotEmpty();
                
        }
    }

    #endregion
    #region Get Select All Notes
    public record GetAllNotesQuery(Guid? compId) : IRequest<List<NotesDto>>;

    public class GetAllNotesQueryValidator : AbstractValidator<GetAllNotesQuery>
    {
        public GetAllNotesQueryValidator()
        {
            RuleFor(x => x.compId).NotEmpty();
        }
    }
    #endregion
    #region Select  Notes By Id
    public record GetNotesByIdQuery(Guid Id, Guid? compId) : IRequest<NotesDto>;

    public class GetNotesByIdQueryValidator : AbstractValidator<GetNotesByIdQuery>
    {
        public GetNotesByIdQueryValidator()
        {
            RuleFor(x => x.Id).NotEmpty();
            RuleFor(x => x.compId).NotEmpty();
        }
    }
    #endregion
    #region Delete Notes 
    public record DeleteNotesCommand(Guid Id, Guid DoneBy, Guid? compId) : IRequest;
    public class DeleteNotesCommandValidator : AbstractValidator<DeleteNotesCommand>
    {
        public DeleteNotesCommandValidator()
        {
            RuleFor(x => x.Id).NotEmpty();
            RuleFor(x => x.DoneBy).NotEmpty(); 
            RuleFor(x => x.compId).NotEmpty();
        }

    }
    #endregion
    #region Update Notes Command
    public record UpdateNotesCommand(
      Guid Id, string? EntityType, Guid EntityId, string? Text, Guid? ModifyBy, Guid? compId) : IRequest;

    public class UpdateNotesCommandValidator : AbstractValidator<UpdateNotesCommand>
    {
        public UpdateNotesCommandValidator()
        {
            RuleFor(x => x.Id).NotEmpty();
            RuleFor(x => x.EntityType).NotEmpty().MaximumLength(50);
            RuleFor(x => x.EntityId).NotEmpty();
            RuleFor(x => x.compId).NotEmpty();
        }
    }
    #endregion
}
