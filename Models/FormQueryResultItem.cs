namespace MyDashboardApp.Models
{
    public class FormQueryResultItem
    {
        public Guid Id { get; set; }
        public string? FormNo { get; set; }
        public string? FormType { get; set; }
        public string? Status { get; set; }
        public DateTime CreatedDate { get; set; }
    }
}