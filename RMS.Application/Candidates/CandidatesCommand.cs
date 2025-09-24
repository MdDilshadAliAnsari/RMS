using FluentValidation;
using MediatR;
using RMS.Application.ApplicationStages;
using RMS.Application.AuditLogs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RMS.Application.Candidates
{
    #region Create Candidates
    public record CreateCandidatesCommand(
           Guid Id, string? Name, string? Email, string? Phone, string? Skills, int? ExperienceYears, decimal? CurrentCTC, decimal? ExpectedCTC, string? ResumeUrl, DateTime CreatedAt, Guid CreatedBy, DateTime ModifyAt, Guid ModifyBy,Guid compId) : IRequest<Guid>;

      

    public class CreateCandidatesCommandValidator : AbstractValidator<CreateCandidatesCommand>
    {
        public CreateCandidatesCommandValidator()
        {
            RuleFor(x => x.Name)
                .NotEmpty();
            RuleFor(x => x.Email)
              .NotEmpty();
            RuleFor(x => x.Phone)
             .NotEmpty();


        }
    }

    #endregion
    #region Get Select All Candidates
    public record GetAllCandidatesQuery(Guid compId) : IRequest<List<CandidatesDto>>;

    public class GetAllCandidatesQueryValidator : AbstractValidator<GetAllCandidatesQuery>
    {
        public GetAllCandidatesQueryValidator()
        {
             
            RuleFor(x => x.compId).NotEmpty();
        }
    }
    #endregion
    #region Select Candidates By Id
    public record GetCandidatesByIdQuery(Guid Id,  Guid compId) : IRequest<CandidatesDto>;

    public class GetCandidatesByIdQueryValidator : AbstractValidator<GetCandidatesByIdQuery>
    {
        public GetCandidatesByIdQueryValidator()
        {
            RuleFor(x => x.Id).NotEmpty();
            RuleFor(x => x.compId).NotEmpty();
        }
    }
    #endregion
    #region Delete Candidates 
    public record DeleteCandidatesCommand(Guid Id, Guid DoneBy, Guid compId) : IRequest;
    public class DeleteCandidatesCommandValidator : AbstractValidator<DeleteCandidatesCommand>
    {
        public DeleteCandidatesCommandValidator()
        {
            RuleFor(x => x.Id).NotEmpty();
            RuleFor(x => x.compId).NotEmpty();
            RuleFor(x => x.DoneBy).NotEmpty();
        }

    }
    #endregion
    #region Update Candidates   
    public record UpdCandidatesCommand(
            Guid Id, string? Name, string? Email, string? Phone, string? Skills, int? ExperienceYears, decimal? CurrentCTC, decimal? ExpectedCTC, string? ResumeUrl, DateTime ModifyAt, Guid ModifyBy, Guid compId) : IRequest;


    public class UpdateCandidatesCommandValidator : AbstractValidator<UpdCandidatesCommand>
    {
        public UpdateCandidatesCommandValidator()
        {
            RuleFor(x => x.Id).NotEmpty();
            RuleFor(x => x.compId).NotEmpty();
            RuleFor(x => x.Name)
               .NotEmpty();
            RuleFor(x => x.Email)
              .NotEmpty();
            RuleFor(x => x.Phone)
             .NotEmpty();
        }
    }
    #endregion
}
