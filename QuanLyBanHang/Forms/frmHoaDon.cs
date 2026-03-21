using ClosedXML.Excel;
using Microsoft.EntityFrameworkCore;
using Microsoft.Reporting.WinForms;
using QuanLyBanHang.Data;
using QuanLyBanHang.Reports;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static QuanLyBanHang.Reports.QLBHDataSet;
namespace QuanLyBanHang.Forms
{
    public partial class frmHoaDon : Form
    {

        //khai báo biến toàn cục
        QLBHDbContext context = new QLBHDbContext(); // Khởi tạo biến ngữ cảnh CSDL
        int id; // Lấy mã hóa đơn (dùng cho Sửa và Xóa)
        public frmHoaDon()
        {
            InitializeComponent();
        }

        private void frmHoaDon_Load(object sender, EventArgs e)
        {
            List<DanhSachHoaDon> hd = new List<DanhSachHoaDon>();
            hd = context.HoaDon.Select(r => new DanhSachHoaDon
            {
                ID = r.ID,
                NhanVienID = r.NhanVienID,
                HoVaTenNhanVien = r.NhanVien.HoVaTen,
                KhachHangID = r.KhachHangID,
                HoVaTenKhachHang = r.KhachHang.HoVaTen,
                NgayLap = r.NgayLap,
                GhiChuHoaDon = r.GhiChuHoaDon,
                TongTienHoaDon = r.HoaDon_ChiTiet.Sum(r => r.SoLuongBan * r.DonGiaBan),
                XemChiTiet = "Xem chi tiết"
            }).ToList();
            dataGridView.DataSource = hd;

        }

        private void btnLapHoaDon_Click(object sender, EventArgs e)
        {
            using (frmHoaDon_ChiTiet chiTiet = new frmHoaDon_ChiTiet())
            {
                chiTiet.ShowDialog();
            }
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            id = Convert.ToInt32(dataGridView.CurrentRow.Cells["ID"].Value.ToString());
            using (frmHoaDon_ChiTiet chiTiet = new frmHoaDon_ChiTiet(id))
            {
                chiTiet.ShowDialog();
            }
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Xác nhận xóa hóa đơn " + "?", "Xóa", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                id = Convert.ToInt32(dataGridView.CurrentRow.Cells["ID"].Value.ToString());
                HoaDon hd = context.HoaDon.Find(id);
                if (hd != null)
                {
                    context.HoaDon.Remove(hd);
                }
                context.SaveChanges();

                frmHoaDon_Load(sender, e);
            }
        }

        private void dataGridView_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            if (dataGridView.Columns[e.ColumnIndex].Name == "XemChiTiet")
            {
                int maHoaDon = Convert.ToInt32(dataGridView.Rows[e.RowIndex].Cells["ID"].Value);

                frmHoaDon_ChiTiet frm = new frmHoaDon_ChiTiet(maHoaDon);
                frm.ShowDialog();
            }
        }

        private void btnNhap_Click(object sender, EventArgs e)
        {
            OpenFileDialog openFileDialog = new OpenFileDialog();
            openFileDialog.Filter = "Excel File|*.xlsx;*.xls";

            if (openFileDialog.ShowDialog() == DialogResult.OK)
            {
                using (XLWorkbook wb = new XLWorkbook(openFileDialog.FileName))
                {
                    // ===== SHEET HOADON =====
                    var sheetHoaDon = wb.Worksheet("HoaDon");

                    foreach (var row in sheetHoaDon.RowsUsed().Skip(1))
                    {
                        HoaDon hd = new HoaDon();

                        hd.NhanVienID = Convert.ToInt32(row.Cell(2).GetValue<string>());
                        hd.KhachHangID = Convert.ToInt32(row.Cell(3).GetValue<string>());
                        hd.NgayLap = DateTime.Parse(row.Cell(4).GetValue<string>());
                        hd.GhiChuHoaDon = row.Cell(5).GetValue<string>();

                        context.HoaDon.Add(hd);
                    }

                    context.SaveChanges();


                    // ===== SHEET HOADON_CHITIET =====
                    var sheetCT = wb.Worksheet("HoaDon_ChiTiet");

                    foreach (var row in sheetCT.RowsUsed().Skip(1))
                    {
                        HoaDon_ChiTiet ct = new HoaDon_ChiTiet();

                        ct.HoaDonID = Convert.ToInt32(row.Cell(2).GetValue<string>());
                        ct.SanPhamID = Convert.ToInt32(row.Cell(3).GetValue<string>());
                        ct.SoLuongBan = Convert.ToInt32(row.Cell(4).GetValue<string>());
                        ct.DonGiaBan = Convert.ToInt32(row.Cell(5).GetValue<string>());

                        context.HoaDon_ChiTiet.Add(ct);
                    }

                    context.SaveChanges();
                }

                MessageBox.Show("Nhập Excel thành công!");
                frmHoaDon_Load(sender, e);
            }
        }
        private void btnXuatExcel_Click(object sender, EventArgs e)
        {
            SaveFileDialog save = new SaveFileDialog();
            save.Filter = "Excel File|*.xlsx";
            save.FileName = "HoaDon.xlsx";

            if (save.ShowDialog() == DialogResult.OK)
            {
                using (XLWorkbook wb = new XLWorkbook())
                {
                    // ===== SHEET HOADON =====
                    var hoadon = context.HoaDon.ToList();

                    DataTable dtHD = new DataTable();
                    dtHD.Columns.Add("ID");
                    dtHD.Columns.Add("NhanVienID");
                    dtHD.Columns.Add("KhachHangID");
                    dtHD.Columns.Add("NgayLap");
                    dtHD.Columns.Add("GhiChuHoaDon");

                    foreach (var hd in hoadon)
                    {
                        dtHD.Rows.Add(
                            hd.ID,
                            hd.NhanVienID,
                            hd.KhachHangID,
                            hd.NgayLap,
                            hd.GhiChuHoaDon
                        );
                    }

                    wb.Worksheets.Add(dtHD, "HoaDon");


                    // ===== SHEET HOADON_CHITIET =====
                    var chitiet = context.HoaDon_ChiTiet.ToList();

                    DataTable dtCT = new DataTable();
                    dtCT.Columns.Add("ID");
                    dtCT.Columns.Add("HoaDonID");
                    dtCT.Columns.Add("SanPhamID");
                    dtCT.Columns.Add("SoLuongBan");
                    dtCT.Columns.Add("DonGiaBan");

                    foreach (var ct in chitiet)
                    {
                        dtCT.Rows.Add(
                            ct.ID,
                            ct.HoaDonID,
                            ct.SanPhamID,
                            ct.SoLuongBan,
                            ct.DonGiaBan
                        );
                    }

                    wb.Worksheets.Add(dtCT, "HoaDon_ChiTiet");

                    wb.SaveAs(save.FileName);
                }

                MessageBox.Show("Xuất Excel thành công!");
            }
        }

        private void btnTimKiem_Click(object sender, EventArgs e)
        {

        }

        private void btnInHoaDon_Click(object sender, EventArgs e)
        {
            id = Convert.ToInt32(dataGridView.CurrentRow.Cells["ID"].Value.ToString());
            using (frmInHoaDon inHoaDon = new frmInHoaDon(id))
            {
                inHoaDon.ShowDialog();
            }
        }

        private void frmHoaDon_HelpRequested(object sender, HelpEventArgs hlpevent)
        {
            string helpPath = Path.Combine(Application.StartupPath, "Help", "HoaDon.html");

            System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo
            {
                FileName = helpPath,
                UseShellExecute = true  // Mở bằng trình duyệt mặc định
            });

            hlpevent.Handled = true;
        }

    }
}
