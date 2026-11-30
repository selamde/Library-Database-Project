using System;
using BookStore.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace BookStore.Api.Data;

public class BookStoreContext(DbContextOptions<BookStoreContext> options): DbContext(options)
{
    public DbSet<Books> Books => Set<Books>();

    public DbSet<Authors> Authors => Set<Authors>();

    public DbSet<Categories> Categories => Set<Categories>();

}
