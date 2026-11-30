using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Components.Web;

namespace BookStore.Api.Dtos;

public record UpdateBookDto(
 [Required] string AuthorId,
 [Required] string CategoryId,   
 [Required] [StringLength(100)] string Title,
 [Required] [StringLength(20)] string ISBN,
 DateOnly PublishedYear
);
