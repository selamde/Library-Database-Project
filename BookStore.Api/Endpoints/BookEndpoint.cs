using System;
using BookStore.Api.Data;
using BookStore.Api.Dtos;
using BookStore.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace BookStore.Api.Endpoints;

public static class BookEndpoint
{
    const string GetBookEndpoint = "GetGame";

//     private static readonly List<BookDto> books = [
//     new(1, "1", "1", "The Power", "978-0-306-40615-7", new DateOnly(2010, 01, 01)),
//     new(2, "2", "2", "Clean Code", "978-0132350884", new DateOnly(2008, 08, 01)),
//     new(3, "3", "3", "Atomic Habits", "978-0735211292", new DateOnly(2018, 10, 16)),
//     new(4, "4", "4", "The Pragmatic Programmer", "978-0201616224", new DateOnly(1999, 10, 20)),
//     new(5, "5", "5", "Rich Dad Poor Dad", "978-1612680194", new DateOnly(1997, 04, 01)),
//     new(6, "6", "6", "The Alchemist", "978-0062315007", new DateOnly(1988, 01, 01)),
//     new(7, "7", "7", "Deep Work", "978-1455586691", new DateOnly(2016, 01, 05)),
//     new(8, "8", "8", "Think and Grow Rich", "978-1585424337", new DateOnly(1937, 01, 01)),
//     new(9, "9", "9", "Introduction to Algorithms", "978-0262046305", new DateOnly(2009, 07, 31)),
//     new(10, "10", "10", "The Psychology of Money", "978-0857197689", new DateOnly(2020, 09, 08)),
// ];


    //extension methods
public static void MapBookEndpoints(this WebApplication app)
    {
var group = app.MapGroup("/books");
//api implementation

//Get /books
group.MapGet("/", async (BookStoreContext dbContext) =>
{
    var books = await dbContext.Books.ToListAsync();

    return Results.Ok(books);
});

//Get /books/{id}
group.MapGet("/{id}", async (int id, BookStoreContext dbContext) =>
{
    var book = await  dbContext.Books.FindAsync(id);
    return book is null? Results.NotFound() : Results.Ok(
        new BooksDetails(
           book.Id,
           book.AuthorId,
           book.CategoryId,
           book.Title,
           book.ISBN,
           book.PublishedDate

        )
    );
}).WithName(GetBookEndpoint);


//POST /books
group.MapPost("/", async (CreateBookDto dto, BookStoreContext dbContext) =>
{
    //Use an object initializer (recommended for your current project)

    Books book = new()
    {
        AuthorId = dto.AuthorId,
        CategoryId = dto.CategoryId,
        Title = dto.Title,
        ISBN = dto.ISBN,
        PublishedDate = dto.PublishedYear
    };

    // books.Add(book);
       dbContext.Books.Add(book);
       await dbContext.SaveChangesAsync();


       BooksDetails bookDto = new(
        book.Id,
        book.AuthorId,
        book.CategoryId,
        book.Title,
        book.ISBN,
        book.PublishedDate
       );

    return Results.CreatedAtRoute(GetBookEndpoint, new {id = bookDto.Id}, bookDto);
    
});


//PUT /books/{id}
group.MapPut("/{id}", async (int id, UpdateBookDto dto, BookStoreContext dbContext) =>
{
  var book = await dbContext.Books.FindAsync(id);

  if(book is null)
    {
        return Results.NotFound();
    }

    // books[index] = new BookDto(id, dto.AuthorId, dto.CategoryId, dto.Title, dto.ISBN, dto.PublishedYear);
    book.AuthorId= dto.AuthorId;
    book.CategoryId= dto.CategoryId;
    book.ISBN = dto.ISBN;
    book.PublishedDate= dto.PublishedDate;


    await dbContext.SaveChangesAsync();

    return Results.NoContent();
});

//Delete /books/{id}
group.MapDelete("/{id}", async (int id, BookStoreContext dbContext) =>
{
    var book = await dbContext.Books.FindAsync(id);

    if(book is null)
    {
        return Results.NotFound();
    }
    dbContext.Books.Remove(book);
    dbContext.SaveChanges();
    // books.RemoveAll(book => book.Id == id);
    return Results.NoContent();
});
        
    }

}
