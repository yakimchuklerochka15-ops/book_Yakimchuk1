using System.Collections.Generic;

namespace Book_Yakimchuk.Classes
{
    public class Genre
    {
        // Код жанра
        public int Id { get; set; }
        // Наименование жанра
        public string Name { get; set; }

        // Конструктор для жанров
        public Genre()
        {
        }

        public Genre(int Id, string Name)
        {
            this.Id = Id;
            this.Name = Name;
        }

        // Репозиторий данных
        public static List<Genre> AllGenres()
        {
            // Создаем список
            List<Genre> allGenres = new List<Genre>();
            // Заполняем список
            allGenres.Add(new Genre(1, "Современная русская литература"));
            allGenres.Add(new Genre(2, "Современные детективы"));
            allGenres.Add(new Genre(3, "Любовное фэнтези"));
            allGenres.Add(new Genre(4, "Попаданцы"));
            allGenres.Add(new Genre(5, "Юмористическое фэнтези"));
            // Возвращаем список
            return allGenres;
        }
    }
}