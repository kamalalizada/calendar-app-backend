namespace Entity.Concrete;

public class Category
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public string? Type { get; set; } = "";

    public ICollection<EntryCategory> EntryCategories { get; set; } = new List<EntryCategory>();

}

