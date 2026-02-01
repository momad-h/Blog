using Blog.Models;

namespace Blog.Repositories
{
    // Repositories/IBlogRepository.cs
    public interface IBlogRepository
    {
        Task<IEnumerable<Post>> GetPostsAsync(int page = 1, int pageSize = 6);
        Task<Post> GetPostByIdAsync(int id);
        Task<Post> GetPostBySlugAsync(string slug);
        Task<IEnumerable<Post>> GetRecentPostsAsync(int count = 6);
        Task<IEnumerable<Post>> GetPopularPostsAsync(int count = 5);
        Task<IEnumerable<Post>> GetPostsByCategoryAsync(int categoryId, int page = 1, int pageSize = 6);
        Task<IEnumerable<Post>> GetRelatedPostsAsync(int postId, int categoryId, int count = 3);
        Task<IEnumerable<Category>> GetCategoriesAsync();
        Task<Category> GetCategoryByIdAsync(int id);
        Task<IEnumerable<Tag>> GetTagsAsync();
        Task<IEnumerable<ArchiveMonth>> GetArchivesAsync();
        Task<Author> GetAuthorAsync(int id = 1);
        Task<int> GetTotalPostsCountAsync();
        Task<int> GetPostsCountByCategoryAsync(int categoryId);
        Task<bool> IncrementPostViewCountAsync(int postId);
    }
}
