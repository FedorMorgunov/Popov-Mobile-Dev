namespace Lab2_5_MAUI
{
    public class Animal
    {
        public string Name { get; set; } = string.Empty;
        public string Location { get; set; } = string.Empty;
        public string Details { get; set; } = string.Empty;
        public string Foto { get; set; } = string.Empty;

        public override string ToString()
        {
            return Name;
        }
    }
}
