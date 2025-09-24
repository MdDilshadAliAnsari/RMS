using System;
using System.Threading;
using System.Threading.Tasks;
using FluentValidation;   // <-- this is required
using MediatR;
using RMS.Domain.Entities;

namespace RMS.Application.Tags
{
    #region Create Tags
    public record CreateTagsCommand(Guid Id, string Name,DateTime? CreatedAt, Guid? CreatedBy, DateTime? ModifyAt, Guid? ModifyBy, Guid? compId) : IRequest<Guid>;


    public class CreateTagsCommandValidator : AbstractValidator<CreateTagsCommand>
    {
        public CreateTagsCommandValidator()
        {
            RuleFor(x => x.compId).NotEmpty();
            RuleFor(x => x.Name)
                .NotEmpty()
                .MaximumLength(50); 
        }
    }

    #endregion
    #region Get Select All Tags
    public record GetAllTagsQuery(Guid? compId) : IRequest<List<TagsDto>>;

    public class GetAllTagsQueryValidator : AbstractValidator<GetAllTagsQuery>
    {
        public GetAllTagsQueryValidator()
        {
             RuleFor(x => x.compId).NotEmpty();
        }
    }
    #endregion
    #region Select Tags By Id
    public record GetTagsByIdQuery(Guid Id, Guid? compId) : IRequest<TagsDto>;

    public class GetTagsByIdQueryValidator : AbstractValidator<GetTagsByIdQuery>
    {
        public GetTagsByIdQueryValidator()
        {
            RuleFor(x => x.Id).NotEmpty(); RuleFor(x => x.compId).NotEmpty();
        }
    }
    #endregion
    #region Delete Tags 
    public record DeleteTagsCommand(Guid Id, Guid DoneBy, Guid? compId) : IRequest;
    public class DeleteTagsCommandValidator : AbstractValidator<DeleteTagsCommand>
    {
        public DeleteTagsCommandValidator()
        {
            RuleFor(x => x.Id).NotEmpty();
            RuleFor(x => x.DoneBy).NotEmpty(); RuleFor(x => x.compId).NotEmpty();
        }

    }
    #endregion
    #region Update Tags  
    public record UpdateTagsCommand(
       Guid Id, string Name,   DateTime? ModifyAt, Guid? ModifyBy, Guid? compId
    ) : IRequest;

    public class UpdateTagsCommandValidator : AbstractValidator<UpdateTagsCommand>
    {
        public UpdateTagsCommandValidator()
        {
            RuleFor(x => x.Id).NotEmpty();
            RuleFor(x => x.Name).NotEmpty().MaximumLength(50); 
            RuleFor(x => x.compId).NotEmpty();

        }
    }
    #endregion
}
