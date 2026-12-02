using System.Globalization;
using Microsoft.Maui.Devices.Sensors;

namespace Ind19_Geocoding_MAUI
{
    public partial class MainPage : ContentPage
    {
        // Последняя найденная точка из п. 1 — её можно подставить в п. 2
        Location? lastLocation;

        public MainPage()
        {
            InitializeComponent();
        }

        // 1. Прямое геокодирование: адрес → координаты
        async void OnGeocodeClicked(object? sender, EventArgs e)
        {
            string address = AddressEntry.Text?.Trim() ?? string.Empty;
            if (address.Length == 0)
            {
                ShowError("Введите адрес.");
                return;
            }

            await RunAsync(async () =>
            {
                IEnumerable<Location> locations = await Geocoding.Default.GetLocationsAsync(address);
                List<Location> list = locations?.ToList() ?? new List<Location>();

                if (list.Count == 0)
                {
                    LocationsLabel.Text = "Адрес не найден.";
                    UseCoordsButton.IsVisible = false;
                    return;
                }

                lastLocation = list[0];
                var lines = list.Take(5).Select((l, i) =>
                    $"{i + 1}) широта {Format(l.Latitude)}, долгота {Format(l.Longitude)}" +
                    (l.Altitude is double alt && alt != 0 ? $", высота {alt:F0} м" : ""));

                LocationsLabel.Text = $"Найдено точек: {list.Count}\n" + string.Join("\n", lines);
                UseCoordsButton.IsVisible = true;
            });
        }

        // Перенос найденных координат в поля обратного геокодирования
        void OnUseCoordsClicked(object? sender, EventArgs e)
        {
            if (lastLocation is null)
                return;

            LatitudeEntry.Text = Format(lastLocation.Latitude);
            LongitudeEntry.Text = Format(lastLocation.Longitude);
        }

        // 2. Обратное геокодирование: координаты → адрес (Placemark)
        async void OnReverseGeocodeClicked(object? sender, EventArgs e)
        {
            if (!TryParseCoordinate(LatitudeEntry.Text, -90, 90, out double latitude) ||
                !TryParseCoordinate(LongitudeEntry.Text, -180, 180, out double longitude))
            {
                ShowError("Широта должна быть от −90 до 90, долгота — от −180 до 180.");
                return;
            }

            await RunAsync(async () =>
            {
                IEnumerable<Placemark> placemarks = await Geocoding.Default.GetPlacemarksAsync(latitude, longitude);
                Placemark? placemark = placemarks?.FirstOrDefault();

                if (placemark is null)
                {
                    PlacemarkGrid.IsVisible = false;
                    PlacemarkEmptyLabel.Text = "По этим координатам адрес не найден.";
                    PlacemarkEmptyLabel.IsVisible = true;
                    return;
                }

                ShowPlacemark(placemark);
            });
        }

        // Вывод свойств Placemark в таблицу «свойство — значение»
        void ShowPlacemark(Placemark p)
        {
            var rows = new (string Name, string? Value)[]
            {
                ("CountryName (страна)", p.CountryName),
                ("CountryCode (код страны)", p.CountryCode),
                ("AdminArea (регион)", p.AdminArea),
                ("SubAdminArea (район)", p.SubAdminArea),
                ("Locality (город)", p.Locality),
                ("SubLocality (часть города)", p.SubLocality),
                ("Thoroughfare (улица)", p.Thoroughfare),
                ("SubThoroughfare (дом)", p.SubThoroughfare),
                ("PostalCode (индекс)", p.PostalCode),
                ("FeatureName (объект)", p.FeatureName),
            };

            PlacemarkGrid.Children.Clear();
            PlacemarkGrid.RowDefinitions.Clear();

            for (int i = 0; i < rows.Length; i++)
            {
                PlacemarkGrid.RowDefinitions.Add(new RowDefinition(GridLength.Auto));

                var key = new Label { Text = rows[i].Name, Style = (Style)Application.Current!.Resources["Key"] };
                var value = new Label
                {
                    Text = string.IsNullOrWhiteSpace(rows[i].Value) ? "—" : rows[i].Value,
                    Style = (Style)Application.Current!.Resources["Value"]
                };

                PlacemarkGrid.Add(key, 0, i);
                PlacemarkGrid.Add(value, 1, i);
            }

            PlacemarkEmptyLabel.IsVisible = false;
            PlacemarkGrid.IsVisible = true;
        }

        // 3. Расстояние между двумя адресами
        async void OnDistanceClicked(object? sender, EventArgs e)
        {
            string from = FromEntry.Text?.Trim() ?? string.Empty;
            string to = ToEntry.Text?.Trim() ?? string.Empty;
            if (from.Length == 0 || to.Length == 0)
            {
                ShowError("Заполните оба адреса.");
                return;
            }

            await RunAsync(async () =>
            {
                Location? a = (await Geocoding.Default.GetLocationsAsync(from))?.FirstOrDefault();
                Location? b = (await Geocoding.Default.GetLocationsAsync(to))?.FirstOrDefault();

                if (a is null || b is null)
                {
                    DistanceLabel.Text = a is null ? "Не найден адрес «Откуда»." : "Не найден адрес «Куда».";
                    return;
                }

                double km = Location.CalculateDistance(a, b, DistanceUnits.Kilometers);
                DistanceLabel.Text = $"≈ {km:F1} км по прямой (по поверхности Земли)";
            });
        }

        // Общая обёртка: индикатор загрузки и обработка исключений службы геокодирования
        async Task RunAsync(Func<Task> action)
        {
            ErrorLabel.IsVisible = false;
            Busy.IsRunning = Busy.IsVisible = true;
            try
            {
                await action();
            }
            catch (FeatureNotSupportedException)
            {
                ShowError("Геокодирование не поддерживается на этом устройстве.");
            }
            catch (Exception ex)
            {
                string hint = DeviceInfo.Current.Platform == DevicePlatform.WinUI
                    ? " На Windows нужен ключ службы карт (MauiProgram.cs) — или запустите на Android-эмуляторе."
                    : " Проверьте подключение к интернету.";
                ShowError("Ошибка геокодирования: " + ex.Message + hint);
            }
            finally
            {
                Busy.IsRunning = Busy.IsVisible = false;
            }
        }

        // Ввод координат принимает и точку, и запятую как десятичный разделитель
        static bool TryParseCoordinate(string? text, double min, double max, out double value)
        {
            bool ok = double.TryParse((text ?? "").Trim().Replace(',', '.'),
                NumberStyles.Float, CultureInfo.InvariantCulture, out value);
            return ok && value >= min && value <= max;
        }

        static string Format(double coordinate) => coordinate.ToString("F6", CultureInfo.InvariantCulture);

        void ShowError(string message)
        {
            ErrorLabel.Text = message;
            ErrorLabel.IsVisible = true;
        }
    }
}
