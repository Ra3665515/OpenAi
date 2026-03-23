using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.OpenApi;
using WebApplication1.Implementation;
using WebApplication1.Interfaces;
using WebApplication1.Services;
using WebApplication1.Services.Options;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();
builder.Services.Configure<OpenAiOptions>(
    builder.Configuration.GetSection("OpenAI"));

builder.Services.AddHttpClient<IAiService, OpenAiService>();

builder.Services.AddScoped<CvService>();
builder.Services.AddHttpClient<IAiService, OpenAiService>(client =>
{
    client.Timeout = TimeSpan.FromMinutes(3); 
});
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
