using System;
using BookStore.Api.Dtos;

namespace BookStore.Api.Endpoints;

public static class BookEndpoint
{
    const string GetBookEndpoint = "GetGame";

    private static readonly List<BookDto> books = [
    new(1, "1", "1", "The Power", "978-0-306-40615-7", new DateOnly(2010, 01, 01)),
    new(2, "2", "2", "Clean Code", "978-0132350884", new DateOnly(2008, 08, 01)),
    new(3, "3", "3", "Atomic Habits", "978-0735211292", new DateOnly(2018, 10, 16)),
    new(4, "4", "4", "The Pragmatic Programmer", "978-0201616224", new DateOnly(1999, 10, 20)),
    new(5, "5", "5", "Rich Dad Poor Dad", "978-1612680194", new DateOnly(1997, 04, 01)),
    new(6, "6", "6", "The Alchemist", "978-0062315007", new DateOnly(1988, 01, 01)),
    new(7, "7", "7", "Deep Work", "978-1455586691", new DateOnly(2016, 01, 05)),
    new(8, "8", "8", "Think and Grow Rich", "978-1585424337", new DateOnly(1937, 01, 01)),
    new(9, "9", "9", "Introduction to Algorithms", "978-0262046305", new DateOnly(2009, 07, 31)),
    new(10, "10", "10", "The Psychology of Money", "978-0857197689", new DateOnly(2020, 09, 08)),
];


    //extension methods
public static void MapBookEndpoints(this WebApplication app)
    {
var group = app.MapGroup("/books");
//api implementation

//Get /books
group.MapGet("/", () => books);

//Get /books/{id}
group.MapGet("/{id}", (int id) =>
{
    var book = books.Find(book => book.Id == id);
    return book is null? Results.NotFound() : Results.Ok(book);
}).WithName(GetBookEndpoint);


//POST /books
group.MapPost("/", (CreateBookDto dto) =>
{

    BookDto book = new(
        books.Count + 1,
        dto.AuthorId,
        dto.CategoryId,
        dto.Title,
        dto.ISBN,
        dto.PublishedYear
    );

    books.Add(book);

    return Results.CreatedAtRoute(GetBookEndpoint, new {id = book.Id}, book);
    
});


//PUT /books/{id}
group.MapPut("/{id}", (int id, UpdateBookDto dto) =>
{
  var index = books.FindIndex(book => book.Id == id);

  if(index == -1)
    {
        return Results.NotFound();
    }

    books[index] = new BookDto(id, dto.AuthorId, dto.CategoryId, dto.Title, dto.ISBN, dto.PublishedYear);




    return Results.NoContent();
});

//Delete /books/{id}
group.MapDelete("/{id}", (int id) =>
{
    books.RemoveAll(book => book.Id == id);
    return Results.NoContent();
});
        
    }

}
