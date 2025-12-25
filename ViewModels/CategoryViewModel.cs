using Project_Prn212.Dao;
using Project_Prn212.Models;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Input;

namespace Project_Prn212.ViewModels
{
    public class CategoryViewModel : BaseViewModel
    {
        private ObservableCollection<Category> _categories;
        public ObservableCollection<Category> Categories
        {
            get => _categories;
            set { _categories = value; OnPropertyChanged(); }
        }

        private Category _selectedCategory;
        public Category SelectedCategory
        {
            get => _selectedCategory;
            set
            {
                _selectedCategory = value;
                OnPropertyChanged();
                if (SelectedCategory != null)
                {
                    CategoryId = SelectedCategory.CategoryId.ToString();
                    CategoryName = SelectedCategory.CategoryName;
                }
            }
        }

        private string _categoryId;
        public string CategoryId
        {
            get => _categoryId;
            set { _categoryId = value; OnPropertyChanged(); }
        }

        private string _categoryName;
        public string CategoryName
        {
            get => _categoryName;
            set { _categoryName = value; OnPropertyChanged(); }
        }

        public ICommand AddCategoryCommand { get; }
        public ICommand UpdateCategoryCommand { get; }
        public ICommand DeleteCategoryCommand { get; }

        public CategoryViewModel()
        {
            LoadCategories();
            AddCategoryCommand = new RelayCommand<object>((_) => SelectedCategory == null, AddCategory);
            UpdateCategoryCommand = new RelayCommand<object>(CanExecute, UpdateCategory);
            DeleteCategoryCommand = new RelayCommand<object>(CanExecute, DeleteCategory);
        }

        private void LoadCategories()
        {
            using (var context = new LibraryDbContext())
            {
                Categories = new ObservableCollection<Category>(context.Categories.ToList());
            }
        }

        private bool CanExecute(object parameter) => SelectedCategory != null;

        private void AddCategory(object parameter)
        {
            using (var context = new LibraryDbContext())
            {
                if (string.IsNullOrEmpty(CategoryName))
                {
                    MessageBox.Show("Please provide all category details before adding.");
                    return;
                }

                var newCategory = new Category
                {
                    CategoryName = CategoryName
                };

                context.Categories.Add(newCategory);
                context.SaveChanges();
                Refresh();
                LoadCategories();
            }
        }

        private void UpdateCategory(object parameter)
        {
            using (var context = new LibraryDbContext())
            {
                if (string.IsNullOrEmpty(CategoryId) || string.IsNullOrEmpty(CategoryName))
                {
                    MessageBox.Show("Please provide all category details before updating.");
                    return;
                }

                var categoryToUpdate = new Category
                {
                    CategoryId = int.Parse(CategoryId),
                    CategoryName = CategoryName
                };

                context.Categories.Update(categoryToUpdate);
                context.SaveChanges();
                Refresh();
                LoadCategories();
            }
        }

        private void DeleteCategory(object parameter)
        {
            using (var context = new LibraryDbContext())
            {
                if (SelectedCategory == null)
                {
                    MessageBox.Show("Please select a category to delete.");
                    return;
                }

                context.Categories.Remove(SelectedCategory);
                context.SaveChanges();
                Refresh();
                LoadCategories();
            }
        }

        private void Refresh()
        {
            CategoryId = null;
            CategoryName = null;
        }
    }
}

