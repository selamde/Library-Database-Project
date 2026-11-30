using System;

namespace BookStore.Api.Models;

public class Authors
{
    public int Id {get; set;}

    public required string Name {get; set;}

    public required string Biography {get; set;}

}
