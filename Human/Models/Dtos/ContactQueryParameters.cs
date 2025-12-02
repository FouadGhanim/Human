namespace Human.Models.Dtos
{
    public class ContactQueryParameters
    {
        public string? Search { get; set; }
        public string? ContactType { get; set; }
        public string? Status { get; set; }
        public DateTime? From { get; set; }
        public DateTime? To { get; set; }
        public string? SortBy { get; set; } = "ContactDate";
        public bool SortDesc { get; set; } = true;
        public int? Page { get; set; } = 1;
        public int? PageSize { get; set; } = 10;
    }
}
