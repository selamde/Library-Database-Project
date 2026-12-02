using System;
using BookStore.Api.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;

namespace BookStore.Api.Data;

public static class DataExtension
{

    public static void MigrateDb(this WebApplication app)
    {
        using var scope = app.Services.CreateScope();

        var dbContext = scope.ServiceProvider.GetRequiredService<BookStoreContext>();

        dbContext.Database.Migrate();
        
    }
    

  //seed the database

  public static void AddBookStoreDb(this WebApplicationBuilder builder)
    {
        var connString = builder.Configuration.GetConnectionString("BookStore");

        builder.Services.AddSqlite<BookStoreContext>(
            connString,
            optionsAction: Options => Options.UseSeeding((context,_) =>
            {
                //seeding Authors table
                if (!context.Set<Authors>().Any())
                {
                    context.Set<Authors>().AddRange(
                    new Authors { Name = "Kebede", Biography = "A passionate writer of historical fiction." },
                    new Authors { Name = "Hana", Biography = "An author specializing in romance novels." },
                    new Authors { Name = "Dawit", Biography = "A writer of science and technology books." },
                    new Authors { Name = "Meron", Biography = "A children's book author and storyteller." },
                    new Authors { Name = "Samuel", Biography = "An author of educational and academic books." },
                    new Authors { Name = "Mekdes", Biography = "A writer focusing on culture and history." },
                    new Authors { Name = "Yohannes", Biography = "A novelist who writes adventure stories." },
                    new Authors { Name = "Rahel", Biography = "A writer of poetry and short stories." },
                    new Authors { Name = "Daniel", Biography = "An author of personal development books." },
                    new Authors { Name = "Tewodros", Biography = "A historical fiction writer." },
                    new Authors { Name = "Selam", Biography = "A writer of contemporary fiction." },
                    new Authors { Name = "Martha", Biography = "An author of educational materials." },
                    new Authors { Name = "Bereket", Biography = "A writer of mystery and thriller novels." },
                    new Authors { Name = "Tigist", Biography = "A novelist and creative storyteller." }
                    );

                    context.SaveChanges();
                }

                //seeding Categories
                if (!context.Set<Categories>().Any())
                {
                    context.Set<Categories>().AddRange(
                new Categories { Name = "Fiction", Description = "Stories created from imagination." },
                new Categories { Name = "Science Fiction", Description = "Books exploring futuristic technology, space, and science." },
                new Categories { Name = "Fantasy", Description = "Stories involving magic, mythical creatures, and imaginary worlds." },
                new Categories { Name = "Romance", Description = "Stories focusing on love and relationships." },
                new Categories { Name = "Mystery", Description = "Books involving investigations, puzzles, and unexplained events." },
                new Categories { Name = "Thriller", Description = "Suspenseful stories filled with tension and unexpected events." },
                new Categories { Name = "Horror", Description = "Stories designed to create fear and suspense." },
                new Categories { Name = "Biography", Description = "Books describing the lives and experiences of real people." },
                new Categories { Name = "History", Description = "Books about historical events, people, and civilizations." },
                new Categories { Name = "Science", Description = "Books explaining scientific discoveries and concepts." },
                new Categories { Name = "Technology", Description = "Books about computers, programming, and modern technology." },
                new Categories { Name = "Education", Description = "Books designed to support learning and academic development." },
                new Categories { Name = "Self-Help", Description = "Books focused on personal growth and self-improvement." },
                new Categories { Name = "Business", Description = "Books about entrepreneurship, management, and business strategies." },
                new Categories { Name = "Finance", Description = "Books about money management, investing, and financial planning." },
                new Categories { Name = "Philosophy", Description = "Books exploring knowledge, ethics, existence, and human thinking." },
                new Categories { Name = "Psychology", Description = "Books about human behavior, emotions, and mental processes." },
                new Categories { Name = "Poetry", Description = "Literary works expressing ideas and emotions through poetic language." },
                new Categories { Name = "Children", Description = "Books written for children, including stories and educational materials." },
                new Categories { Name = "Adventure", Description = "Stories involving exciting journeys, exploration, and challenges." }
                    );

                    context.SaveChanges();
                }
            })
        );
    }


}
