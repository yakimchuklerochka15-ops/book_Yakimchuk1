using System;
using System.Collections.Generic;
using System.IO;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Xml.Serialization;
using Microsoft.Win32;

namespace Book_Yakimchuk
{
    public partial class MainWindow : Window
    {
        // Все авторы
        List<Classes.Author> AllAuthors = Classes.Author.AllAuthors();
        // Все жанры
        List<Classes.Genre> AllGenres = Classes.Genre.AllGenres();
        // Все книги
        List<Classes.Book> AllBooks = Classes.Book.AllBook();

        public MainWindow()
        {
            InitializeComponent();

            AddAuthors();
            AddGenres();
            AddYears();
            // Создаем книги на UI
            CreateUI(AllBooks);
        }

        // Метод добавления авторов в выпадающий список
        public void AddAuthors()
        {
            cbAuthors.Items.Clear();
            // Добавляем пункт выберите
            cbAuthors.Items.Add("Выберите ...");
            // Перебираем авторов
            foreach (Classes.Author Author in AllAuthors)
            {
                // Добавляем пункт с автором
                cbAuthors.Items.Add(Author.FIO);
            }
            cbAuthors.SelectedIndex = 0;
        }

        // Метод добавления жанров в выпадающий список
        public void AddGenres()
        {
            cbGenres.Items.Clear();
            // Добавляем пункт выберите
            cbGenres.Items.Add("Выберите ...");
            // Перебираем жанры
            foreach (Classes.Genre Genre in AllGenres)
            {
                // Добавляем пункт с жанром
                cbGenres.Items.Add(Genre.Name);
            }
            cbGenres.SelectedIndex = 0;
        }

        // Метод добавления годов
        public void AddYears()
        {
            cbYear.Items.Clear();
            // Добавляем пункт выберите
            cbYear.Items.Add("Выберите ...");
            // Создаем коллекцию из годов
            List<int> AllYears = new List<int>();
            // Перебираем книги
            foreach (Classes.Book Book in AllBooks)
            {
                // Если в коллекции нет нашего года
                if (AllYears.Find(x => x == Book.Year) == 0)
                {
                    // Добавляем год в коллекцию
                    AllYears.Add(Book.Year);
                    // Добавляем год в выпадающий список
                    cbYear.Items.Add(Book.Year);
                }
            }
            cbYear.SelectedIndex = 0;
        }

        // Метод создания книг
        public void CreateUI(List<Classes.Book> AllBooks)
        {
            // Очищаем холст
            parent.Children.Clear();
            // Перебираем книги
            foreach (Classes.Book Book in AllBooks)
            {
                // Добавляем элемент в StackPanel
                parent.Children.Add(new Elements.Element(Book));
            }
        }

        // Поиск по наименованию книги
        private void Search_Book(object sender, KeyEventArgs e) => Search();
        private void SelectAuthor(object sender, SelectionChangedEventArgs e) => Search();

        // Метод поиска и фильтрации
        public void Search()
        {
            if (parent == null || tbSearch == null || cbAuthors == null || cbGenres == null || cbYear == null)
                return;

            // Ищем книги при поиске
            List<Classes.Book> FindBook = AllBooks.FindAll(x => x.Name.ToLower().Contains(tbSearch.Text.ToLower()));

            // Если выбран автор
            if (cbAuthors.SelectedIndex > 0)
            {
                // Ищем выбранного автора
                Classes.Author SelectAuthor = AllAuthors.Find(x => x.FIO == cbAuthors.SelectedItem.ToString());
                // Ищем выбранные книги
                if (SelectAuthor != null)
                    FindBook = FindBook.FindAll(x => x.Authors.Find(y => y.Id == SelectAuthor.Id) != null);
            }

            // Если выбран жанр
            if (cbGenres.SelectedIndex > 0)
            {
                // Ищем выбранный жанр
                Classes.Genre SelectGender = AllGenres.Find(x => x.Name == cbGenres.SelectedItem.ToString());
                // Ищем выбранные книги
                if (SelectGender != null)
                    FindBook = FindBook.FindAll(x => x.Genres.Find(y => y.Id == SelectGender.Id) != null);
            }

            // Если выбран год
            if (cbYear.SelectedIndex > 0)
            {
                // Ищем выбранные книги
                FindBook = FindBook.FindAll(x => x.Year == Convert.ToInt32(cbYear.SelectedItem.ToString()));
            }

            // Генерируем интерфейс
            CreateUI(FindBook);
        }

        // Сохраняем книги, авторов и жанры в файл
        private void Save_Click(object sender, RoutedEventArgs e)
        {
            SaveFileDialog dialog = new SaveFileDialog();
            dialog.Filter = "Файл XML|*.xml";
            dialog.FileName = "Books.xml";

            if (dialog.ShowDialog() == true)
            {
                try
                {
                    Classes.BookData data = new Classes.BookData();
                    data.Authors = AllAuthors;
                    data.Genres = AllGenres;
                    data.Books = AllBooks;

                    XmlSerializer xml = new XmlSerializer(typeof(Classes.BookData));
                    using (FileStream file = new FileStream(dialog.FileName, FileMode.Create))
                    {
                        xml.Serialize(file, data);
                    }
                    MessageBox.Show("Данные сохранены");
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Не удалось сохранить данные: " + ex.Message);
                }
            }
        }

        // Загружаем книги, авторов и жанры из файла
        private void Load_Click(object sender, RoutedEventArgs e)
        {
            OpenFileDialog dialog = new OpenFileDialog();
            dialog.Filter = "Файл XML|*.xml";

            if (dialog.ShowDialog() == true)
            {
                try
                {
                    XmlSerializer xml = new XmlSerializer(typeof(Classes.BookData));
                    using (FileStream file = new FileStream(dialog.FileName, FileMode.Open))
                    {
                        Classes.BookData data = (Classes.BookData)xml.Deserialize(file);
                        AllAuthors = data.Authors ?? new List<Classes.Author>();
                        AllGenres = data.Genres ?? new List<Classes.Genre>();
                        AllBooks = data.Books ?? new List<Classes.Book>();
                    }

                    AddAuthors();
                    AddGenres();
                    AddYears();
                    Search();
                    MessageBox.Show("Данные загружены");
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Не удалось загрузить данные: " + ex.Message);
                }
            }
        }
    }
}