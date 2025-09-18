using Talabat.DTOs;

namespace Talabat.Helpers
{
    public class Pagination<T>
    {
 
        public Pagination(int pageIndex, int pageSize, IReadOnlyList<T> data ,int count )
        {
            PageIndex = pageIndex;
            Pagesize = pageSize;
            Data = data;
            Count = count;
        }

        public int Pagesize { get; set; }
        public int PageIndex { get; set; }
        public int Count { get; set; }
        public IReadOnlyList<T> Data { get; set; }
    }
}
