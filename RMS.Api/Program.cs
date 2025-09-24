using Microsoft.EntityFrameworkCore;
using RMS.Application.Common.Interfaces;
using MediatR;
using System.Reflection;
using RMS.Infrastructure.Persistence;
using RMS.Application.Jobs;
using RMS.Application.User;
using RMS.Application.Tags;
using RMS.Application.OTP;
using RMS.Application.Candidates;
using RMS.Api.Controllers;
using RMS.Application.ApplicationStages;
using RMS.Application.AuditLogs;
using RMS.Application.CandidateTags;
using RMS.Application.Notes;
using RMS.Application.Offers;
using RMS.Application.Applications;
using RMS.Infrastructure.Authenticate;
//using Microsoft.EntityFrameworkCore;
//using RMS.Application.Common.Interfaces;







var builder = WebApplication.CreateBuilder(args); 
builder.Services.AddScoped<IAppDbContext, RecruitmentDbContext>();


// Register DbContext
builder.Services.AddDbContext<RecruitmentDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// Map interface to implementation
builder.Services.AddScoped<IAppDbContext>(provider => provider.GetRequiredService<RecruitmentDbContext>());

// Register MediatR
  builder.Services.AddMediatR(typeof(CreateJobCommand).Assembly); 
  builder.Services.AddMediatR(typeof(CreateUserCommand).Assembly);
  builder.Services.AddMediatR(typeof(CreateTagsCommand).Assembly);
  builder.Services.AddMediatR(typeof(CreateApplicationsCommand).Assembly);
  builder.Services.AddMediatR(typeof(CreateCandidatesCommand).Assembly);
  builder.Services.AddMediatR(typeof(CreateAppstageCommand).Assembly); 
  builder.Services.AddMediatR(typeof(CreateAuditLogsCommand).Assembly);
  builder.Services.AddMediatR(typeof(CreateCandidateTagsCommand).Assembly);
  builder.Services.AddMediatR(typeof(CreateNotesCommand).Assembly);
  builder.Services.AddMediatR(typeof(CreateOffersCommand).Assembly);
  builder.Services.AddScoped<IAuthenticationUserNew, NewAuthUser>();
  builder.Services.AddMediatR(typeof(CreateOffersCommand).Assembly);
 
// Add services to the container.

builder.Services.AddControllers();

var app = builder.Build();

// Configure the HTTP request pipeline.

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
