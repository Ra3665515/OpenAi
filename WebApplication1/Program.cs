using DAL.Context;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.OpenApi;
using Microsoft.EntityFrameworkCore;
using QuestPDF.Infrastructure;
using WebApplication1.Implementation;
using WebApplication1.Interfaces;
using WebApplication1.Models;
using WebApplication1.Services;
using WebApplication1.Services.Options;

var builder = WebApplication.CreateBuilder(args);
QuestPDF.Settings.License = LicenseType.Community;
// Add services to the container.
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();
builder.Services.Configure<OpenAiOptions>(
    builder.Configuration.GetSection("OpenAI"));
builder.Services.AddScoped<CareerService>();
//builder.Services.AddScoped<IAiLogRepository, AiLogRepository>();
builder.Services.AddScoped<IJobService, JobService>();
builder.Services.AddHttpClient<IAiService, OpenAiService>();
builder.Services.AddSingleton<CvQueue>();
builder.Services.AddHostedService<CvWorker>();
builder.Services.AddScoped<SpecKitService>();
builder.Services.AddScoped<AdvisorService>();
builder.Services.AddScoped<JobMatchingService>();
builder.Services.AddScoped<CareerOrchestratorService>();
builder.Services.AddSingleton<RankingQueue>();
builder.Services.AddHostedService<RankingWorker>();
builder.Services.AddHostedService<RankingWorker>();
//builder.Services.AddHostedService<RankingWorker>();
//builder.Services.AddHostedService<RankingWorker>();
builder.Services.AddScoped<RankingPipelineService>();
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("Default")));

builder.Services.AddDbContext<ImployContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("Default")));
builder.Services.AddScoped<ICvMatchingService, CvMatchingService>();
builder.Services.AddScoped<CvService>();
builder.Services.AddScoped<IFileService, FileService>();
builder.Services.AddScoped<IJobRankingService, JobRankingService>();
var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
