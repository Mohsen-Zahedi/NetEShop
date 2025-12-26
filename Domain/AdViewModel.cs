namespace NetEShop.Models
{
    public class AdViewModel
    {
        public int ID { get; set; }
        public string Title { get; set; }
        public long Price { get; set; }
        public string Descrtion { get; set; }
        public string Date { get; set; }
        public string Pic { get; set; }
        public string Category { get; set; }
        public int IDCategory { get; set; }
        public string Userid { get; set; }
        public string NameFamily { get; set; }
        public bool IsActive { get; set; }
    }
}
