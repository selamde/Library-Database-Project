namespace BookStore.Api.Dtos;

public record BooksDetails(
     int Id,
    string AuthorId,
    string CategoryId,
    string Title,
    string ISBN,
    DateOnly PublishedDate
);

