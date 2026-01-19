using FSI.ScrumManagement.Application.Interfaces;
using FSI.ScrumManagement.Application.Services;
using FSI.ScrumManagement.Domain.Interfaces;
using FSI.ScrumManagement.Infrastructure.Context;
using FSI.ScrumManagement.Infrastructure.Repositories;
using FSI.ScrumManagement.Infrastructure.UnitOfWork;
using Microsoft.EntityFrameworkCore;
using Microsoft.OpenApi.Models; 

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<ScrumContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("ProductionConnectionString")));

builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();
builder.Services.AddScoped<IBacklogItemRepository, BacklogItemRepository>();
builder.Services.AddScoped<IProjectRepository, ProjectRepository>();
builder.Services.AddScoped<ISprintRepository, SprintRepository>();
builder.Services.AddScoped<IBacklogItemAppService, BacklogItemAppService>();
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo { Title = "FSI Scrum Management API", Version = "v1" });
});

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(c =>
    {
        c.SwaggerEndpoint("/swagger/v1/swagger.json", "FSI Scrum Management API v1");
        c.RoutePrefix = string.Empty; 
    });
}

app.UseHttpsRedirection();
app.UseAuthorization(); 
app.MapControllers();
app.Run();