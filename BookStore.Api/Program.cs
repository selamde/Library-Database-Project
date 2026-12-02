using BookStore.Api.Data;
using BookStore.Api.Endpoints;
using Microsoft.EntityFrameworkCore;


var builder = WebApplication.CreateBuilder(args);

builder.Services.AddValidation();

// builder.Services.AddDbContext<BookStoreContext>(options => options.UseSqlite(connString));

builder.AddBookStoreDb();

var app = builder.Build();


app.MigrateDb();



app.MapBookEndpoints();






app.Run();
