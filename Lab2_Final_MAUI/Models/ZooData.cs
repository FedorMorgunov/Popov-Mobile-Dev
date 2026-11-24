namespace Lab2_Final_MAUI
{
    public static class ZooData
    {
        public static List<AnimalGroup> Groups { get; } = new()
        {
            new AnimalGroup
            {
                Title = "Медведи",
                Icon = "paw.png",
                PageColor = "#E0F2FE",
                Animals =
                {
                    new ZooAnimal { Name = "Американский чёрный медведь", Location = "Северная Америка",
                        Details = "Самый распространённый вид медведей в мире",
                        Foto = "schwarzbear.png", Family = "Ursidae", Genus = "Ursus" },
                    new ZooAnimal { Name = "Бурый медведь (гризли)", Location = "Северная Евразия и Северная Америка",
                        Details = "Уступает по размерам полярному медведю",
                        Foto = "brownbear.png", Family = "Ursidae", Genus = "Ursus" },
                    new ZooAnimal { Name = "Полярный медведь", Location = "Арктика",
                        Details = "Обитает в основном за Полярным кругом",
                        Foto = "polarbear.png", Family = "Ursidae", Genus = "Ursus" },
                }
            },
            new AnimalGroup
            {
                Title = "Кошачьи",
                Icon = "cat.png",
                PageColor = "#FEF3C7",
                Animals =
                {
                    new ZooAnimal { Name = "Рысь", Location = "Евразия и Северная Америка",
                        Details = "Дикая кошка с кисточками на ушах",
                        Foto = "linx.png", Family = "Felidae", Genus = "Lynx" },
                    new ZooAnimal { Name = "Абиссинская кошка", Location = "Эфиопия",
                        Details = "Короткошёрстная кошка с тигровым окрасом",
                        Foto = "abissincat.png", Family = "Felidae", Genus = "Felis" },
                    new ZooAnimal { Name = "Бенгальская кошка", Location = "Азия",
                        Details = "Гибрид азиатских леопардовых кошек",
                        Foto = "bengalcat.png", Family = "Felidae", Genus = "Felis" },
                    new ZooAnimal { Name = "Кошка скоттиш-фолд", Location = "Шотландия",
                        Details = "Уши загибаются вперёд и вниз к голове",
                        Foto = "scfoldcat.png", Family = "Felidae", Genus = "Felis" },
                }
            },
            new AnimalGroup
            {
                Title = "Приматы",
                Icon = "monkeyicon.png",
                PageColor = "#DCFCE7",
                Animals =
                {
                    new ZooAnimal { Name = "Шимпанзе", Location = "Экваториальная Африка",
                        Details = "Подсемейство Homininae, триба Panini",
                        Foto = "shimpanzee.png", Family = "Hominidae", Genus = "Pan" },
                    new ZooAnimal { Name = "Орангутан", Location = "Калимантан и Суматра",
                        Details = "Подсемейство Ponginae",
                        Foto = "orangutan.png", Family = "Hominidae", Genus = "Pongo" },
                    new ZooAnimal { Name = "Тамарин", Location = "Южная и Центральная Америка",
                        Details = "Мелкая обезьяна Нового Света",
                        Foto = "tamarin.png", Family = "Callitrichidae", Genus = "Saguinus" },
                }
            },
        };
    }
}
