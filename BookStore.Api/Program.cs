


using BookStore.Api.Data;
using BookStore.Api.Dtos;
using BookStore.Api.Endpoints;
using Microsoft.EntityFrameworkCore;

var connString = "Data source=BookStore.db";

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddValidation();

builder.Services.AddDbContext<BookStoreContext>(options => options.UseSqlite(connString));



var app = builder.Build();


app.MigrateDb();
app.MapBookEndpoints();






app.Run();
