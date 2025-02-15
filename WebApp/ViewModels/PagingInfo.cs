namespace WebApp.ViewModels
{
    public class PagingInfo
    {
        public int TotalItems { get; set; }

        public int ItemsPerPage { get; set; }

        public int CurrentPage { get; set; }

        // by default, computed properties in C# do not store the value,
        // they are evaluated each time they are accessed
        public int TotalPages => (int)Math.Ceiling((decimal)this.TotalItems / this.ItemsPerPage);
    }
}
