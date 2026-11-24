namespace Lab2_1_MAUI
{
    public partial class MainPage : ContentPage
    {
        int count = 0;

        public MainPage()
        {
            InitializeComponent();
        }

        private void OnPlus(object? sender, EventArgs e)
        {
            img.Scale = img.Scale + 0.1;
        }

        private void OnMinus(object? sender, EventArgs e)
        {
            img.Scale = img.Scale - 0.1;
        }
    }
}
