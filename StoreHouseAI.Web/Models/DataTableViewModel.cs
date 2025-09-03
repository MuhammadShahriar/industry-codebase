namespace StoreHouseAI.Web.Models
{
    public class DataTableViewModel
    {
        public string TableId { get; set; }
        public string Title { get; set; }
        public List<string> Headers { get; set; }
        public object AdditionalOptions { get; set; }
    }
}
