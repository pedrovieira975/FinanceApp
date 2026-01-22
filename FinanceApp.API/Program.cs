using FinanceApp.API.Application.Services;
using FinanceApp.API.Infrastruture.Repositories;
using FinanceApp.API.Infrastruture.Data;
using Microsoft.EntityFrameworkCore;
using FinanceApp.API.Domain.Repositories;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseMySql(
        builder.Configuration.GetConnectionString("DefaultConnection"),
        new MySqlServerVersion(new Version(8, 0, 33))
    ));

builder.Services.AddAutoMapper(AppDomain.CurrentDomain.GetAssemblies());

builder.Services.AddScoped<ICompanyRepository, CompanyRepository>();
builder.Services.AddScoped<IFinancialMovementRepository, FinancialMovementRepository>();

builder.Services.AddScoped<CompaniesService>();
builder.Services.AddScoped<FinancialMovementsService>();

builder.Services.AddControllers();

builder.Services.AddEndpointsApiExplorer();

builder.Services.AddSwaggerGen();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(c =>
    {
        c.SwaggerEndpoint("/swagger/v1/swagger.json", "FinanceApp API V1");
    });
}

app.UseHttpsRedirection();

app.MapControllers();

app.Run();