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
    /// Interaction logic for LichSuPage.xaml
    /// </summary>
    public partial class LichSuPage : Page
    {
        Database1Entities db = new Database1Entities();

        public LichSuPage()
        {
            InitializeComponent();
            LoadDocGia();
        }

        private void LoadDocGia()
        {
            cbDocGia.ItemsSource = db.DocGias.ToList();
        }

        private void BtnXemLichSu_Click(object sender, RoutedEventArgs e)
        {
            if (cbDocGia.SelectedValue != null)
            {
                string maDG = cbDocGia.SelectedValue.ToString();

                var lichSu = from mt in db.MuonTras
                             join dg in db.DocGias on mt.MaDocGia equals dg.MaDocGia
                             join s in db.Saches on mt.MaSach equals s.MaSach
                             where mt.MaDocGia == maDG
                             select new
                             {
                                 mt.MaMuonTra,
                                 TenDocGia = dg.HoTen,
                                 TenSach = s.TenSach,
                                 mt.NgayMuon,
                                 mt.NgayTra
                             };

                dgLichSu.ItemsSource = lichSu.ToList();
            }
            else
            {
                MessageBox.Show("Vui lòng chọn độc giả!");
            }
        }
    }
}
