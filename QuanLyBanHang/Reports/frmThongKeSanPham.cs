using Microsoft.Reporting.WinForms;
using QuanLyBanHang.Data;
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
namespace QuanLyBanHang.Reports
{
    public partial class frmThongKeSanPham : Form
    {
        QLBHDbContext context = new QLBHDbContext();
        QLBHDataSet.DanhSachSanPhamDataTable danhSachSanPhamDataTable = new QLBHDataSet.DanhSachSanPhamDataTable();
        string reportsFolder = Path.Combine(Application.StartupPath, "Reports");
        public frmThongKeSanPham()
        {
            InitializeComponent();
        }
        public void LayLoaiSanPhamVaoComboBox()
        {
            var danhSachLoaiSanPham = context.LoaiSanPham.Select(r => new
            {
                ID = r.ID,
                TenLoai = r.TenLoai
            }).ToList();
            cboLoaiSanPham.DataSource = danhSachLoaiSanPham;
            cboLoaiSanPham.DisplayMember = "TenLoai";
            cboLoaiSanPham.ValueMember = "ID";
        }
        public void LayHangSanXuatVaoComboBox()
        {
            var danhSachHangSanXuat = context.HangSanXuat.Select(r => new
            {
                ID = r.ID,
                TenHangSanXuat = r.TenHangSanXuat
            }).ToList();
            cboHangSanXuat.DataSource = danhSachHangSanXuat;
            cboHangSanXuat.DisplayMember = "TenHangSanXuat";
            cboHangSanXuat.ValueMember = "ID";
        }

        private void frmThongKeSanPham_Load(object sender, EventArgs e)
        {
            LayLoaiSanPhamVaoComboBox();
            LayHangSanXuatVaoComboBox();

            var danhSachSanPham = context.SanPham.Select(r => new DanhSachSanPham
            {
                ID = r.ID,
                HangSanXuatID = r.HangSanXuatID,
                TenHangSanXuat = r.HangSanXuat.TenHangSanXuat,
                LoaiSanPhamID = r.LoaiSanPhamID,
                TenLoai = r.LoaiSanPham.TenLoai,
                TenSanPham = r.TenSanPham,
                DonGia = r.DonGia,
                SoLuong = r.SoLuong,
                HinhAnh = r.HinhAnh,
                MoTa = r.MoTa
            }).ToList();

            danhSachSanPhamDataTable.Clear();
            foreach (var row in danhSachSanPham)
            {
                danhSachSanPhamDataTable.AddDanhSachSanPhamRow(row.ID,
                 row.HangSanXuatID,
                 row.TenHangSanXuat,
                 row.LoaiSanPhamID,
                 row.TenLoai,
                 row.TenSanPham,
                 row.DonGia,
                 row.SoLuong,
                 row.HinhAnh,
                 row.MoTa);
            }

            ReportDataSource reportDataSource = new ReportDataSource();
            reportDataSource.Name = "DanhSachSanPham";
            reportDataSource.Value = danhSachSanPhamDataTable;

            reportViewer.LocalReport.DataSources.Clear();
            reportViewer.LocalReport.DataSources.Add(reportDataSource);
            reportViewer.LocalReport.ReportPath = Path.Combine(reportsFolder, "rptThongKeSanPham.rdlc");

            reportViewer.SetDisplayMode(DisplayMode.PrintLayout);
            reportViewer.ZoomMode = ZoomMode.Percent;
            reportViewer.ZoomPercent = 100;


            ReportParameter reportParameter = new ReportParameter("MoTaKetQuaHienThi", "(Tất cả sản phẩm)");
            reportViewer.LocalReport.SetParameters(reportParameter);
            reportViewer.RefreshReport();
        }

        private void btnLocKetQua_Click(object sender, EventArgs e)
        {
            var danhSachSanPham = context.SanPham.Select(r => new DanhSachSanPham
            {
                ID = r.ID,
                HangSanXuatID = r.HangSanXuatID,
                TenHangSanXuat = r.HangSanXuat.TenHangSanXuat,
                LoaiSanPhamID = r.LoaiSanPhamID,
                TenLoai = r.LoaiSanPham.TenLoai,
                TenSanPham = r.TenSanPham,
                DonGia = r.DonGia,
                SoLuong = r.SoLuong,
                HinhAnh = r.HinhAnh,
                MoTa = r.MoTa
            });

            // Lọc
            if (cboLoaiSanPham.SelectedIndex != -1)
            {
                int loaiID = Convert.ToInt32(cboLoaiSanPham.SelectedValue);
                danhSachSanPham = danhSachSanPham.Where(r => r.LoaiSanPhamID == loaiID);
            }

            if (cboHangSanXuat.SelectedIndex != -1)
            {
                int hangID = Convert.ToInt32(cboHangSanXuat.SelectedValue);
                danhSachSanPham = danhSachSanPham.Where(r => r.HangSanXuatID == hangID);
            }

            // Clear + add lại
            danhSachSanPhamDataTable.Clear();

            foreach (var row in danhSachSanPham)
            {
                danhSachSanPhamDataTable.AddDanhSachSanPhamRow(
                    row.ID,
                    row.HangSanXuatID,
                    row.TenHangSanXuat,
                    row.LoaiSanPhamID,
                    row.TenLoai,
                    row.TenSanPham,
                    row.DonGia,
                    row.SoLuong,
                    row.HinhAnh,
                    row.MoTa
                );
            }

            // Mô tả
            string moTa = "Tất cả sản phẩm";

            if (cboLoaiSanPham.SelectedIndex != -1)
                moTa = "Loại: " + cboLoaiSanPham.Text;

            if (cboHangSanXuat.SelectedIndex != -1)
                moTa += " | Hãng: " + cboHangSanXuat.Text;

            ReportParameter reportParameter = new ReportParameter("MoTaKetQuaHienThi", moTa);
            reportViewer.LocalReport.SetParameters(reportParameter);

            reportViewer.RefreshReport();
        }

        private void btnHienThiTatCa_Click(object sender, EventArgs e)
        {
            frmThongKeSanPham_Load(sender, e);
        }
    }
}