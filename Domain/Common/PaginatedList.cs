namespace Domain.Common
{
    public class PaginatedList<T>
    {
        public PaginatedList(List<T> items, int count)
        {
            TotalCount = count;
            Items = items;
        }

        public List<T> Items { get; }
        public int TotalCount { get; }
    }
}
