using System.Text;
using Microsoft.Maui.Devices;

namespace Ind13_DeviceInfo_MAUI
{
    public partial class MainPage : ContentPage
    {
        // Текст отчёта для кнопки «Копировать отчёт»
        string reportText = string.Empty;

        public MainPage()
        {
            InitializeComponent();
            ReadDeviceInfo();
        }

        // Чтение всех свойств IDeviceInfo (аналог метода ReadDeviceInfo из документации)
        void ReadDeviceInfo()
        {
            IDeviceInfo info = DeviceInfo.Current;

            bool isVirtual = info.DeviceType switch
            {
                DeviceType.Physical => false,
                DeviceType.Virtual => true,
                _ => false
            };

            var rows = new (string Name, string Value)[]
            {
                ("Model (модель)", info.Model),
                ("Manufacturer (производитель)", info.Manufacturer),
                ("Name (имя устройства)", info.Name),
                ("VersionString (версия ОС)", info.VersionString),
                ("Version (System.Version)", info.Version.ToString()),
                ("Platform (платформа)", info.Platform.ToString()),
                ("Idiom (форм-фактор)", info.Idiom.ToString()),
                ("DeviceType (тип)", info.DeviceType.ToString()),
            };

            FillGrid(rows);

            // Сводка вверху страницы
            SummaryTitle.Text = $"{DescribeIdiom(info.Idiom)} · {DescribePlatform(info.Platform)}";
            SummaryText.Text = $"{info.Manufacturer} {info.Model}, ОС {info.VersionString}";

            // Проверки, показанные в документации
            PlatformCheckLabel.Text = IsAndroid()
                ? "✔ Приложение запущено на Android"
                : $"✘ Это не Android, а {DescribePlatform(info.Platform)}";
            IdiomCheckLabel.Text = PrintIdiom();
            VirtualCheckLabel.Text = isVirtual
                ? "Устройство виртуальное (эмулятор / симулятор)"
                : "Устройство физическое";

            // Текстовый отчёт (StringBuilder, как в примере документации)
            var sb = new StringBuilder();
            foreach (var row in rows)
                sb.AppendLine($"{row.Name}: {row.Value}");
            sb.AppendLine($"Virtual device? {isVirtual}");
            reportText = sb.ToString();

            StatusLabel.Text = $"Обновлено: {DateTime.Now:HH:mm:ss}";
        }

        // Заполнение таблицы «свойство — значение»
        void FillGrid((string Name, string Value)[] rows)
        {
            PropertiesGrid.Children.Clear();
            PropertiesGrid.RowDefinitions.Clear();

            for (int i = 0; i < rows.Length; i++)
            {
                PropertiesGrid.RowDefinitions.Add(new RowDefinition(GridLength.Auto));

                var key = new Label { Text = rows[i].Name, Style = (Style)Application.Current!.Resources["Key"] };
                var value = new Label
                {
                    Text = string.IsNullOrWhiteSpace(rows[i].Value) ? "—" : rows[i].Value,
                    Style = (Style)Application.Current!.Resources["Value"]
                };

                PropertiesGrid.Add(key, 0, i);
                PropertiesGrid.Add(value, 1, i);
            }
        }

        // Пример из документации: проверка платформы
        static bool IsAndroid() =>
            DeviceInfo.Current.Platform == DevicePlatform.Android;

        // Пример из документации: определение форм-фактора
        static string PrintIdiom()
        {
            if (DeviceInfo.Current.Idiom == DeviceIdiom.Desktop)
                return "The current device is a desktop — настольный компьютер";
            else if (DeviceInfo.Current.Idiom == DeviceIdiom.Phone)
                return "The current device is a phone — телефон";
            else if (DeviceInfo.Current.Idiom == DeviceIdiom.Tablet)
                return "The current device is a Tablet — планшет";
            else
                return $"Форм-фактор: {DeviceInfo.Current.Idiom}";
        }

        // DevicePlatform — не перечисление, а структура, поэтому сравнение через if
        static string DescribePlatform(DevicePlatform platform)
        {
            if (platform == DevicePlatform.Android) return "Android";
            if (platform == DevicePlatform.iOS) return "iOS";
            if (platform == DevicePlatform.MacCatalyst) return "Mac Catalyst";
            if (platform == DevicePlatform.macOS) return "macOS";
            if (platform == DevicePlatform.WinUI) return "Windows (WinUI)";
            if (platform == DevicePlatform.tvOS) return "tvOS";
            if (platform == DevicePlatform.watchOS) return "watchOS";
            if (platform == DevicePlatform.Tizen) return "Tizen";
            return "неизвестная платформа";
        }

        static string DescribeIdiom(DeviceIdiom idiom)
        {
            if (idiom == DeviceIdiom.Phone) return "Телефон";
            if (idiom == DeviceIdiom.Tablet) return "Планшет";
            if (idiom == DeviceIdiom.Desktop) return "Компьютер";
            if (idiom == DeviceIdiom.TV) return "Телевизор";
            if (idiom == DeviceIdiom.Watch) return "Часы";
            return "Неизвестное устройство";
        }

        void OnRefreshClicked(object? sender, EventArgs e) => ReadDeviceInfo();

        async void OnCopyClicked(object? sender, EventArgs e)
        {
            await Clipboard.Default.SetTextAsync(reportText);
            StatusLabel.Text = "Сведения скопированы в буфер обмена";
        }
    }
}
