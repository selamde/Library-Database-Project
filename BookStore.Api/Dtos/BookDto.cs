namespace BookStore.Api.Dtos;

public record BookDto(
    int Id,
    string AuthorId,
    string CategoryId,
    string Title,
    string ISBN,
    DateOnly PublishedDate
);
