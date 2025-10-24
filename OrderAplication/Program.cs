using Microsoft.EntityFrameworkCore;
using OrderAplication.Date.MSSQL;
using OrderAplication.Service.Interfaces;
using OrderAplication.Service.Services;


var builder = WebApplication.CreateBuilder(args);
var configuration = builder.Configuration;

builder.Services.AddControllers();
builder.Services.AddHttpClient();
builder.Services.AddScoped<IFinnhubService, FinnhubService>();
builder.Services.AddScoped<IStocksService, StocksService>();
builder.Services.AddDbContext<StockMarketDbContext>
    (options =>
    {
        options.UseSqlServer(configuration.GetConnectionString(nameof(StockMarketDbContext)));
    });

var app = builder.Build();

app.MapControllers();

app.Run();
