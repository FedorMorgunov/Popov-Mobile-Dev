using Microsoft.Maui.Devices.Sensors;

namespace Ind15_Barometer_MAUI
{
    public partial class MainPage : ContentPage
    {
        // 1 гПа = 0,750062 мм рт. ст.
        const double MmHgPerHectopascal = 0.750062;
        // Стандартное давление на уровне моря, гПа
        const double SeaLevelPressure = 1013.25;

        int readingsCount;
        double minPressure = double.MaxValue;
        double maxPressure = double.MinValue;

        public MainPage()
        {
            InitializeComponent();

            // Варианты скорости опроса датчика (перечисление SensorSpeed)
            SpeedPicker.ItemsSource = Enum.GetNames(typeof(SensorSpeed));
            SpeedPicker.SelectedItem = nameof(SensorSpeed.UI);

            UpdateStatus();
        }

        // Кнопка «Включить / Выключить барометр» — аналог метода ToggleBarometer из документации
        void OnToggleClicked(object? sender, EventArgs e)
        {
            ErrorLabel.IsVisible = false;

            try
            {
                if (!Barometer.Default.IsSupported)
                {
                    ShowError("На этом устройстве нет барометра (IsSupported = false). " +
                              "Запустите приложение на Android-эмуляторе или телефоне.");
                    return;
                }

                if (!Barometer.Default.IsMonitoring)
                {
                    // Включить барометр
                    var speed = Enum.Parse<SensorSpeed>((string)SpeedPicker.SelectedItem);
                    Barometer.Default.ReadingChanged += Barometer_ReadingChanged;
                    Barometer.Default.Start(speed);
                }
                else
                {
                    // Выключить барометр
                    Barometer.Default.Stop();
                    Barometer.Default.ReadingChanged -= Barometer_ReadingChanged;
                }
            }
            catch (FeatureNotSupportedException)
            {
                ShowError("Датчик давления не поддерживается на этом устройстве.");
            }
            catch (Exception ex)
            {
                ShowError("Ошибка датчика: " + ex.Message);
            }

            UpdateStatus();
        }

        // Обработчик события ReadingChanged: вызывается при старте мониторинга и при каждом изменении давления
        void Barometer_ReadingChanged(object? sender, BarometerChangedEventArgs e)
        {
            double pressure = e.Reading.PressureInHectopascals;

            // При скоростях Game и Fastest событие может прийти не в UI-потоке
            MainThread.BeginInvokeOnMainThread(() => ShowReading(pressure));
        }

        void ShowReading(double pressure)
        {
            readingsCount++;
            minPressure = Math.Min(minPressure, pressure);
            maxPressure = Math.Max(maxPressure, pressure);

            PressureLabel.Text = $"{pressure:F2} гПа";
            MmHgLabel.Text = $"{pressure * MmHgPerHectopascal:F1} мм рт. ст.";
            WeatherLabel.Text = DescribeWeather(pressure);
            AltitudeLabel.Text = $"Высота над уровнем моря по барометрической формуле: ≈ {EstimateAltitude(pressure):F0} м";

            CountLabel.Text = readingsCount.ToString();
            MinLabel.Text = minPressure.ToString("F2");
            MaxLabel.Text = maxPressure.ToString("F2");
        }

        // Шкала классического барометра-анероида
        static string DescribeWeather(double pressure) => pressure switch
        {
            < 980 => "Буря",
            < 1000 => "Дождь",
            < 1020 => "Переменно",
            < 1040 => "Ясно",
            _ => "Великая сушь"
        };

        // Международная барометрическая формула: h = 44330 · (1 − (p / p0)^(1/5,255))
        static double EstimateAltitude(double pressure) =>
            44330 * (1 - Math.Pow(pressure / SeaLevelPressure, 1 / 5.255));

        void OnResetClicked(object? sender, EventArgs e)
        {
            readingsCount = 0;
            minPressure = double.MaxValue;
            maxPressure = double.MinValue;
            CountLabel.Text = "0";
            MinLabel.Text = "—";
            MaxLabel.Text = "—";
        }

        void UpdateStatus()
        {
            bool supported = Barometer.Default.IsSupported;
            bool monitoring = Barometer.Default.IsMonitoring;

            SupportedLabel.Text = supported ? "Да" : "Нет";
            SupportedLabel.TextColor = supported ? Colors.Green : Colors.Red;
            MonitoringLabel.Text = monitoring ? "Включён" : "Выключен";
            MonitoringLabel.TextColor = monitoring ? Colors.Green : Colors.Gray;

            ToggleButton.Text = monitoring ? "Выключить барометр" : "Включить барометр";
            // Скорость можно менять только при выключенном датчике
            SpeedPicker.IsEnabled = !monitoring;
        }

        void ShowError(string message)
        {
            ErrorLabel.Text = message;
            ErrorLabel.IsVisible = true;
        }

        // При уходе со страницы датчик останавливается, чтобы не расходовать батарею
        protected override void OnDisappearing()
        {
            base.OnDisappearing();
            if (Barometer.Default.IsMonitoring)
            {
                Barometer.Default.Stop();
                Barometer.Default.ReadingChanged -= Barometer_ReadingChanged;
                UpdateStatus();
            }
        }
    }
}
