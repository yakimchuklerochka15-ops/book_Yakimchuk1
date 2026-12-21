using System.Collections.Generic;

namespace Book_Yakimchuk.Classes
{
    public class Author
    {
        // Код автора
        public int Id { get; set; }
        // ФИО автора
        public string FIO { get; set; }

        // Конструктор автора
        public Author()
        {
        }

        public Author(int Id, string FIO)
        {
            this.Id = Id;
            this.FIO = FIO;
        }

        // Репозиторий авторов
        public static List<Author> AllAuthors()
        {
            // Создаем список авторов
            List<Author> allAuthors = new List<Author>();
            // Заполняем список
            allAuthors.Add(new Author(1, "Виктор Пелевин"));
            allAuthors.Add(new Author(2, "Александра Маринина"));
            allAuthors.Add(new Author(3, "Ольга Герр"));
            // Возвращаем список
            return allAuthors;
        }
    }
}