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
    /// Interaction logic for SachPage.xaml
    /// </summary>
    public partial class SachPage : Page
    {
        Database1Entities db = new Database1Entities();
        private Sach sachChon;

        public SachPage()
        {
            InitializeComponent();
        }

        private void LoadData()
        {
            dgSach.ItemsSource = null;
            dgSach.ItemsSource = db.Saches.ToList();
        }


        private void ClearForm()
        {
            txtMaSach.Text = txtTenSach.Text = txtTacGia.Text = txtTheLoai.Text = txtSoLuong.Text = "";
            sachChon = null;
        }

        private void btnLoadSach(object sender, RoutedEventArgs e)
        {
            LoadData();
        }

        private void btnThemSach(object sender, RoutedEventArgs e)
        {
            Sach s = new Sach
            {
                MaSach = txtMaSach.Text,
                TenSach = txtTenSach.Text,
                TacGia = txtTacGia.Text,
                TheLoai = txtTheLoai.Text,

            };

            db.Saches.Add(s);
            db.SaveChanges();
            MessageBox.Show("Thêm sách thành công!");
            LoadData();
            ClearForm();
        }

        private void DgSach_SelectionChanged_1(object sender, SelectionChangedEventArgs e)
        {

            sachChon = dgSach.SelectedItem as Sach;
            if (sachChon != null)
            {
                txtMaSach.Text = sachChon.MaSach;
                txtTenSach.Text = sachChon.TenSach;
                txtTacGia.Text = sachChon.TacGia;
                txtTheLoai.Text = sachChon.TheLoai;
                txtSoLuong.Text = sachChon.SoLuong.ToString();
            }
        }

        private void btnSuaSach(object sender, RoutedEventArgs e)
        {
            if (sachChon != null)
            {
                sachChon.TenSach = txtTenSach.Text;
                sachChon.TacGia = txtTacGia.Text;
                sachChon.TheLoai = txtTheLoai.Text;
                sachChon.SoLuong = int.Parse(txtSoLuong.Text);

                db.SaveChanges();
                MessageBox.Show("Cập nhật sách thành công!");
                LoadData();
                ClearForm();
            }
        }

        private void btnXoaSach(object sender, RoutedEventArgs e)
        {
            if (sachChon == null) { MessageBox.Show("Chưa chọn sách"); return; }

            
            var phieu = db.MuonTras.Any(mt => mt.MaSach == sachChon.MaSach);
            if (phieu)
            {
                MessageBox.Show("Không thể xóa: sách đang có phiếu mượn tham chiếu. Hãy xóa/hoàn trả các phiếu mượn trước.");
                return;
            }

            if (MessageBox.Show("Bạn chắc chắn muốn xóa sách này?", "Xác nhận", MessageBoxButton.YesNo) == MessageBoxResult.Yes)
            {
                db.Saches.Remove(sachChon);
                db.SaveChanges();
                MessageBox.Show("Xóa sách thành công!");
                LoadData();
                ClearForm();
            }
        }

        private void btnTimKiemSach(object sender, RoutedEventArgs e)
        {

            string ma = txtMaSach.Text.Trim();
            string name = txtTenSach.Text.Trim();
            string tloai = txtTheLoai.Text.Trim();
            string tgia = txtTacGia.Text.Trim();
            var list = db.Saches.ToList();
            List<Sach> ketQua = new List<Sach>();

            foreach (var s in list)
            {

                if (s.MaSach.Contains(ma) || s.TenSach.Contains(name) || s.TacGia.Contains(tgia) || s.TheLoai.Contains(tloai))
                {
                    ketQua.Add(s);
                }
            }

            if (ketQua.Count > 0)
            {
                dgSach.ItemsSource = ketQua.ToList();
            }
            else
            {
                MessageBox.Show("Không tìm thấy sinh viên nào!");
                dgSach.ItemsSource = null;
            }

        }
    }
}
