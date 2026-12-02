namespace Ind13_DeviceInfo_MAUI
{
    public partial class App : Application
    {
        public App()
        {
            InitializeComponent();
            // Светлая тема: одинаковые цвета на любом ПК и телефоне
            UserAppTheme = AppTheme.Light;
        }

        protected override Window CreateWindow(IActivationState? activationState)
        {
            // Одна страница MainPage внутри NavigationPage (заголовок в цветной панели)
            return new Window(new NavigationPage(new MainPage()));
        }
    }
}
