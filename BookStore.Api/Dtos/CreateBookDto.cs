using System.ComponentModel.DataAnnotations;

namespace BookStore.Api.Dtos;

public record CreateBookDto(
 [Required] string AuthorId,
 [Required] string CategoryId,   
 [Required] [StringLength(100)] string Title,
 [Required] [StringLength(20)] string ISBN,
 DateOnly PublishedYear
);
