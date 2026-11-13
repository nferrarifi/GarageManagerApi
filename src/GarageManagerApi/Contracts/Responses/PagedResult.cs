namespace GarageManagerApi.Contracts.Responses
{
    public class PagedResult<T>
    {
        public IEnumerable<T> Items { get; set; } = new List<T>();
        public int ItemsTotal { get; set; }
        public int PageNumber { get; set; }
        public int PageSize { get; set; }
        public int PageTotal { get; set; }

        public static PagedResult<T> Create(IEnumerable<T> items, int itemsTotal, int pageNumber, int pageSize)
        {
            return new PagedResult<T>
            {
                Items = items,
                ItemsTotal = itemsTotal,
                PageNumber = pageNumber,
                PageSize = pageSize,
                PageTotal = pageSize == 0 ? 0 : (int)Math.Ceiling((double)itemsTotal / pageSize)
            };
        }
    }
}

