using System;
using System.Collections.Generic;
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

namespace DOAN
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();

                // Mặc định mở Trang Chủ
                MainFrame.Navigate(new TrangChu());

                // Gán sự kiện cho các nút
                btnTrangChu.Click += (s, e) => MainFrame.Navigate(new TrangChu());
                btnSinhVien.Click += (s, e) => MainFrame.Navigate(new SinhVienPage());
                btnMonHoc.Click += (s, e) => MainFrame.Navigate(new MonHocPage());
                btnDiem.Click += (s, e) => MainFrame.Navigate(new DiemPage());
        }
    }
}

