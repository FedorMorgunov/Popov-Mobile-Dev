namespace Lab2_3_MAUI
{
    public partial class App : Application
    {
        public App()
        {
            InitializeComponent();
            // Светлая тема, чтобы цвета из заданий выглядели одинаково на любом ПК
            UserAppTheme = AppTheme.Light;
        }

        protected override Window CreateWindow(IActivationState? activationState)
        {
            return new Window(new NavigationPage(new Page1Xaml()));
        }
    }
}
