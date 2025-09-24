using FluentValidation;
using MediatR;
using RMS.Application.Tags;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RMS.Application.Offers
{
    #region Create Offers
    public record CreateOffersCommand(
           Guid Id, Guid ApplicationId,decimal ProposedCTC, DateTime  JoiningDate,int  Status, DateTime? CreatedAt, Guid? CreatedBy, DateTime? ModifyAt, Guid? ModifyBy, Guid? compId) : IRequest<Guid>;


    public class CreateOffersCommandValidator : AbstractValidator<CreateOffersCommand>
    {
        public CreateOffersCommandValidator()
        {
            RuleFor(x => x.ApplicationId)
                .NotEmpty();
            RuleFor(x => x.compId)
               .NotEmpty();
            RuleFor(x => x.JoiningDate)
              .NotEmpty();
            RuleFor(x => x.ProposedCTC)
             .NotEmpty();

        }
    }

    #endregion
    #region Get Select All Offers
    public record GetAllOffersQuery( Guid? compId) : IRequest<List<OffersDto>>;

    public class GetAllOffersCommandValidator : AbstractValidator<GetAllOffersQuery>
    {
        public GetAllOffersCommandValidator()
        { 
            RuleFor(x => x.compId).NotEmpty();
        }

    }
    #endregion
    #region Select Offers By Id
    public record GetOffersByIdQuery(Guid Id, Guid? compId) : IRequest<OffersDto>;

    public class GetOffersByIdQueryValidator : AbstractValidator<GetOffersByIdQuery>
    {
        public GetOffersByIdQueryValidator()
        {
            RuleFor(x => x.Id).NotEmpty(); RuleFor(x => x.compId).NotEmpty();
        }
    }
    #endregion
    #region Delete Offers 
    public record DeleteOffersCommand(Guid Id, Guid DoneBy, Guid? compId) : IRequest;
    public class DeleteOffersCommandValidator : AbstractValidator<DeleteOffersCommand>
    {
        public DeleteOffersCommandValidator()
        {
            RuleFor(x => x.Id).NotEmpty();
            RuleFor(x => x.DoneBy).NotEmpty();
            RuleFor(x => x.compId).NotEmpty();
        }

    }
    #endregion
    #region Update Offers  
    public record UpdateOffersCommand(
      Guid Id, Guid ApplicationId, decimal ProposedCTC, DateTime? JoiningDate, int? Status, DateTime? ModifyAt, Guid? ModifyBy, Guid? compId
    ) : IRequest;

    public class UpdateOffersCommandValidator : AbstractValidator<UpdateOffersCommand>
    {
        public UpdateOffersCommandValidator()
        {
            RuleFor(x => x.Id).NotEmpty();
            RuleFor(x => x.compId).NotEmpty();
            RuleFor(x => x.ApplicationId).NotEmpty();
            RuleFor(x => x.JoiningDate).NotEmpty();
            RuleFor(x => x.ProposedCTC).NotEmpty();

        }
    }
    #endregion
}
