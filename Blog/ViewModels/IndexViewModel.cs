using Blog.Models;

namespace Blog.ViewModels
{
    // ViewModels/IndexViewModel.cs
    public class IndexViewModel
    {
        public List<Post> Posts { get; set; } = new List<Post>();
        public List<Post> RecentPosts { get; set; } = new List<Post>();
        public SidebarData SidebarData { get; set; }
        public int CurrentPage { get; set; } = 1;
        public int TotalPages { get; set; }
        public int PageSize { get; set; } = 6;
    }

    // ViewModels/PostViewModel.cs
    public class PostViewModel
    {
        public Post Post { get; set; }
        public Post PreviousPost { get; set; }
        public Post NextPost { get; set; }
        public List<Post> RelatedPosts { get; set; } = new List<Post>();
        public SidebarData SidebarData { get; set; }
    }
}
