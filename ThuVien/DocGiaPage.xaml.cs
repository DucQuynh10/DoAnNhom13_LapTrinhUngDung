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
    /// Interaction logic for DocGiaPage.xaml
    /// </summary>
    public partial class DocGiaPage : Page
    {

        Database1Entities db = new Database1Entities();
        private DocGia docGiaChon;

        public DocGiaPage()
        {
            InitializeComponent();
        }

        private void LoadData()
        {
            dgDocGia.ItemsSource = null;
            dgDocGia.ItemsSource = db.DocGias.ToList();
        }

        private void btnLoadDG(object sender, RoutedEventArgs e)
        {
            LoadData();
        }

        private void btnThemDG(object sender, RoutedEventArgs e)
        {
            DocGia dg = new DocGia
            {
                MaDocGia = txtMaDG.Text,
                HoTen = txtHoTenDG.Text,
                DiaChi = txtDiaChiDG.Text,
                SDT = txtSDT.Text
            };

            db.DocGias.Add(dg);
            db.SaveChanges();
            MessageBox.Show("Thêm độc giả thành công!");
            LoadData();
            ClearForm();
        }

        private void btnSuaDG(object sender, RoutedEventArgs e)
        {
            if (docGiaChon != null)
            {
                docGiaChon.HoTen = txtHoTenDG.Text;
                docGiaChon.DiaChi = txtDiaChiDG.Text;
                docGiaChon.SDT = txtSDT.Text;

                db.SaveChanges();
                MessageBox.Show("Cập nhật độc giả thành công!");
                LoadData();
                ClearForm();
            }
        }

        private void btnXoaDG(object sender, RoutedEventArgs e)
        {
            if (docGiaChon == null)
            {
                MessageBox.Show("Chưa chọn độc giả để xóa!");
                return;
            }

         
            var coMuonTra = db.MuonTras.Any(mt => mt.MaDocGia == docGiaChon.MaDocGia);
            if (coMuonTra)
            {
                MessageBox.Show("Không thể xóa độc giả này vì đang có phiếu mượn tham chiếu. Hãy xử lý phiếu mượn trước!");
                return;
            }

            if (MessageBox.Show("Bạn chắc chắn muốn xóa độc giả này?", "Xác nhận", MessageBoxButton.YesNo) == MessageBoxResult.Yes)
            {
                db.DocGias.Remove(docGiaChon);
                db.SaveChanges();
                MessageBox.Show("Xóa độc giả thành công!");
                LoadData();
                ClearForm();
            }
        }

        private void BtnTimKiemDG_Click(object sender, RoutedEventArgs e)
        {
            string ma = txtMaDG.Text.Trim();
            var list = db.DocGias.ToList();
            List<DocGia> ketQua = new List<DocGia>();

            foreach (var docg in list)
            {

                if (docg.MaDocGia.Contains(ma) || docg.HoTen.Contains(ma))
                {
                    ketQua.Add(docg);
                }
            }

            if (ketQua.Count > 0)
            {
                dgDocGia.ItemsSource = ketQua.ToList();
            }
            else
            {
                MessageBox.Show("Không tìm thấy sinh viên nào!");
                dgDocGia.ItemsSource = null;
            }

        }

        private void DgDocGia_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            docGiaChon = dgDocGia.SelectedItem as DocGia;
            if (docGiaChon != null)
            {
                txtMaDG.Text = docGiaChon.MaDocGia;
                txtHoTenDG.Text = docGiaChon.HoTen;
                txtDiaChiDG.Text = docGiaChon.DiaChi;
                txtSDT.Text = docGiaChon.SDT;
            }
        }

        private void ClearForm()
        {
            txtMaDG.Text = txtHoTenDG.Text = txtDiaChiDG.Text = txtSDT.Text = "";
            docGiaChon = null;
        }
    }
}
