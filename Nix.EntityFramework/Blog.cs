namespace Nix.EntityFramework;

public class Blog
{
    public int BlogId { get; set; }
    public required string Url { get; set; }
    public List<Post> Posts { get; set; } = [];

    public override string ToString()
    {
        var posts = Posts
            .OrderBy(p => p.PostId)
            .Select(p => $"  {p}");

        return $"Blog {BlogId}: {Url}{Environment.NewLine}{string.Join(Environment.NewLine, posts)}";
    }
}
