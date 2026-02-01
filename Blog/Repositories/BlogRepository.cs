using Blog.Models;
using System.Data;

namespace Blog.Repositories
{
    // Repositories/BlogRepository.cs
    public class BlogRepository : IBlogRepository
    {
        private readonly IDbConnection _db;

        public BlogRepository(IConfiguration configuration)
        {
            _db = new SqlConnection(configuration.GetConnectionString("DefaultConnection"));
        }

        public async Task<IEnumerable<Post>> GetPostsAsync(int page = 1, int pageSize = 6)
        {
            var offset = (page - 1) * pageSize;

            var sql = @"
            SELECT p.*, c.Name as CategoryName, c.Slug as CategorySlug,
                   a.FullName as AuthorName, a.Avatar as AuthorAvatar
            FROM Posts p
            LEFT JOIN Categories c ON p.CategoryId = c.Id
            LEFT JOIN Authors a ON p.AuthorId = a.Id
            WHERE p.IsPublished = 1
            ORDER BY p.PublishedAt DESC
            OFFSET @Offset ROWS
            FETCH NEXT @PageSize ROWS ONLY";

            return await _db.QueryAsync<Post, Category, Author, Post>(sql,
                (post, category, author) =>
                {
                    post.Category = category;
                    post.Author = author;
                    return post;
                },
                new { Offset = offset, PageSize = pageSize },
                splitOn: "CategoryName,AuthorName");
        }

        public async Task<Post> GetPostByIdAsync(int id)
        {
            var sql = @"
            SELECT p.*, c.Name as CategoryName, c.Slug as CategorySlug,
                   a.FullName as AuthorName, a.Bio as AuthorBio, a.Avatar as AuthorAvatar,
                   t.Id as TagId, t.Name as TagName, t.Slug as TagSlug
            FROM Posts p
            LEFT JOIN Categories c ON p.CategoryId = c.Id
            LEFT JOIN Authors a ON p.AuthorId = a.Id
            LEFT JOIN PostTags pt ON p.Id = pt.PostId
            LEFT JOIN Tags t ON pt.TagId = t.Id
            WHERE p.Id = @Id AND p.IsPublished = 1";

            var postDictionary = new Dictionary<int, Post>();

            var result = await _db.QueryAsync<Post, Category, Author, Tag, Post>(sql,
                (post, category, author, tag) =>
                {
                    if (!postDictionary.TryGetValue(post.Id, out var currentPost))
                    {
                        currentPost = post;
                        currentPost.Category = category;
                        currentPost.Author = author;
                        postDictionary.Add(currentPost.Id, currentPost);
                    }

                    if (tag != null && !currentPost.Tags.Any(t => t.Id == tag.Id))
                    {
                        currentPost.Tags.Add(tag);
                    }

                    return currentPost;
                },
                new { Id = id },
                splitOn: "CategoryName,AuthorName,TagId");

            return postDictionary.Values.FirstOrDefault();
        }

        public async Task<IEnumerable<Post>> GetRecentPostsAsync(int count = 6)
        {
            var sql = @"
            SELECT TOP(@Count) p.*, c.Name as CategoryName, c.Slug as CategorySlug
            FROM Posts p
            LEFT JOIN Categories c ON p.CategoryId = c.Id
            WHERE p.IsPublished = 1
            ORDER BY p.PublishedAt DESC";

            return await _db.QueryAsync<Post, Category, Post>(sql,
                (post, category) =>
                {
                    post.Category = category;
                    return post;
                },
                new { Count = count },
                splitOn: "CategoryName");
        }

        public async Task<IEnumerable<Post>> GetPopularPostsAsync(int count = 5)
        {
            var sql = @"
            SELECT TOP(@Count) p.*, c.Name as CategoryName
            FROM Posts p
            LEFT JOIN Categories c ON p.CategoryId = c.Id
            WHERE p.IsPublished = 1
            ORDER BY p.ViewCount DESC, p.PublishedAt DESC";

            return await _db.QueryAsync<Post, Category, Post>(sql,
                (post, category) =>
                {
                    post.Category = category;
                    return post;
                },
                new { Count = count },
                splitOn: "CategoryName");
        }

        public async Task<IEnumerable<Category>> GetCategoriesAsync()
        {
            var sql = "SELECT * FROM Categories ORDER BY Name";
            return await _db.QueryAsync<Category>(sql);
        }

        public async Task<IEnumerable<Tag>> GetTagsAsync()
        {
            var sql = "SELECT * FROM Tags ORDER BY Name";
            return await _db.QueryAsync<Tag>(sql);
        }

        public async Task<IEnumerable<ArchiveMonth>> GetArchivesAsync()
        {
            var sql = @"
            SELECT 
                YEAR(PublishedAt) as Year,
                MONTH(PublishedAt) as Month,
                COUNT(*) as PostCount
            FROM Posts
            WHERE IsPublished = 1
            GROUP BY YEAR(PublishedAt), MONTH(PublishedAt)
            ORDER BY YEAR(PublishedAt) DESC, MONTH(PublishedAt) DESC";

            return await _db.QueryAsync<ArchiveMonth>(sql);
        }

        public async Task<Author> GetAuthorAsync(int id = 1)
        {
            var sql = "SELECT * FROM Authors WHERE Id = @Id";
            return await _db.QuerySingleOrDefaultAsync<Author>(sql, new { Id = id });
        }

        public async Task<int> GetTotalPostsCountAsync()
        {
            var sql = "SELECT COUNT(*) FROM Posts WHERE IsPublished = 1";
            return await _db.ExecuteScalarAsync<int>(sql);
        }

        public async Task<bool> IncrementPostViewCountAsync(int postId)
        {
            var sql = "UPDATE Posts SET ViewCount = ViewCount + 1 WHERE Id = @Id";
            var affectedRows = await _db.ExecuteAsync(sql, new { Id = postId });
            return affectedRows > 0;
        }

        public Task<Post> GetPostBySlugAsync(string slug)
        {
            throw new NotImplementedException();
        }

        public Task<IEnumerable<Post>> GetPostsByCategoryAsync(int categoryId, int page = 1, int pageSize = 6)
        {
            throw new NotImplementedException();
        }

        public Task<IEnumerable<Post>> GetRelatedPostsAsync(int postId, int categoryId, int count = 3)
        {
            throw new NotImplementedException();
        }

        public Task<Category> GetCategoryByIdAsync(int id)
        {
            throw new NotImplementedException();
        }

        public Task<int> GetPostsCountByCategoryAsync(int categoryId)
        {
            throw new NotImplementedException();
        }
    }
}
