using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Project_Prn212.Models
{
    public class UserLogin
    {
  
            public int UserId { get; set; } // Khóa chính
            public string Username { get; set; } // Tên đăng nhập
            public string PasswordHash { get; set; } // Mật khẩu mã hóa
            public DateTime CreatedDate { get; set; } // Ngày tạo tài khoản
            public DateTime LastLoginDate { get; set; } // Ngày đăng nhập gần nhất
        

    }
}
