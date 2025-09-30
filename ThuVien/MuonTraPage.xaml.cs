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
    /// Interaction logic for MuonTraPage.xaml
    /// </summary>
    public partial class MuonTraPage : Page
    {

        Database1Entities db = new Database1Entities();
        private MuonTra muonTraChon;

        public MuonTraPage()
        {
            InitializeComponent();
            LoadComboBox();
        }

        private void LoadData()
        {
            dgMuonTra.ItemsSource = null;
            dgMuonTra.ItemsSource = db.MuonTras.ToList();
        }

        private void LoadComboBox()
        {
            cbDocGia.ItemsSource = db.DocGias.ToList();
            cbDocGia.DisplayMemberPath = "HoTen";
            cbDocGia.SelectedValuePath = "MaDG";

            cbSach.ItemsSource = db.Saches.ToList();
            cbSach.DisplayMemberPath = "TenSach";
            cbSach.SelectedValuePath = "MaSach";
        }

        private void btnLoadMT(object sender, RoutedEventArgs e)
        {
            LoadData();
        }

        private void btnThemMT(object sender, RoutedEventArgs e)
        {
            MuonTra mt = new MuonTra
            {
                MaMuonTra = int.Parse(txtMaMT.Text),
                MaSach = LayMaSach(),
                MaDocGia = LayMaDG(),
                NgayMuon = LayNgayMuon(),
                NgayTra = LayNgayTra()
            };

            db.MuonTras.Add(mt);
            db.SaveChanges();
            MessageBox.Show("Thêm phiếu mượn thành công!");
            LoadData();
            ClearForm();
        }

        private void btnSuaMT(object sender, RoutedEventArgs e)
        {
            if (muonTraChon != null)
            {
                muonTraChon.MaSach = LayMaSach();
                muonTraChon.MaDocGia = LayMaDG();
                muonTraChon.NgayMuon = dpNgayMuon.SelectedDate ?? DateTime.Now;
                muonTraChon.NgayTra = dpNgayTra.SelectedDate;

                db.SaveChanges();
                MessageBox.Show("Cập nhật thành công!");
                LoadData();
                ClearForm();
            }
        }

        private void btnXoaMT(object sender, RoutedEventArgs e)
        {
            if (muonTraChon != null)
            {
                db.MuonTras.Remove(muonTraChon);
                db.SaveChanges();
                MessageBox.Show("Xóa thành công!");
                LoadData();
                ClearForm();
            }
        }

        private void btnTimKiemMT(object sender, RoutedEventArgs e)
        {
            int maMT;
            if (int.TryParse(txtMaMT.Text.Trim(), out maMT))
            {
                var ketQua = db.MuonTras.Where(mt => mt.MaMuonTra == maMT).ToList();

                if (ketQua.Count > 0)
                {
                    dgMuonTra.ItemsSource = ketQua;
                }
                else
                {
                    MessageBox.Show("Không tìm thấy phiếu mượn trả nào!");
                    dgMuonTra.ItemsSource = null;
                }
            }
            else
            {
                MessageBox.Show("Mã mượn trả phải là số!");
            }
        }

        private DateTime LayNgayMuon()
        {
            if (dpNgayMuon.SelectedDate.HasValue)
                return dpNgayMuon.SelectedDate.Value;
            return DateTime.Now;
        }

        private DateTime LayNgayTra()
        {
            if (dpNgayTra.SelectedDate.HasValue)
                return dpNgayTra.SelectedDate.Value;
            return DateTime.Now;
        }

        private string LayMaDG()
        {
            if (cbDocGia.SelectedValue != null)
                return cbDocGia.SelectedValue.ToString();
            return string.Empty;
        }

        private string LayMaSach()
        {
            if (cbSach.SelectedValue != null)
                return cbSach.SelectedValue.ToString();
            return string.Empty;
        }

        private void DgMuonTra_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            muonTraChon = dgMuonTra.SelectedItem as MuonTra;
            if (muonTraChon != null)
            {
                txtMaMT.Text = muonTraChon.MaMuonTra.ToString();
                cbDocGia.SelectedValue = muonTraChon.MaDocGia;
                cbSach.SelectedValue = muonTraChon.MaSach;
                dpNgayMuon.SelectedDate = muonTraChon.NgayMuon;
                dpNgayTra.SelectedDate = muonTraChon.NgayTra;
            }
        }

        private void ClearForm()
        {
            txtMaMT.Text =  "";
            cbDocGia.SelectedIndex = cbSach.SelectedIndex = -1;
            dpNgayMuon.SelectedDate = dpNgayTra.SelectedDate = null;
            muonTraChon = null;
        }
    }
}
