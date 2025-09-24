using FluentValidation;
using MediatR;
using RMS.Application.Tags;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RMS.Application.Token
{
    #region Create Token
    public record CreateTokenCommand(
           Guid Id, Guid UserId, string TOKEN, string REFRESHTOKEN, string TOKENTYPE, DateTime ISSUEDAT, DateTime EXPIREDAT, int? ISREVOKED, string IPADDRESS, string USERAGENT, Guid? CreatedBy,Guid compId) : IRequest<Guid>;


        



    public class CreateTokenCommandValidator : AbstractValidator<CreateTokenCommand>
    {
        public CreateTokenCommandValidator()
        {
            RuleFor(x => x.UserId)
                .NotEmpty();
            RuleFor(x => x.compId)
               .NotEmpty();
            RuleFor(x => x.TOKEN)
              .NotEmpty();
            RuleFor(x => x.REFRESHTOKEN)
             .NotEmpty();

        }
    }

    #endregion
    #region Get Select All Token
    public record GetAllTokenQuery( Guid compId) : IRequest<List<TokenDTO>>;


    public class GetAllTokenQueryValidator : AbstractValidator<GetTokenByIdQuery>
    {
        public GetAllTokenQueryValidator()
        {
          
            RuleFor(x => x.compId)
               .NotEmpty();
        }
    }

    #endregion
    #region Select Token By Id
    public record GetTokenByIdQuery(Guid Id, Guid compId) : IRequest<TokenDTO>;

    public class GetTokenByIdQueryValidator : AbstractValidator<GetTokenByIdQuery>
    {
        public GetTokenByIdQueryValidator()
        {
            RuleFor(x => x.Id).NotEmpty();
            RuleFor(x => x.compId)
               .NotEmpty();
        }
    }
    #endregion
    #region Delete Token 
    public record DeleteTokenCommand(Guid Id, Guid DoneBy, Guid compId) : IRequest;
    public class DeleteTokenCommandValidator : AbstractValidator<DeleteTokenCommand>
    {
        public DeleteTokenCommandValidator()
        {
            RuleFor(x => x.Id).NotEmpty();
            RuleFor(x => x.compId)
               .NotEmpty();
            RuleFor(x => x.DoneBy).NotEmpty();
        }

    }
    #endregion
    #region Update Token  
    public record UpdateTokenCommand(
     Guid Id, Guid UserId, string TOKEN, string REFRESHTOKEN, string TOKENTYPE, DateTime ISSUEDAT, DateTime EXPIREDAT, int? ISREVOKED, string IPADDRESS, string USERAGENT,Guid? ModifyBy, Guid compId
    ) : IRequest;

    public class UpdateTokenCommandValidator : AbstractValidator<UpdateTokenCommand>
    {
        public UpdateTokenCommandValidator()
        {
            RuleFor(x => x.Id).NotEmpty();
            RuleFor(x => x.compId)
               .NotEmpty();
            RuleFor(x => x.UserId)
               .NotEmpty();
            RuleFor(x => x.TOKEN)
              .NotEmpty();
            RuleFor(x => x.REFRESHTOKEN)
             .NotEmpty();

        }
    }
    #endregion
   
}
