using CrudTest.Domain.Entities;

namespace CrudTest.Domain.Dtos
{
    public class FilterCategoriesDto
    {
        public string? Search { get; set; }

        public int TakeCount { get; set; } = 10;

        public int PageId { get; set; } = 1;
    }

    public class FilterCategoriesResultDto
    {
        public List<Category> Items { get; set; } = null!;

        public int StartPage { get; set; }

        public int EndPage { get; set; }

        public int TotalItemsCount { get; set; }

        public int PageId { get; set; }
    }
}
