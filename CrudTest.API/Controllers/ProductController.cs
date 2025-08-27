using CrudTest.API.Context;
using CrudTest.Domain.Dtos;
using CrudTest.Domain.Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CrudTest.API.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class ProductController : ControllerBase
    {
        #region constructor

        private readonly AppDbContext _context;
        public ProductController(AppDbContext context)
        {
            this._context = context;
        }

        #endregion

        #region list

        [HttpGet("list")]
        public async Task<IActionResult> List([FromQuery]FilterProductsDto filter)
        {
            IQueryable<Product> query = _context
                .Products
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
            return Ok(new FilterProductsResultDto()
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
            Product? product = await _context
                .Products.FindAsync(id);
            if (product is null) return NotFound();
            return Ok(product);
        }

        #endregion

        #region create

        [HttpPost("create")]
        public async Task<IActionResult> Create(Product product)
        {
            if (!ModelState.IsValid) return BadRequest("invalid data");
            if (await _context
                .Products
                .AnyAsync(a => a.Name == product.Name.Trim())) return BadRequest("a product with this name exists");
            await _context.Products.AddAsync(product);
            await _context.SaveChangesAsync();
            return Ok("Product created succesfully!");
        }

        #endregion

        #region update

        [HttpPost("update")]
        public async Task<IActionResult> Update(Product product)
        {
            if (!ModelState.IsValid) return BadRequest("invalid data");
            if (await _context
                .Products
                .AnyAsync(a => a.Name == product.Name.Trim() && a.Id != product.Id)) return BadRequest("a product with this name exists");
            if (!await _context
                .Categories
                .AnyAsync(a => a.Id == product.CategoryId)) return NotFound();
            Product? currentProduct = await _context
                .Products
                .FindAsync(product.Id);
            if (currentProduct is null) return NotFound();
            currentProduct.Name = product.Name;
            currentProduct.CategoryId = product.CategoryId;
            _context.Products.Update(currentProduct);
            await _context.SaveChangesAsync();
            return Ok("Product created succesfully!");
        }

        #endregion

        #region delete

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            Product? product = await _context
                .Products
                .FindAsync(id);
            if (product is null) return NotFound();
            product.IsDelete = true;
            _context.Products.Update(product);
            await _context.SaveChangesAsync();
            return Ok("product deleted successfully");
        }

        #endregion

        #region delete range

        [HttpPost("deleteRange")]
        public async Task<IActionResult> DeleteRange(List<int> ids)
        {
            int deletedCount = 0;
            foreach (var id in ids)
            {
                Product? product = await _context
                .Products
                .FindAsync(id);
                if (product is null) continue;
                product.IsDelete = true;
                _context.Products.Update(product);
            }
            await _context.SaveChangesAsync();
            return Ok($"{deletedCount} items deleted");
        }

        #endregion
    }
}
