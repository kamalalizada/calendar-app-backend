namespace Entity.Concrete
{
    public class Entry
    {
        public int Id { get; set; }
        public DateTime Date { get; set; }
        public decimal Amount { get; set; }
        public string Type { get; set; } = ""; 
        public string Note { get; set; } = "";

        public ICollection<EntryCategory> EntryCategories { get; set; } = new List<EntryCategory>();

    }

}
