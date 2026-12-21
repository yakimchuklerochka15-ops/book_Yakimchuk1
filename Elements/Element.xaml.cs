using System.Windows.Controls;

namespace Book_Yakimchuk.Elements
{
    // Логика взаимодействия для Element.xaml
    public partial class Element : UserControl
    {
        public Element(Classes.Book Book)
        {
            InitializeComponent();
            // В поле наименование прописываем данные
            tbName.Text = $"Наименование: {Book.Name} ({Book.Year} г.)";
            // В поле жанры прописываем данные
            tbGenre.Text = $"Жанр: {Book.ToGenres()}";
            // В поле авторы прописываем данные
            tbAuthor.Text = $"Автор: {Book.ToAuthors()}";
        }
    }
}