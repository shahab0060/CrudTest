using CrudTest.API.Context;
using CrudTest.Domain.Dtos;
using CrudTest.Domain.Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CrudTest.API.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class CategoryController : ControllerBase
    {
        #region constructor

        private readonly AppDbContext _context;
        public CategoryController(AppDbContext context)
        {
            this._context = context;
        }

        #endregion

        #region list

        [HttpGet("list")]
        public async Task<IActionResult> List([FromQuery]FilterCategoriesDto filter)
        {
            IQueryable<Category> query = _context
                .Categories
                .AsQueryable();
            if (string.IsNullOrEmpty(filter.Search))
                query = query.Where(a => EF.Functions.Like(a.Name, $"%{filter.Search}%"));
            int totalCount = await query.CountAsync();
            query = query
                .Skip(filter.PageId - 1 * filter.TakeCount)
                .Take(filter.TakeCount);
            int pageCount = totalCount / filter.TakeCount;
            if (filter.PageId > pageCount) filter.PageId = pageCount;
            if (pageCount * filter.TakeCount < totalCount)
                pageCount++;
            return Ok(new FilterCategoriesResultDto()
            {
                Items = await query.ToListAsync(),
                TotalItemsCount = totalCount,
                StartPage = 1,
                EndPage = pageCount,
                PageId = filter.PageId
            });
        }

        #endregion

        #region detail

        [HttpGet("{id}")]
        public async Task<IActionResult> Detail(int id)
        {
            Category? Category = await _context
                .Categories.FindAsync(id);
            if (Category is null) return NotFound();
            return Ok(Category);
        }

        #endregion

        #region create

        [HttpPost("create")]
        public async Task<IActionResult> Create(Category Category)
        {
            if (!ModelState.IsValid) return BadRequest("invalid data");
            if (await _context
                .Categories
                .AnyAsync(a => a.Name == Category.Name.Trim())) return BadRequest("a Category with this name exists");
            await _context.Categories.AddAsync(Category);
            await _context.SaveChangesAsync();
            return Ok("Category created succesfully!");
        }

        #endregion

        #region update

        [HttpPost("update")]
        public async Task<IActionResult> Update(Category Category)
        {
            if (!ModelState.IsValid) return BadRequest("invalid data");
            if (await _context
                .Categories
                .AnyAsync(a => a.Name == Category.Name.Trim() && a.Id != Category.Id)) return BadRequest("a Category with this name exists");

            Category? currentCategory = await _context
                .Categories
                .FindAsync(Category.Id);
            if (currentCategory is null) return NotFound();
            currentCategory.Name = Category.Name;
            _context.Categories.Update(currentCategory);
            await _context.SaveChangesAsync();
            return Ok("Category created succesfully!");
        }

        #endregion

        #region delete

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            Category? Category = await _context
                .Categories
                .FindAsync(id);
            if (Category is null) return NotFound();
            Category.IsDelete = true;
            _context.Categories.Update(Category);
            await _context.SaveChangesAsync();
            return Ok("Category deleted successfully");
        }

        #endregion

        #region delete range

        [HttpPost("deleteRange")]
        public async Task<IActionResult> DeleteRange(List<int> ids)
        {
            int deletedCount = 0;
            foreach (var id in ids)
            {
                Category? Category = await _context
                .Categories
                .FindAsync(id);
                if (Category is null) continue;
                Category.IsDelete = true;
                _context.Categories.Update(Category);
            }
            await _context.SaveChangesAsync();
            return Ok($"{deletedCount} items deleted");
        }

        #endregion
    }
}
