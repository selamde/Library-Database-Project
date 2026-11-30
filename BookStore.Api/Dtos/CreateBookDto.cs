namespace BookStore.Api.Dtos;

public record CreateBookDto(
 string AuthorId,
 string CategoryId,   
 string Title,
 string ISBN,
 DateOnly PublishedYear
);
