using System.Collections.Generic;
using System.Xml.Serialization;

namespace Book_Yakimchuk.Classes
{
    // Данные для сохранения книг
    [XmlRoot("BookData")]
    public class BookData
    {
        public List<Author> Authors { get; set; }
        public List<Genre> Genres { get; set; }
        public List<Book> Books { get; set; }

        public BookData()
        {
            Authors = new List<Author>();
            Genres = new List<Genre>();
            Books = new List<Book>();
        }
    }
}