namespace Lab2_Final_MAUI
{
    public partial class AnimalPage : ContentPage
    {
        const double MinScale = 0.5;
        const double MaxScale = 2.0;

        public AnimalPage(AnimalGroup group)
        {
            InitializeComponent();

            Title = group.Title;
            IconImageSource = group.Icon;
            BackgroundColor = Color.FromArgb(group.PageColor);

            BindableLayout.SetItemsSource(thumbs, group.Animals);
            Select(group.Animals[0]);
        }

        void Select(ZooAnimal animal)
        {
            // Все привязки страницы ({Binding Name}, {Binding Foto} ...) берут данные отсюда
            BindingContext = animal;
            img.Scale = 1;
        }

        void OnThumbTapped(object? sender, TappedEventArgs e)
        {
            if (sender is BindableObject { BindingContext: ZooAnimal animal })
            {
                Select(animal);
            }
        }

        void OnPlus(object? sender, EventArgs e)
        {
            img.Scale = Math.Min(img.Scale + 0.1, MaxScale);
        }

        void OnMinus(object? sender, EventArgs e)
        {
            img.Scale = Math.Max(img.Scale - 0.1, MinScale);
        }

        void OnReset(object? sender, EventArgs e)
        {
            img.Scale = 1;
        }
    }
}
