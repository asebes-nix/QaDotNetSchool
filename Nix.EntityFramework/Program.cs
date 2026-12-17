using Microsoft.EntityFrameworkCore;
using Nix.EntityFramework;

using (var db = new BloggingContext())
{
    db.Database.EnsureDeleted();
    db.Database.EnsureCreated();

    var blog = new Blog
    {
        Url = "https://nix-qa-automation-school.blog",
        Posts =
        [
            new Post { Title = "RestSharp API testing", Content = "Sending requests and validating JSON responses." },
            new Post { Title = "NUnit Constraint model", Content = "Why Assert.That() beats the Classic model." },
            new Post { Title = "Entity Framework for test data", Content = "Seeding and cleaning test data without raw SQL." }
        ]
    };

    db.Blogs.Add(blog);
    db.SaveChanges();
}

PrintBlogs("Data after adding:");

using (var db = new BloggingContext())
{
    var postToEdit = db.Posts.Find(1);

    if (postToEdit is not null)
    {
        postToEdit.Title = "RestSharp API testing with NUnit";
        postToEdit.Content = "API requests asserted with the Constraint model.";
    }

    var postToDelete = db.Posts.Find(2);

    if (postToDelete is not null)
    {
        db.Posts.Remove(postToDelete);
    }

    db.SaveChanges();
}

PrintBlogs("\nData after editing and deleting:");

static void PrintBlogs(string header)
{
    using var db = new BloggingContext();

    Console.WriteLine(header);

    foreach (var blog in db.Blogs.Include(b => b.Posts))
    {
        Console.WriteLine(blog);
    }
}
