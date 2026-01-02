
using api.Repositories;
using api.Services;
using Microsoft.AspNetCore.Identity;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddScoped<JobRepository>();
builder.Services.AddScoped<ApplicationRepository>();
builder.Services.AddScoped<CandidateRepository>();
builder.Services.AddScoped<OfferRepository>();
builder.Services.AddScoped<InterviewRoundRepository>();
builder.Services.AddScoped<AuthRepository>();
builder.Services.AddSingleton<ResumeStorageService>();
builder.Services.AddSingleton<IPasswordHasher<object>, PasswordHasher<object>>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
