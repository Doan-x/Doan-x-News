using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.OData.Query;
using Microsoft.AspNetCore.OData.Routing.Controllers;
using ReadNewsAPI.DTOs.Request;
using ReadNewsAPI.DTOs.Response;
using ReadNewsAPI.Services;
using System.Diagnostics;
using System.Threading.Tasks;

namespace ReadNewsAPI.Controller
{
    [Route("api/[controller]")]
    [ApiController]
    public class CategoriesController : ODataController
    {
        private readonly ICategoryService _categoryService;
        private readonly NewsDbContext _context;

        public CategoriesController(ICategoryService categoryService, NewsDbContext context)
        {
            _categoryService = categoryService;
            _context = context;
        }
        [HttpGet("test")]
        public async Task<IActionResult> Test()
        {
            var stopwatch = new Stopwatch();
            stopwatch.Start();
            var data = await _context.Categories.Include(c => c.Articles).ThenInclude(a => a.Comments)
                .Select(c => new Test
                {
                    CatId =  c.Id,
                    CatName =  c.Name,
                    NumberArticles =  c.Articles.Count,
                    NumberComments =  c.Articles.SelectMany(a => a.Comments).Count(),
                }).AsNoTracking().ToListAsync();
            stopwatch.Stop();

            return Ok(
                new
                {
                    Data = data,
                    Time = stopwatch.ElapsedMilliseconds.ToString()
                }               
            );
        }


        [HttpGet("test2")]
        public async Task<IActionResult> Test2()
        {
            var stopwatch = new Stopwatch();
            stopwatch.Start();
            var data = await _context.Categories.Include(c => c.Articles).ThenInclude(a => a.Comments)
                .Select(c => new Test
                {
                    CatId = c.Id,
                    CatName = c.Name,
                    NumberArticles = c.Articles.Count,
                    NumberComments = c.Articles.Sum(a => a.Comments.Count)
                }).AsNoTracking().ToListAsync();


            return Ok(
     new
     {
         Data = data,
         Time = stopwatch.ElapsedMilliseconds.ToString()
     }
 );
        }
        [HttpGet("test3")]
        public async Task<IActionResult> Test3()
        {
            var stopwatch = new Stopwatch();
            stopwatch.Start();
            var result = await (from c in _context.Categories
                                orderby c.Id
                                select new Test
                                {
                                    CatId = c.Id,
                                    CatName = c.Name,
                                    NumberArticles = c.Articles.Count(),
                                    NumberComments = c.Articles.SelectMany(a => a.Comments).Count()
                                }).AsNoTracking()
                                .Take(20)
                                .ToListAsync();

            return Ok(
                new
                {
                    Data = result,
                    Time = stopwatch.ElapsedMilliseconds.ToString()
                }
            );
        }

        // GET: api/Categories
        [EnableQuery]
        [HttpGet("/odata/[controller]/get")]
        public async Task<IActionResult> GetCategories()
        {
            return Ok(await _categoryService.GetAllAsync());
        }
        // GET: api/Categories/5
        [HttpGet("{id}")]
        public async Task<ActionResult> GetCategory(int id)
        {
            var category = await _categoryService.GetByIdAsync(id);

            if (category == null)
            {
                return NotFound();
            }

            return Ok(category);
        }

        // PUT: api/Categories/5
        [HttpPut("{id}")]
        public async Task<IActionResult> PutCategory(int id, CategoryRequest category)
        {

            await _categoryService.UpdateAsync(category, id);

            return Ok($"Update category with id {id} successful");
        }

        // POST: api/Categories
        [HttpPost]
        public async Task<ActionResult> PostCategory(CategoryRequest category)
        {
            var result =  await _categoryService.AddAsync(category);

            return Ok(new {Id= result , category.Name });
        }

        // DELETE: api/Categories/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteCategory(int id)
        {
            await _categoryService.DeleteAsync(id);

            return Ok($"Delete category with id {id} successful");
        }

    }

}

public class Test
{
    public int CatId { get; set; }
    public string? CatName { get; set; }
    public int? NumberArticles { get; set; }
    public int? NumberComments { get; set; }
}
