using Application.Invoices;
using Domain.Contracts;
using Infrastructure.Persistence;
using Infrastructure.Posting;
using Infrastructure.Services;
using Infrastructure.Taxes;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// 1) Cadena de conexión
var cs = builder.Configuration.GetConnectionString("DefaultConnection");

// 2) EF Core + PostgreSQL (historial en esquema 'erp')
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseNpgsql(cs, npgsql =>
        npgsql.MigrationsHistoryTable("__EFMigrationsHistory", "erp")
    )
);

// 3) DI (servicios de aplicación y sus implementaciones)
builder.Services.AddScoped<IInvoiceAppService, InvoiceAppService>();
builder.Services.AddScoped<ITaxStrategy, DrTaxStrategy>();
builder.Services.AddScoped<IPostingService, PostingService>();

// 4) API
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.MapControllers();
app.Run();
