using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Project_Prn212.Dao;
using Project_Prn212.Models;
using Project_Prn212.View;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Navigation;

namespace Project_Prn212.ViewModels
{
    public class BookViewModel : BaseViewModel
    {
        private ObservableCollection<Category> _categories;
        private Category _selectedCategory;
        public ObservableCollection<Category> Categories
        {
            get => _categories;
            set
            {
                _categories = value;
                OnPropertyChanged(nameof(Categories));
            }
        }

        public Category SelectedCategory
        {
            get => _selectedCategory;
            set
            {
                _selectedCategory = value;
                OnPropertyChanged(nameof(SelectedCategory));

                 FilterBooksByCategory();
            }
        }
        private string _bookId;
        public string BookId
        {
            get => _bookId;

            set { _bookId = value; OnPropertyChanged(); }
        }

        private string _title;
        public string Title
        {
            get => _title;
            set { _title = value; OnPropertyChanged(); }
        }

        private string _author;
        public string Author
        {
            get => _author;
            set { _author = value; OnPropertyChanged(); }
        }

        private string _isbn;
        public string ISBN
        {
            get => _isbn;
            set { _isbn = value; OnPropertyChanged(); }
        }

        private string _publishedYear;
        public string PublishedYear
        {
            get => _publishedYear;
            set { _publishedYear = value; OnPropertyChanged(); }
        }

        private string _imgUrl;
        public string ImgUrl
        {
            get => _imgUrl;
            set { _imgUrl = value; OnPropertyChanged(); }
        }
        private Category _selectedCategoryNotFilter;
        public Category SelectedCategoryNotFilter
        {
            get => _selectedCategoryNotFilter;
            set
            {
                _selectedCategoryNotFilter = value;
                OnPropertyChanged(nameof(SelectedCategoryNotFilter));
            }
        }


        private string _searchKeyword;
        public string SearchKeyword
        {
            get => _searchKeyword;
            set
            {
                _searchKeyword = value;
                OnPropertyChanged(nameof(SearchKeyword));
            }
        }
        private void SearchBooksByName()
        {
            if (!string.IsNullOrWhiteSpace(SearchKeyword))
            {
                using (var context = new LibraryDbContext())
                {
                    var filteredBooks = context.Books.Include(b => b.Category)
                        .Where(b => b.Title.Contains(SearchKeyword))
                        .ToList();
                    Books = new ObservableCollection<Book>(filteredBooks);
                }
            }
            else
            {
                LoadBooks();
            }
        }

        private ObservableCollection<Book> _books;
        public ObservableCollection<Book> Books

        {
            get => _books;
            set { _books = value; OnPropertyChanged(); }
        }

        private Book _selectedBook;
        public Book SelectedBook
        {
            get => _selectedBook;
            set {

                    _selectedBook = value; OnPropertyChanged();

                if (SelectedBook != null)
                {
                    BookId = SelectedBook.BookId.ToString();
                    Title = SelectedBook.Title;
                    Author = SelectedBook.Author;
                    ISBN = SelectedBook.ISBN;
                    PublishedYear = SelectedBook.PublishedYear.ToString();
                    SelectedCategoryNotFilter = SelectedBook.Category;
                    ImgUrl = SelectedBook.Img;
                }

            }
        }

        public ICommand AddBookCommand { get; }
        public ICommand UpdateBookCommand { get; }
        public ICommand DeleteBookCommand { get; }
        public ICommand SearchCommand { get;  }

        private void LoadCategories()
        {
            using (var context = new LibraryDbContext())
            {
                Categories = new ObservableCollection<Category>(context.Categories.ToList());
            }
        }

        private void FilterBooksByCategory()
        {
            if (SelectedCategory != null)
            {
                using (var context = new LibraryDbContext())
                {
                    var filteredBooks = context.Books.Include(b => b.Category)
                        .Where(b => b.Category.CategoryId == SelectedCategory.CategoryId)
                        .ToList();
                    Books = new ObservableCollection<Book>(filteredBooks);
                }
            }
            else
            {
                LoadBooks();
            }
        }
        public BookViewModel()
        {
            LoadCategories();
            LoadBooks();
            AddBookCommand = new RelayCommand<object>((_) => SelectedBook == null, AddBook);
            UpdateBookCommand = new RelayCommand<object>(CanExecute, UpdateBook);
            DeleteBookCommand = new RelayCommand<object>(CanExecute, DeleteBook);
            SearchCommand = new RelayCommand<object>((_) => true, (_) => SearchBooksByName());


        }

        private void LoadBooks()
        {
            using (var context = new LibraryDbContext())
            {

                // Books = new ObservableCollection<Book>(context.Books.ToList());
                Books = new ObservableCollection<Book>(context.Books.Include(b => b.Category).ToList());
            }
        }

        private bool CanExecute(object parameter)
        {
           
            return SelectedBook != null;
        }


        private void AddBook(object parameter)
        {
            using (var context = new LibraryDbContext())
            {
                if (string.IsNullOrEmpty(Title) || string.IsNullOrEmpty(Author) || string.IsNullOrEmpty(ISBN) ||
              string.IsNullOrEmpty(PublishedYear.ToString()) || SelectedCategoryNotFilter == null || string.IsNullOrEmpty(ImgUrl))
                {
                    MessageBox.Show("Please provide all book details before adding.");
                    return;
                }

                var newBook = new Book
                {
                    Title = Title,
                    Author = Author,
                    ISBN = ISBN,
                    PublishedYear = int.Parse(PublishedYear),
                    CategoryId = SelectedCategoryNotFilter.CategoryId,
                    Img = ImgUrl
                };

             
                context.Books.Add(newBook);
                context.SaveChanges();
                Refresh();
                LoadBooks();

               
            }
        }

        private void Refresh()
        {
            BookId = null;
            Title = null;
            Author = null;
            ISBN = null;
            PublishedYear = null;
            SelectedCategoryNotFilter = null;
            ImgUrl = null;
        }



        private void UpdateBook(object parameter)
        {
            using (var context = new LibraryDbContext())
            {
                if (string.IsNullOrEmpty(Title) || string.IsNullOrEmpty(BookId) || string.IsNullOrEmpty(Author) || string.IsNullOrEmpty(ISBN) ||
              string.IsNullOrEmpty(PublishedYear.ToString()) || SelectedCategoryNotFilter == null || string.IsNullOrEmpty(ImgUrl))
                {
                    MessageBox.Show("Please provide all book details before adding.");
                    return;
                }

                var newBook = new Book
                {
                    BookId  = int.Parse(BookId),
                    Title = Title,
                    Author = Author,
                    ISBN = ISBN,
                    PublishedYear = int.Parse(PublishedYear),
                    CategoryId = SelectedCategoryNotFilter.CategoryId,
                    Img = ImgUrl
                };


                context.Books.Update(newBook);
                context.SaveChanges();
                Refresh();
                LoadBooks();


            }
        }


        private void DeleteBook(object parameter)
        {
            using (var context = new LibraryDbContext())
            {
                if (string.IsNullOrEmpty(Title) || string.IsNullOrEmpty(BookId) || string.IsNullOrEmpty(Author) || string.IsNullOrEmpty(ISBN) ||
              string.IsNullOrEmpty(PublishedYear.ToString()) || SelectedCategoryNotFilter == null || string.IsNullOrEmpty(ImgUrl))
                {
                    MessageBox.Show("Please provide all book details before adding.");
                    return;
                }

               

                context.Books.Remove(SelectedBook);
                context.SaveChanges();
                Refresh();
                LoadBooks();


            }
        }
    }
}
