using Blog.Models;
using Blog.Repositories;
using Blog.ViewModels;

namespace Blog.Services
{
    // Services/BlogService.cs
    public class BlogService
    {
        private readonly IBlogRepository _repository;

        public BlogService(IBlogRepository repository)
        {
            _repository = repository;
        }

        public async Task<IndexViewModel> GetIndexViewModelAsync(int page = 1)
        {
            var posts = await _repository.GetPostsAsync(page, 6);
            var recentPosts = await _repository.GetRecentPostsAsync(6);
            var totalPosts = await _repository.GetTotalPostsCountAsync();
            var totalPages = (int)Math.Ceiling(totalPosts / 6.0);

            var sidebarData = new SidebarData
            {
                Categories = (await _repository.GetCategoriesAsync()).ToList(),
                PopularPosts = (await _repository.GetPopularPostsAsync(5)).ToList(),
                Tags = (await _repository.GetTagsAsync()).ToList(),
                Archives = (await _repository.GetArchivesAsync()).ToList(),
                AuthorInfo = await _repository.GetAuthorAsync()
            };

            return new IndexViewModel
            {
                Posts = posts.ToList(),
                RecentPosts = recentPosts.ToList(),
                SidebarData = sidebarData,
                CurrentPage = page,
                TotalPages = totalPages,
                PageSize = 6
            };
        }

        public async Task<PostViewModel> GetPostViewModelAsync(int id)
        {
            await _repository.IncrementPostViewCountAsync(id);

            var post = await _repository.GetPostByIdAsync(id);
            var relatedPosts = await _repository.GetRelatedPostsAsync(id, post.CategoryId, 3);

            var sidebarData = new SidebarData
            {
                Categories = (await _repository.GetCategoriesAsync()).ToList(),
                PopularPosts = (await _repository.GetPopularPostsAsync(5)).ToList(),
                Tags = (await _repository.GetTagsAsync()).ToList(),
                Archives = (await _repository.GetArchivesAsync()).ToList(),
                AuthorInfo = await _repository.GetAuthorAsync()
            };

            return new PostViewModel
            {
                Post = post,
                RelatedPosts = relatedPosts.ToList(),
                SidebarData = sidebarData
            };
        }
    }
}
