namespace LabShared
{
    /// <summary>
    /// Данные команды. Файл подключён ссылкой (Link) в проекты Lab1 и в итоговое
    /// приложение Lab2_Final_MAUI, поэтому правка здесь меняет ФИО и группу сразу везде.
    /// В XAML значения выводятся через расширение разметки x:Static.
    /// </summary>
    public static class TeamInfo
    {
        // Команда «Звёздочки». TODO: добавьте инициалы участников — «Фамилия И.О.»
        public static string[] MemberNames => new[]
        {
            "Моргунов Ф.",
            "Исмаилова",
            "Катаргин",
            "Тагиров",
        };

        public static string GroupNumber => "15.27Д-БИ06/25м";

        public static string Group => "Группа: " + GroupNumber;

        /// <summary>ФИО в столбик (баннер Lab1).</summary>
        public static string Members => string.Join("\n", MemberNames);

        /// <summary>ФИО в одну строку через запятую (баннер Lab2).</summary>
        public static string MembersInline => string.Join(", ", MemberNames);
    }
}
