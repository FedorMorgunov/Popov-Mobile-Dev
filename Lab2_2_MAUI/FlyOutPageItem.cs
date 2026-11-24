namespace Lab2_2_MAUI
{
    public class FlyOutPageItem
    {
        public string Title { get; set; } = string.Empty;
        public string IconSource { get; set; } = string.Empty;
        public Type TargetType { get; set; } = typeof(Page);
    }
}
