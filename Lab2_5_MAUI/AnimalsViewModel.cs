using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Windows.Input;

namespace Lab2_5_MAUI
{
    public class AnimalsViewModel : INotifyPropertyChanged
    {
        public ObservableCollection<Animal> Animals { get; private set; } =
            new ObservableCollection<Animal>();

        public AnimalsViewModel()
        {
            AddAnimals();
        }

        void AddAnimals()
        {
            Animals.Add(new Animal
            {
                Name = "Американский чёрный медведь",
                Location = "Северная Америка",
                Details = "Самый распространённый вид медведей в мире",
                Foto = "schwarzbear.png"
            });
            Animals.Add(new Animal
            {
                Name = "Бурый медведь (гризли)",
                Location = "Северная Евразия и Северная Америка",
                Details = "Уступает по размерам полярному медведю",
                Foto = "brownbear.png"
            });
            Animals.Add(new Animal
            {
                Name = "Полярный медведь",
                Location = "Арктика",
                Details = "Обитает в основном за Полярным кругом",
                Foto = "polarbear.png"
            });
            Animals.Add(new Animal
            {
                Name = "Абиссинская кошка",
                Location = "Эфиопия",
                Details = "Короткошёрстная кошка с тигровым окрасом",
                Foto = "abissincat.png"
            });
            Animals.Add(new Animal
            {
                Name = "Бенгальская кошка",
                Location = "Азия",
                Details = "Гибрид азиатских леопардовых кошек",
                Foto = "bengalcat.png"
            });
            Animals.Add(new Animal
            {
                Name = "Кошка скоттиш-фолд",
                Location = "Шотландия",
                Details = "Уши загибаются вперёд и вниз к голове",
                Foto = "scfoldcat.png"
            });
        }

        #region INotifyPropertyChanged
        public event PropertyChangedEventHandler? PropertyChanged;

        void OnPropertyChanged([CallerMemberName] string? propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
        #endregion
    }
}
