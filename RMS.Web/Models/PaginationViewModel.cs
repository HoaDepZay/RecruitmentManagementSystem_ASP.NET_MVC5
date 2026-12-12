namespace RMS.Web.Models
{
    public class PaginationViewModel
    {
        public int CurrentPage { get; set; } = 1;
        public int TotalPages { get; set; } = 1;
        public int TotalItems { get; set; }
        public int PageSize { get; set; } = 12;
        public string AccentColor { get; set; } = "blue"; // "blue", "indigo", "emerald"
        public string PageParamName { get; set; } = "page";
    }
}
