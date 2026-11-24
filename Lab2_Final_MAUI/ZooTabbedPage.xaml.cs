namespace Lab2_Final_MAUI
{
    public partial class ZooTabbedPage : TabbedPage
    {
        public ZooTabbedPage()
        {
            InitializeComponent();

            foreach (var group in ZooData.Groups)
            {
                Children.Add(new AnimalPage(group));
            }
        }
    }
}
