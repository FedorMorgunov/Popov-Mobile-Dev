using Microsoft.Maui.ApplicationModel;

namespace Ind04_Launcher_MAUI
{
    public partial class MainPage : ContentPage
    {
        // Журнал последних действий (новые записи сверху)
        readonly List<string> log = new();

        public MainPage()
        {
            InitializeComponent();
            CreatePresetButtons();
        }

        // Готовые URI: общие и зависящие от платформы
        void CreatePresetButtons()
        {
            var presets = new List<(string Title, string Uri)>
            {
                ("Сайт РЭУ", "https://www.rea.ru"),
                ("Письмо", "mailto:student@example.com?subject=Launcher%20MAUI"),
                ("Телефон", "tel:+70000000000"),
            };

            if (DeviceInfo.Current.Platform == DevicePlatform.Android)
            {
                presets.Add(("Карта", "geo:55.7273,37.6277?q=55.7273,37.6277(РЭУ)"));
                presets.Add(("SMS", "sms:+70000000000"));
            }
            else if (DeviceInfo.Current.Platform == DevicePlatform.WinUI)
            {
                presets.Add(("Калькулятор", "ms-calculator:"));
                presets.Add(("Параметры экрана", "ms-settings:display"));
                presets.Add(("Карты Windows", "bingmaps:?cp=55.7273~37.6277&lvl=16"));
            }

            // Схема, которую не обработает ни одно приложение — для проверки отказа
            presets.Add(("Несуществующая схема", "nosuchapp://test"));

            foreach (var (title, uri) in presets)
            {
                var button = new Button
                {
                    Text = title,
                    Margin = new Thickness(0, 0, 8, 8),
                    CommandParameter = uri
                };
                button.Clicked += OnPresetClicked;
                PresetsLayout.Children.Add(button);
            }
        }

        async void OnPresetClicked(object? sender, EventArgs e)
        {
            if (sender is Button { CommandParameter: string uri })
            {
                UriEntry.Text = uri;
                await TryOpenAsync(uri);
            }
        }

        // CanOpenAsync — только проверка: есть ли приложение для схемы URI
        async void OnCanOpenClicked(object? sender, EventArgs e)
        {
            if (!TryGetUri(out string uri))
                return;

            try
            {
                bool supportsUri = await Launcher.Default.CanOpenAsync(uri);
                AddLog(supportsUri ? $"CanOpen: да — {uri}" : $"CanOpen: нет приложения — {uri}");
            }
            catch (Exception ex)
            {
                AddLog($"CanOpen: ошибка — {ex.Message}");
            }
        }

        // Пример из документации: CanOpenAsync, затем OpenAsync
        async void OnOpenClicked(object? sender, EventArgs e)
        {
            if (!TryGetUri(out string uri))
                return;

            try
            {
                bool supportsUri = await Launcher.Default.CanOpenAsync(uri);

                if (supportsUri)
                {
                    await Launcher.Default.OpenAsync(uri);
                    AddLog($"Open: открыто — {uri}");
                }
                else
                {
                    AddLog($"Open: нет приложения для схемы — {uri}");
                }
            }
            catch (Exception ex)
            {
                AddLog($"Open: ошибка — {ex.Message}");
            }
        }

        async void OnTryOpenClicked(object? sender, EventArgs e)
        {
            if (TryGetUri(out string uri))
                await TryOpenAsync(uri);
        }

        // TryOpenAsync объединяет проверку и открытие в один вызов
        async Task TryOpenAsync(string uri)
        {
            try
            {
                bool launcherOpened = await Launcher.Default.TryOpenAsync(uri);
                AddLog(launcherOpened ? $"TryOpen: открыто — {uri}" : $"TryOpen: не удалось — {uri}");
            }
            catch (Exception ex)
            {
                AddLog($"TryOpen: ошибка — {ex.Message}");
            }
        }

        // Открытие файла приложением, назначенным для его типа
        async void OnOpenFileClicked(object? sender, EventArgs e)
        {
            try
            {
                // Файл пишется в подпапку sharing-root кэша: на Android только она
                // открыта через FileProvider (Platforms/Android/Resources/xml/...file_paths.xml)
                string dir = System.IO.Path.Combine(FileSystem.CacheDirectory, "sharing-root");
                Directory.CreateDirectory(dir);
                string file = System.IO.Path.Combine(dir, "note.txt");
                await System.IO.File.WriteAllTextAsync(file, FileEditor.Text ?? string.Empty);

                await Launcher.Default.OpenAsync(new OpenFileRequest
                {
                    Title = "Открыть note.txt",
                    File = new ReadOnlyFile(file)
                });
                AddLog($"File: открыт {file}");
            }
            catch (Exception ex)
            {
                AddLog($"File: ошибка — {ex.Message}");
            }
        }

        bool TryGetUri(out string uri)
        {
            uri = UriEntry.Text?.Trim() ?? string.Empty;

            if (!Uri.TryCreate(uri, UriKind.Absolute, out _))
            {
                AddLog("Введите полный URI со схемой, например https://… или mailto:…");
                return false;
            }
            return true;
        }

        void AddLog(string message)
        {
            log.Insert(0, $"{DateTime.Now:HH:mm:ss}  {message}");
            if (log.Count > 8)
                log.RemoveAt(log.Count - 1);

            LogLabel.Text = string.Join("\n", log);
        }
    }
}
