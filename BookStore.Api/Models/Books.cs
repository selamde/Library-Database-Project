using System;

namespace BookStore.Api.Models;

public class Books
{
 public int Id {get; set;}
 public required string AuthorId {get; set;}

 public required string CategoryId {get; set;}

 public required string Title {get; set;}

 public required string ISBN {get; set;} 

 public DateOnly PublishedDate {get; set;}
}
