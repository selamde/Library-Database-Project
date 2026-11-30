using Microsoft.AspNetCore.Components.Web;

namespace BookStore.Api.Dtos;

public record UpdateBookDto(
 string AuthorId,
 string CategoryId,   
 string Title,
 string ISBN,
 DateOnly PublishedYear
);
