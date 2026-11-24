namespace Lab2_Final_MAUI
{
    public partial class App : Application
    {
        public App()
        {
            InitializeComponent();
            // Светлая тема: контрастные цвета одинаковы на любом ПК и телефоне
            UserAppTheme = AppTheme.Light;
        }

        protected override Window CreateWindow(IActivationState? activationState)
        {
            // Корневая страница — TabbedPage (Shell не используется, как в задаче 4)
            return new Window(new ZooTabbedPage());
        }
    }
}
