using Microsoft.EntityFrameworkCore;
using Project_Prn212.Dao;
using Project_Prn212.Models;
using Project_Prn212.ViewModels;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using static System.Reflection.Metadata.BlobBuilder;

namespace Project_Prn212.View
{
    /// <summary>
    /// Interaction logic for HomePage.xaml
    /// </summary>
    public partial class HomePage : Page
    {
        public HomePage()
        {
            InitializeComponent();
           
        }

        private void LoadBooksButton_Click(object sender, RoutedEventArgs e)
        {
            // Xử lý khi nhấn vào nút Books
            // Ví dụ: Hiển thị một MessageBox
            var customerPage = new HomePage();
            NavigationService?.Navigate(customerPage);
        }

        private void GoToCustomerButton_Click(object sender, RoutedEventArgs e)
        {
            // Xử lý khi nhấn vào nút Customers
            // Thực hiện điều hướng đến trang Customer
            var customerPage = new CustomerPage();
            NavigationService?.Navigate(customerPage);
        }

        private void LoadLibraryBranchesButton_Click(object sender, RoutedEventArgs e)
        {
            // Xử lý khi nhấn vào nút Library Branches
            // Ví dụ: Hiển thị một MessageBox
            var customerPage = new LibraryBranchPage();
            NavigationService?.Navigate(customerPage);
        }

        private void LoadReservationsButton_Click(object sender, RoutedEventArgs e)
        {
            // Xử lý khi nhấn vào nút Reservations
            // Ví dụ: Hiển thị một MessageBox
            var customerPage = new ReservationPage();
            NavigationService?.Navigate(customerPage);
        }

        private void LoadLoanButton_Click(object sender, RoutedEventArgs e)
        {
            // Xử lý khi nhấn vào nút Loan
            // Ví dụ: Hiển thị một MessageBox
            var customerPage = new LoanPage();
            NavigationService?.Navigate(customerPage);
        }

        private void LoadCategoryButton_Click(object sender, RoutedEventArgs e)
        {
            // Xử lý khi nhấn vào nút Category
            // Ví dụ: Hiển thị một MessageBox
            var customerPage = new CategoryPage();
            NavigationService?.Navigate(customerPage);
        }

       

       
    }
}
