using Blog.Services;
using Blog.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Blog.Pages
{
    // Pages/Index.cshtml.cs
    public class IndexModel : PageModel
    {
        private readonly BlogService _blogService;

        public IndexModel(BlogService blogService)
        {
            _blogService = blogService;
        }

        public IndexViewModel ViewModel { get; set; }

        public async Task OnGetAsync(int page = 1)
        {
            ViewModel = await _blogService.GetIndexViewModelAsync(page);
        }
    }
}
