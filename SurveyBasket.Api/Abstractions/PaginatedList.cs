namespace SurveyBasket.Api.Abstractions
{
    public class PaginatedList<T>
    {
        public PaginatedList(List<T> item ,int pageNumber,int count ,int pageSize)
        {
            Items = item ;

            PageNumber = pageNumber;

            TotalPages=(int)Math.Ceiling(count/(double)pageSize) ;


        }

        public List<T> Items { get; private set; }

        public int PageNumber { get;private set; }
        
        public int TotalPages { get; private set; }

        public bool HasPerviousPage => PageNumber > 1;

        public bool HasNextPage=> PageNumber < TotalPages;


        public static  async  Task<PaginatedList<T>> CreateAsync(IQueryable<T>source ,int pageNumber,int pageSize)
        {

            //(pageNumber-1)*pagesize 
            var count = await source.CountAsync();

          var items= await source.Skip((pageNumber-1)* pageSize).Take(pageSize).ToListAsync();
            
            return new PaginatedList<T>(items,pageNumber,count,pageSize);
        }
        
    }
}
