using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Data;
using System.IO;

namespace Project_Prn212.ViewModels
{
    public class ImagePathConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is string relativePath)
            {
                // Lấy đường dẫn thư mục chứa ứng dụng
                string baseDirectory = AppDomain.CurrentDomain.BaseDirectory;
                // Kết hợp đường dẫn tương đối với đường dẫn tuyệt đối của thư mục chứa ảnh
                string imagePath = Path.Combine(baseDirectory, relativePath.Replace('/', '\\'));
                return imagePath;
            }
            return null;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}
