using FluentValidation;
using MediatR;
using RMS.Application.Applications;
using RMS.Application.Offers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RMS.Application.company
{
    #region Create Applications
    public record CreatecompanyCommand( Guid Id, string CompCode, string CompName, Guid? CreatedBy) : IRequest<Guid>;

    
   public class CreatecompanyCommandValidator : AbstractValidator<CreatecompanyCommand>
    {
        public CreatecompanyCommandValidator()
        {
            
            RuleFor(x => x.CompCode)
                .NotEmpty();
            RuleFor(x => x.CompName)
              .NotEmpty();
            

        }
    }

    #endregion
    #region Get Select All Applications
    public record GetAllcompanyQuery() : IRequest<List<CompanyDto>>; 
    #endregion
    #region Select Applications By Id
    public record GetcompanyByIdQuery(Guid Id) : IRequest<CompanyDto>;

    public class GetcompanyByIdQueryValidator : AbstractValidator<GetcompanyByIdQuery>
    {
        public GetcompanyByIdQueryValidator()
        {
            RuleFor(x => x.Id).NotEmpty(); 
        }
    }
    #endregion
    #region Delete Offers 
    public record DeletecompanyCommand(Guid Id, Guid DoneBy ) : IRequest;
    public class DeletecompanyCommandValidator : AbstractValidator<DeletecompanyCommand>
    {
        public DeletecompanyCommandValidator()
        {
            RuleFor(x => x.Id).NotEmpty();
            RuleFor(x => x.DoneBy).NotEmpty();
         
        }

    }
    #endregion
    #region Update Applications   
    public record UpdcompanyCommand(
           Guid Id, string CompCode, string CompName, Guid? ModifyBy) :   IRequest;


    public class UpdcompanyCommandValidator : AbstractValidator<UpdcompanyCommand>
    {
        public UpdcompanyCommandValidator()
        {
       
           
            RuleFor(x => x.Id).NotEmpty(); 
            RuleFor(x => x.CompCode)
          .NotEmpty(); 
            RuleFor(x => x.CompName)
          .NotEmpty();

        }
    }
    #endregion
}
