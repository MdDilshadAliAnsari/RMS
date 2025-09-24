using FluentValidation;
using MediatR;
using RMS.Application.Applications;
using RMS.Application.Offers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RMS.Application.Applications
{
    #region Create Applications
    public record CreateApplicationsCommand(
            Guid Id, Guid JobId,Guid CandidateId, int? CurrentStage, DateTime AppliedOn,
            string? Source, int? Score, int? Status,   Guid CreatedBy,  Guid ModifyBy, Guid compId) : IRequest<Guid>;

    
   public class CreateApplicationsCommandValidator : AbstractValidator<CreateApplicationsCommand>
    {
        public CreateApplicationsCommandValidator()
        {
            RuleFor(x => x.JobId)
               .NotEmpty();
            RuleFor(x => x.CandidateId)
                .NotEmpty();
            RuleFor(x => x.Source)
              .NotEmpty();
            RuleFor(x => x.AppliedOn)
             .NotEmpty();
            RuleFor(x => x.CurrentStage)
          .NotEmpty();

        }
    }

    #endregion
    #region Get Select All Applications
    public record GetAllApplicationsQuery(Guid CompId) : IRequest<List<ApplicationsDto>>;
    public class GetAllApplicationsQueryValidator : AbstractValidator<GetAllApplicationsQuery>
    {
        public GetAllApplicationsQueryValidator()
        { 
            RuleFor(x => x.CompId).NotEmpty();
        }
    }
    #endregion
    #region Select Applications By Id
    public record GetApplicationsByIdQuery(Guid Id, Guid CompId) : IRequest<ApplicationsDto>;

    public class GetApplicationsByIdQueryValidator : AbstractValidator<GetApplicationsByIdQuery>
    {
        public GetApplicationsByIdQueryValidator()
        {
            RuleFor(x => x.Id).NotEmpty();
            RuleFor(x => x.CompId).NotEmpty();
        }
    }
    #endregion
    #region Delete Offers 
    public record DeleteApplicationsCommand(Guid Id, Guid DoneBy, Guid CompId) : IRequest;
    public class DeleteApplicationsCommandValidator : AbstractValidator<DeleteApplicationsCommand>
    {
        public DeleteApplicationsCommandValidator()
        {
            RuleFor(x => x.Id).NotEmpty();
            RuleFor(x => x.DoneBy).NotEmpty();
            RuleFor(x => x.CompId).NotEmpty();
        }

    }
    #endregion
    #region Update Applications   
    public record UpdApplicationCommand(
           Guid Id, Guid JobId, Guid CandidateId, int? CurrentStage, DateTime AppliedOn, string? Source, int? Score, int? Status , DateTime ModifyAt, Guid ModifyBy,   Guid CompId) :   IRequest;


    public class UpdateApplicationsCommandValidator : AbstractValidator<UpdApplicationCommand>
    {
        public UpdateApplicationsCommandValidator()
        {
       
           
            RuleFor(x => x.Id).NotEmpty();
            RuleFor(x => x.CompId).NotEmpty();
            RuleFor(x => x.JobId).NotEmpty();
            RuleFor(x => x.CandidateId).NotEmpty();
            RuleFor(x => x.Source)
                   .NotEmpty();
            RuleFor(x => x.AppliedOn)
             .NotEmpty();
            RuleFor(x => x.CurrentStage)
          .NotEmpty();

        }
    }
    #endregion
}
