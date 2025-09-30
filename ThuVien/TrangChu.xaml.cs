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

namespace ThuVien
{
    /// <summary>
    /// Interaction logic for TrangChu.xaml
    /// </summary>
    public partial class TrangChu : Window
    {
        public TrangChu()
        {
            InitializeComponent();
        }

        private void btnSach(object sender, RoutedEventArgs e)
        {
            MainFrame.Navigate(new SachPage());
        }

        private void btnDocGia(object sender, RoutedEventArgs e)
        {
            MainFrame.Navigate(new DocGiaPage());
        }

        private void btnMuonTra(object sender, RoutedEventArgs e)
        {
            MainFrame.Navigate(new MuonTraPage());
        }

        private void btnLichSu(object sender, RoutedEventArgs e)
        {
            MainFrame.Navigate(new LichSuPage());
        }

        private void btnLogout_Click(object sender, RoutedEventArgs e)
        {
            DangNhap login = new DangNhap();
            login.Show();

            this.Close();
        }
    }
}
