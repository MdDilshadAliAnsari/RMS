using FluentValidation;
using MediatR;
using RMS.Application.Candidates;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RMS.Application.CandidateTags
{
    #region Create CandidateTags
    public record CreateCandidateTagsCommand(
           Guid id, Guid candidateid, Guid? TagId,   DateTime CreatedAt, Guid CreatedBy, DateTime ModifyAt, Guid ModifyBy,Guid compId) : IRequest<Guid>;



    public class CreateCandidateTagsCommandValidator : AbstractValidator<CreateCandidateTagsCommand>
    {
        public CreateCandidateTagsCommandValidator()
        {
            RuleFor(x => x.candidateid)
              .NotEmpty();
            RuleFor(x => x.TagId)
                .NotEmpty(); 

        }
    }

    #endregion
    #region Get Select All CandidateTags
    public record GetAllCandidateTagsQuery(Guid compId) : IRequest<List<CandidateTagsDto>>;
    public class GetAllCandidateTagsValidator : AbstractValidator<GetAllCandidateTagsQuery>
    {
        public GetAllCandidateTagsValidator()
        {
            RuleFor(x => x.compId).NotEmpty();
        }
    }
    #endregion
    #region Select CandidateTags By Id
    public record GetCandidateTagsByIdQuery(Guid id, Guid compId) : IRequest<CandidateTagsDto>;

    public class GetCandidateTagsByIdQueryValidator : AbstractValidator<GetCandidateTagsByIdQuery>
    {
        public GetCandidateTagsByIdQueryValidator()
        {
            RuleFor(x => x.id).NotEmpty();
            RuleFor(x => x.compId).NotEmpty();
        }
    }
    #endregion
    #region Delete CandidateTags 
    public record DeleteCandidateTagsCommand(Guid id, Guid CandidateId,Guid TagId, Guid DoneBy, Guid compId) : IRequest;
    public class DeleteCandidateTagsCommandValidator : AbstractValidator<DeleteCandidateTagsCommand>
    {
        public DeleteCandidateTagsCommandValidator()
        {
            RuleFor(x => x.id).NotEmpty();
            RuleFor(x => x.compId).NotEmpty();
            RuleFor(x => x.CandidateId).NotEmpty();
            RuleFor(x => x.TagId).NotEmpty();
            RuleFor(x => x.DoneBy).NotEmpty();
        }

    }
    #endregion
    #region Update CandidateTags   
    public record UpdCandidateTagsCommand(
            Guid id, Guid candidateid, Guid? TagId,   DateTime ModifyAt, Guid ModifyBy, Guid compId) : IRequest;


    public class UpdateCandidateTagsCommandValidator : AbstractValidator<UpdCandidateTagsCommand>
    {
        public UpdateCandidateTagsCommandValidator()
        {
            RuleFor(x => x.id).NotEmpty();
            RuleFor(x => x.compId).NotEmpty();
            RuleFor(x => x.candidateid).NotEmpty();
            RuleFor(x => x.TagId)
                .NotEmpty();
        }
    }
    #endregion
}
