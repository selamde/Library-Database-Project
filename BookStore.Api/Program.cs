


using BookStore.Api.Dtos;
using BookStore.Api.Endpoints;

var connString = "Data source=BookStore.db";

var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();
builder.Services.AddValidation();


app.MapBookEndpoints();






app.Run();
