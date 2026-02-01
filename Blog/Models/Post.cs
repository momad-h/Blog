namespace Blog.Models
{
    // Models/Post.cs
    public class Post
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string Slug { get; set; }
        public string Content { get; set; }
        public string Summary { get; set; }
        public string FeaturedImage { get; set; }
        public int CategoryId { get; set; }
        public string AuthorId { get; set; }
        public int ViewCount { get; set; }
        public bool IsPublished { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
        public DateTime? PublishedAt { get; set; }

        // Navigation properties
        public Category Category { get; set; }
        public Author Author { get; set; }
        public List<Tag> Tags { get; set; } = new List<Tag>();
        public List<Comment> Comments { get; set; } = new List<Comment>();
    }

    // Models/Category.cs
    public class Category
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Slug { get; set; }
        public string Description { get; set; }
        public int PostCount { get; set; }
        public DateTime CreatedAt { get; set; }

        // Navigation property
        public List<Post> Posts { get; set; } = new List<Post>();
    }

    // Models/Tag.cs
    public class Tag
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Slug { get; set; }

        // Many-to-many relationship
        public List<Post> Posts { get; set; } = new List<Post>();
    }

    // Models/Author.cs
    public class Author
    {
        public int Id { get; set; }
        public string FullName { get; set; }
        public string Bio { get; set; }
        public string Avatar { get; set; }
        public string Email { get; set; }
        public string Website { get; set; }
        public string Instagram { get; set; }
        public string Telegram { get; set; }
        public string Twitter { get; set; }
        public string Linkedin { get; set; }
        public DateTime CreatedAt { get; set; }

        // Navigation property
        public List<Post> Posts { get; set; } = new List<Post>();
    }

    // Models/Comment.cs
    public class Comment
    {
        public int Id { get; set; }
        public int PostId { get; set; }
        public string AuthorName { get; set; }
        public string AuthorEmail { get; set; }
        public string Content { get; set; }
        public bool IsApproved { get; set; }
        public DateTime CreatedAt { get; set; }

        // Navigation property
        public Post Post { get; set; }
    }

    // Models/SidebarData.cs
    public class SidebarData
    {
        public List<Category> Categories { get; set; } = new List<Category>();
        public List<Post> PopularPosts { get; set; } = new List<Post>();
        public List<Tag> Tags { get; set; } = new List<Tag>();
        public List<ArchiveMonth> Archives { get; set; } = new List<ArchiveMonth>();
        public Author AuthorInfo { get; set; }
    }

    // Models/ArchiveMonth.cs
    public class ArchiveMonth
    {
        public int Year { get; set; }
        public int Month { get; set; }
        public string PersianMonth { get; set; }
        public int PostCount { get; set; }
    }
}
