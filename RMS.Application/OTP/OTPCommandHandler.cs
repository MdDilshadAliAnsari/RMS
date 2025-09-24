using MediatR;
using RMS.Application.Common.Interfaces;
using RMS.Domain.Entities;
using RMS.Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Formats.Asn1.AsnWriter;
using Microsoft.EntityFrameworkCore;
using RMS.Application.Notes;
using System.Security.Cryptography;
using Azure.Core;
using System.Threading;
using RMS.Application.User;

namespace RMS.Application.OTP
{
    #region Create OTP Handler
    public class CreateOTPCommandHandler : IRequestHandler<CreateOTPCommand, USEROTP>
    {

        private readonly IAppDbContext _context;
        public CreateOTPCommandHandler(IAppDbContext context)
        {
            _context = context;
        } 
        public async Task<USEROTP> Handle(CreateOTPCommand cmd, CancellationToken ct)
        {
            // Fetch the job

            var UserExist = await _context.Users
            .Where(x => x.Email == cmd.Email)
               .FirstOrDefaultAsync();
            var istZone = TimeZoneInfo.FindSystemTimeZoneById("India Standard Time");

            if (UserExist == null)
            {
                var User = new RMS.Domain.User
                {
                    Id = Guid.NewGuid(),
                    Email           = cmd.Email,
                    Username        = cmd.Email.Split('@')[0],
                    Status          = 1,
                    CompanyId       = cmd.compId ,
                    IsDeleted       = 0,
                    CreatedAt       = TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, istZone),
                    CreatedBy       = cmd.CreatedBy,
                    ModifyAt        = TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, istZone),
                    ModifyBy        = cmd.CreatedBy
                };

                _context.Users.Add(User);
                await _context.SaveChangesAsync(ct);

            } 
            var Doneby = await _context.Users.Where(x => x.Email == cmd.Email && x.CompanyId == cmd.compId).FirstOrDefaultAsync(ct);


            // Get all older OTPs for same email
            var oldOtps = await _context.USERSOTP
                .Where(x => x.Email == cmd.Email  &&  x.CompanyId == cmd.compId) // assuming Id is PK
                .ToListAsync(ct);


            foreach (var otpold in oldOtps)
            {
                otpold.IsDeleted = 1;
                // Update audit fields for modification
                otpold.ModifyAt = TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, istZone);
                otpold.ModifyBy = cmd.CreatedBy;
            } 
            await _context.SaveChangesAsync(ct);

            var OTP = new USEROTP
            {
                Id              = Guid.NewGuid(),
                UserType        = (UserType)cmd.UserType,
                Email           = cmd.Email,
                CompanyId       = cmd.compId,
                OTP             = RandomNumberGenerator.GetInt32(0, 1000000).ToString("D6"),
                OTPCreatedAt    = TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, istZone),
                IsDeleted       = 0,
                CreatedAt       = TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, istZone),
                CreatedBy       = cmd.CreatedBy

            };

            _context.USERSOTP.Add(OTP);
            await _context.SaveChangesAsync(ct);

            return OTP;
        }

    }
    #endregion
    #region  Get All OTP Handler
    public class GetOTPQueryHandler : IRequestHandler<GetAllOTPQuery, List<OTPDto>>
    {
        private readonly IAppDbContext _context;

        public GetOTPQueryHandler(IAppDbContext context)
        {
            _context = context;
        }

        public async Task<List<OTPDto>> Handle(GetAllOTPQuery request, CancellationToken cancellationToken)
        { 
            return await _context.USERSOTP
                .AsNoTracking()
                   .Select(j => new OTPDto
                   { 
                       Id               = j.Id,
                       UserType         = j.UserType,
                       Email            = j.Email,
                       OTP              = j.OTP,
                       CompanyId        = j.CompanyId ?? Guid.Empty,
                       IsValidateOTP    = j.IsValidateOTP,
                       OTPCreatedAt     = j.OTPCreatedAt,
                       OTPValidateAt    = j.OTPValidateAt,
                       IsDeleted        = j.IsDeleted,
                       CreatedAt        = j.CreatedAt,
                       CreatedBy        = j.CreatedBy ?? Guid.Empty,
                       ModifyAt         = j.ModifyAt,
                       ModifyBy         = j.ModifyBy ?? Guid.Empty
                   })
                .ToListAsync(cancellationToken);
        } 
    }

    #endregion
    #region Get Single OTP Handler
    public class GetOTPByIdQueryHandler : IRequestHandler<GetOTPByIdQuery, RMS.Application.OTP.OTPDto>
    {
        private readonly IAppDbContext _context;

        public GetOTPByIdQueryHandler(IAppDbContext context)
        {
            _context = context;
        }

        public async Task<RMS.Application.OTP.OTPDto> Handle(GetOTPByIdQuery request, CancellationToken cancellationToken)
        {
           
            var App = await _context.USERSOTP
                .AsNoTracking()
                .Where(j => j.Id == request.Id)
                    .Select(j => new RMS.Application.OTP.OTPDto
                    {
                        Id              = j.Id,
                        UserType        = j.UserType,
                        Email           = j.Email,
                        OTP             = j.OTP,
                        CompanyId       = j.CompanyId ?? Guid.Empty,
                        IsValidateOTP   = j.IsValidateOTP,
                        OTPCreatedAt    = j.OTPCreatedAt,
                        OTPValidateAt   = j.OTPValidateAt,
                        IsDeleted       = j.IsDeleted,
                        CreatedAt       = j.CreatedAt,
                        CreatedBy       = j.CreatedBy ?? Guid.Empty,
                        ModifyAt        = j.ModifyAt,
                        ModifyBy        = j.ModifyBy ?? Guid.Empty
                    }) .FirstOrDefaultAsync(cancellationToken);

 



            if (App == null)
                throw new KeyNotFoundException($"User OTP with Id {request.Id} not found");

            return App;
        }
    }

    #endregion
    #region Delete OTP Handler
    public class DeleteOTPCommandHandler : IRequestHandler<DeleteOTPCommand>
    {
        private readonly IAppDbContext _context;

        public DeleteOTPCommandHandler(IAppDbContext context)
        {
            _context = context;
        }

        public async Task<Unit> Handle(DeleteOTPCommand request, CancellationToken cancellationToken)
        {
            // Get IST timezone safely
            var istZone = TimeZoneInfo.FindSystemTimeZoneById("India Standard Time");

            // Fetch the job
            var OTP = await _context.USERSOTP.FindAsync(new object[] { request.Id,request.compId }, cancellationToken);
            if (OTP == null)
                throw new KeyNotFoundException($"Uer OTP with Id {request.Id} not found");

            // Soft delete (flag only, don't remove)
            OTP.IsDeleted = 1;
            OTP.ModifyAt = TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, istZone);
            OTP.ModifyBy = request.DoneBy;

            await _context.SaveChangesAsync(cancellationToken);

            return Unit.Value;
        }
    }

    #endregion
    #region Update OTP Handler
    public class UpdOTPCommandCommandHandler : IRequestHandler<UpdOTPCommand>
    {
        private readonly IAppDbContext _context;

        public UpdOTPCommandCommandHandler(IAppDbContext context)
        {
            _context = context;
        }

        public async Task<Unit> Handle(UpdOTPCommand request, CancellationToken cancellationToken)
        {
            var istZone = TimeZoneInfo.FindSystemTimeZoneById("India Standard Time");
            var OTP = await _context.USERSOTP.FindAsync(new object[] { request.Id,request.compId }, cancellationToken);
            if (OTP == null)
                throw new KeyNotFoundException($"Applications with Id {request.Id} not found");


            OTP.Id              = request.Id;
            OTP.UserType        = (UserType)request.UserType;
            OTP.Email           = request.Email;
            OTP.OTP             = request.OTP;
            OTP.IsDeleted       = 0; 
            // Update audit fields for modification
            OTP.ModifyAt        = TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, istZone);
            OTP.ModifyBy        = request.ModifyBy;

            await _context.SaveChangesAsync(cancellationToken);

            return Unit.Value;
        }
    }

    #endregion
    #region Get Re generate OTP Handler
    public class RegenerateOTPHandler : IRequestHandler<RegenerateOTPCommand, RMS.Application.OTP.OTPDto>
    {
        private readonly IAppDbContext _context;

        public RegenerateOTPHandler(IAppDbContext context)
        {
            _context = context;
        }

        public async Task<RMS.Application.OTP.OTPDto> Handle(RegenerateOTPCommand request, CancellationToken cancellationToken)
        {
            var istZone = TimeZoneInfo.FindSystemTimeZoneById("India Standard Time");

            var latestOtp = await _context.USERSOTP
                .Where(x => x.Id == request.Id && x.CompanyId==request.compId)
                .FirstOrDefaultAsync(cancellationToken);

            if (latestOtp == null)
                throw new KeyNotFoundException($"User OTP with Id {request.Id} not found");

            var doneBy = await _context.Users
                .Where(x => x.Email == latestOtp.Email && x.CompanyId == request.compId)
                .FirstOrDefaultAsync(cancellationToken);

            // Mark the latest OTP as validated
            latestOtp.IsValidateOTP = 1;
            latestOtp.OTPValidateAt = TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, istZone);
            latestOtp.IsDeleted = 1;
            latestOtp.ModifyAt = TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, istZone);
            latestOtp.ModifyBy = doneBy?.Id ?? Guid.Empty;

            // Invalidate older OTPs for the same email
            var oldOtps = await _context.USERSOTP
                .Where(x => x.Email == latestOtp.Email && x.Id != latestOtp.Id && x.CompanyId == request.compId)
                .ToListAsync(cancellationToken);

            foreach (var otpold in oldOtps)
            {
                otpold.IsDeleted = 1;
                otpold.ModifyAt = TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, istZone);
                otpold.ModifyBy = doneBy?.Id ?? Guid.Empty;
            }

            await _context.SaveChangesAsync(cancellationToken);

            // Generate a new OTP
            var newOtp = new USEROTP
            {
                Id              = Guid.NewGuid(),
                UserType        = (UserType)latestOtp.UserType,
                Email           = latestOtp.Email,
                CompanyId       = latestOtp.CompanyId,
                OTP             = RandomNumberGenerator.GetInt32(0, 1000000).ToString("D6"),
                OTPCreatedAt    = TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, istZone),
                IsDeleted       = 0,
                CreatedAt       = TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, istZone),
                CreatedBy        = doneBy?.Id ?? Guid.Empty
            };

            _context.USERSOTP.Add(newOtp);
            await _context.SaveChangesAsync(cancellationToken);

            // Map entity to DTO (manual mapping shown; replace with AutoMapper if available)
            var otpDto = new RMS.Application.OTP.OTPDto
            {
                Id              = newOtp.Id,
                CompanyId       = newOtp.CompanyId ?? Guid.Empty,
                Email           = newOtp.Email,
                OTP             = newOtp.OTP,
                UserType        = newOtp.UserType,
                OTPCreatedAt    = newOtp.OTPCreatedAt
            };

            return otpDto;
        }

    }

    #endregion
    #region ValidateOTPCommand OTP Handler
    public class ValidateOTPCommandHandler : IRequestHandler<ValidateOTPCommand, OTPDto>
    {
        private readonly IAppDbContext _context;

        public ValidateOTPCommandHandler(IAppDbContext context)
        {
            _context = context;
        }

        public async Task<OTPDto> Handle(ValidateOTPCommand request, CancellationToken cancellationToken)
        {
            var istZone = TimeZoneInfo.FindSystemTimeZoneById("India Standard Time");
            // Get the latest (top 1)
            var latestOtp = await _context.USERSOTP
                .Where(x => x.Email == request.Email && x.CompanyId == request.compId)
                .OrderByDescending(x => x.CreatedAt)
                .FirstOrDefaultAsync(cancellationToken);

            var Doneby = await _context.Users.Where(x=>x.Email == request.Email && x.CompanyId == request.compId && x.IsDeleted == 0).FirstOrDefaultAsync(cancellationToken);

            if (latestOtp != null)
            {
                if (latestOtp.OTP == request.OTP && latestOtp.Id == request.Id && (UserType)latestOtp.UserType == (UserType)request.UserType)
                {
                    latestOtp.IsValidateOTP = 1;
                    latestOtp.OTPValidateAt = TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, istZone);
                    latestOtp.IsDeleted = 0;
                    latestOtp.ModifyAt = TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, istZone);
                    latestOtp.ModifyBy = Doneby.Id??Guid.Empty; 
                }
              



                // Get all older OTPs for same email
                var oldOtps = await _context.USERSOTP
                    .Where(x => x.Email == request.Email && x.Id != latestOtp.Id    && x.Email == request.Email &&  x.CompanyId == request.compId  && x.IsDeleted==0) // assuming Id is PK
                    .ToListAsync(cancellationToken);


                foreach (var otpold in oldOtps)
                {
                    otpold.IsDeleted =1;
                    // Update audit fields for modification
                    otpold.ModifyAt = TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, istZone);
                    otpold.ModifyBy = Doneby.Id ?? Guid.Empty;
                }

                await _context.SaveChangesAsync(cancellationToken);
                // return Unit.Value;

                return new OTPDto
                {
                    Id = latestOtp.Id,
                    Email = latestOtp.Email,
                    CompanyId = latestOtp.CompanyId ?? Guid.Empty,
                    OTP = latestOtp.OTP,
                    UserType = latestOtp.UserType,
                    IsValidateOTP = latestOtp.IsValidateOTP,
                    OTPValidateAt = latestOtp.OTPValidateAt,
                    CreatedAt = latestOtp.CreatedAt,
                    ModifyAt = latestOtp.ModifyAt
                }; 
                }
            else
            {  throw new KeyNotFoundException($"OTP with Id {request.Id} not found");  } 
        }
    }

    #endregion
    #region Get Single OTP Handler
    public class GetUserIDByEmailHandler : IRequestHandler<GetUserIDByEmail, UserDto>
    {
        private readonly IAppDbContext _context;

        public GetUserIDByEmailHandler(IAppDbContext context)
        {
            _context = context;
        }

        public async Task<UserDto> Handle(GetUserIDByEmail request, CancellationToken cancellationToken)
        {

            var user        = await _context.Users
                                    .AsNoTracking()
                                    .Where(j => j.Email == request.Email)
                                        .Select(j => new UserDto
                                        {
                                            Id = j.Id,
                                            Email = j.Email,
                                            CompanyID = j.CompanyId ?? Guid.Empty,
                                            Username = j.Username,
                                            IsDeleted = j.IsDeleted,
                                            Status = j.Status,
                                            CreatedAt = j.CreatedAt,
                                            CreatedBy = j.CreatedBy ?? Guid.Empty,
                                            ModifyAt = j.ModifyAt,
                                            ModifyBy = j.ModifyBy ?? Guid.Empty
                                        }).FirstOrDefaultAsync(cancellationToken);





            if (user == null)
                throw new KeyNotFoundException($"User   with Id {request.Email} not found");

            return user;
        }
    }

    #endregion
}
