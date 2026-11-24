namespace Lab2_Final_MAUI
{
    /// <summary>
    /// Модель животного: поля из класса Animal (задача 5)
    /// плюс систематика Family / Genus (задача 4).
    /// </summary>
    public class ZooAnimal
    {
        public string Name { get; set; } = string.Empty;
        public string Location { get; set; } = string.Empty;
        public string Details { get; set; } = string.Empty;
        public string Foto { get; set; } = string.Empty;
        public string Family { get; set; } = string.Empty;
        public string Genus { get; set; } = string.Empty;

        public override string ToString() => Name;
    }

    /// <summary>Вольер = одна вкладка TabbedPage.</summary>
    public class AnimalGroup
    {
        public string Title { get; set; } = string.Empty;
        public string Icon { get; set; } = string.Empty;
        public string PageColor { get; set; } = "#FFFFFF";
        public List<ZooAnimal> Animals { get; set; } = new();
    }
}
