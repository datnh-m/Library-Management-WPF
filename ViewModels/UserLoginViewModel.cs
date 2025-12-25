using Project_Prn212.Dao;
using Project_Prn212.View;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Metadata;
using System.Runtime.InteropServices;
using System.Security;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace Project_Prn212.ViewModels
{
    public class UserLoginViewModel : BaseViewModel
    {
        private string _username;
        public string Username
        {
            get => _username;
            set
            {
                _username = value;
                OnPropertyChanged();
            }
        }

        private string _loginMessage;
        public string LoginMessage
        {
            get => _loginMessage;
            set
            {
                _loginMessage = value;
                OnPropertyChanged();
            }
        }

        public ICommand LoginCommand { get; }

        public UserLoginViewModel()
        {
            LoginCommand = new RelayCommand<object>(CanLogin, Login);
        }

        private bool CanLogin(object parameter)
        {
            return !string.IsNullOrEmpty(Username) && parameter is PasswordBox passwordBox && passwordBox.SecurePassword.Length > 0;
        }


        private void Login(object parameter)
        {
            if (parameter is PasswordBox passwordBox)
            {
                string password = GetPassword(passwordBox);

                using (var context = new LibraryDbContext())
                {
                    var user = context.UserLogins.SingleOrDefault(u => u.Username == Username && u.PasswordHash == password);
                    if (user != null)
                    {
                        LoginMessage = "Login successful!";
                        MessageBoxResult result = MessageBox.Show("Login successful!", "Success", MessageBoxButton.OK, MessageBoxImage.Information);
                        if (result == MessageBoxResult.OK)
                        {
                            // Navigate to Home page
                            var mainWindow = Application.Current.MainWindow as MainWindow;
                            if (mainWindow != null)
                            {
                                mainWindow.NavigateToHomePage();
                            }
                        }
                    }
                    else
                    {
                        LoginMessage = "Invalid username or password.";
                        MessageBox.Show("Invalid username or password.", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                    }
                }
            }
        }

        private string GetPassword(PasswordBox passwordBox)
        {
            var securePassword = passwordBox.SecurePassword;
            var ptr = Marshal.SecureStringToBSTR(securePassword);
            try
            {
                return Marshal.PtrToStringBSTR(ptr);
            }
            finally
            {
                Marshal.ZeroFreeBSTR(ptr);
            }
        }
    }
}
