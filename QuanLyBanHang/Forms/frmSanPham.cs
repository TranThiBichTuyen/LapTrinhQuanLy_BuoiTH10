using ClosedXML.Excel;
using QuanLyBanHang.Data;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;
namespace QuanLyBanHang.Forms
{
    public partial class frmSanPham : Form
    {
        QLBHDbContext context = new QLBHDbContext(); // Khởi tạo biến ngữ cảnh CSDL
        bool xuLyThem = false; // Kiểm tra có nhấn vào nút Thêm hay không?
        bool xulyTimKiem = false;
        int id; // Lấy mã sản phẩm (dùng cho Sửa và Xóa)
        string imagesFolder = @"F:\LTQL_Nhan\QuanLyBanHang\QuanLyBanHang\Images";
        // Dictionary<string, Image> _imageCache = new Dictionary<string, Image>();

        //string tenAnh = "";
        public frmSanPham()
        {
            InitializeComponent();
        }

        private void BatTatChucNang(bool giaTri)
        {

            btnLuu.Enabled = giaTri;
            btnHuyBo.Enabled = giaTri;
            cboHangSanXuat.Enabled = giaTri;
            cboLoaiSanPham.Enabled = giaTri;
            txtTenSanPham.Enabled = giaTri;
            numSoLuong.Enabled = giaTri;
            numDonGia.Enabled = giaTri;
            txtMoTa.Enabled = giaTri;
            picHinhAnh.Enabled = giaTri;


            btnThem.Enabled = !giaTri;
            btnDoiAnh.Enabled = !giaTri;
            btnSua.Enabled = !giaTri;
            btnXoa.Enabled = !giaTri;
            btnTimKiem.Enabled = !giaTri;
            btnNhap.Enabled = !giaTri;
            btnXuat.Enabled = !giaTri;
        }

        public void LayLoaiSanPhamVaoComboBox()
        {
            cboLoaiSanPham.DataSource = context.LoaiSanPham.ToList();
            cboLoaiSanPham.ValueMember = "ID";
            cboLoaiSanPham.DisplayMember = "TenLoai";
        }
        public void LayHangSanXuatVaoComboBox()
        {
            cboHangSanXuat.DataSource = context.HangSanXuat.ToList();
            cboHangSanXuat.ValueMember = "ID";
            cboHangSanXuat.DisplayMember = "TenHang";
        }

        /* public static string GenerateSlug(string input)
         {
             input = input.ToLower().Trim();

             string[] vietNamChar = new string[]
             {
                 "aAeEoOuUiIdDyY",
                 "áàạảãâấầậẩẫăắằặẳẵ",
                 "ÁÀẠẢÃÂẤẦẬẨẪĂẮẰẶẲẴ",
                 "éèẹẻẽêếềệểễ",
                 "ÉÈẸẺẼÊẾỀỆỂỄ",
                 "óòọỏõôốồộổỗơớờợởỡ",
                 "ÓÒỌỎÕÔỐỒỘỔỖƠỚỜỢỞỠ",
                 "úùụủũưứừựửữ",
                 "ÚÙỤỦŨƯỨỪỰỬỮ",
                 "íìịỉĩ",
                 "ÍÌỊỈĨ",
                 "đ",
                 "Đ",
                 "ýỳỵỷỹ",
                 "ÝỲỴỶỸ"
             };

             for (int i = 1; i < vietNamChar.Length; i++)
                 for (int j = 0; j < vietNamChar[i].Length; j++)
                     input = input.Replace(vietNamChar[i][j], vietNamChar[0][i - 1]);

             input = Regex.Replace(input, @"\s+", "-");
             input = Regex.Replace(input, @"[^a-z0-9\-]", "");

             return input;
         }
        */
        private void frmSanPham_Load(object sender, EventArgs e)
        {

            BatTatChucNang(false);
            LayLoaiSanPhamVaoComboBox();
            LayHangSanXuatVaoComboBox();

            dataGridView.DataError += (s, e) =>
            {
                e.ThrowException = false;
            };

            dataGridView.AutoGenerateColumns = false;
            var col = (DataGridViewImageColumn)dataGridView.Columns["HinhAnh"];
            col.ImageLayout = DataGridViewImageCellLayout.Zoom;
            dataGridView.RowTemplate.Height = 70;

            List<DanhSachSanPham> sp = new List<DanhSachSanPham>();
            sp = context.SanPham.Select(r => new DanhSachSanPham
            {
                ID = r.ID,
                LoaiSanPhamID = r.LoaiSanPhamID,
                TenLoai = r.LoaiSanPham.TenLoai,
                HangSanXuatID = r.HangSanXuatID,
                TenHangSanXuat = r.HangSanXuat.TenHangSanXuat,
                TenSanPham = r.TenSanPham,
                SoLuong = r.SoLuong,
                DonGia = r.DonGia,
                MoTa = r.MoTa,
                HinhAnh = r.HinhAnh
            }).ToList();

            BindingSource bindingSource = new BindingSource();
            bindingSource.DataSource = sp;

            cboLoaiSanPham.DataBindings.Clear();
            cboLoaiSanPham.DataBindings.Add("SelectedValue", bindingSource, "LoaiSanPhamID", false, DataSourceUpdateMode.Never);

            cboHangSanXuat.DataBindings.Clear();
            cboHangSanXuat.DataBindings.Add("SelectedValue", bindingSource, "HangSanXuatID", false, DataSourceUpdateMode.Never);

            txtTenSanPham.DataBindings.Clear();
            txtTenSanPham.DataBindings.Add("Text", bindingSource, "TenSanPham", false, DataSourceUpdateMode.Never);

            txtMoTa.DataBindings.Clear();
            txtMoTa.DataBindings.Add("Text", bindingSource, "MoTa", false, DataSourceUpdateMode.Never);

            numSoLuong.DataBindings.Clear();
            numSoLuong.DataBindings.Add("Value", bindingSource, "SoLuong", false, DataSourceUpdateMode.Never);

            numDonGia.DataBindings.Clear();
            numDonGia.DataBindings.Add("Value", bindingSource, "DonGia", false, DataSourceUpdateMode.Never);

            picHinhAnh.DataBindings.Clear();
            Binding hinhAnh = new Binding("ImageLocation", bindingSource, "HinhAnh");
            hinhAnh.Format += (s, e) =>
            {
                if (e.Value == null || string.IsNullOrEmpty(e.Value.ToString()))
                    e.Value = null;
                else
                    e.Value = Path.Combine(imagesFolder, e.Value.ToString());
            };
            picHinhAnh.DataBindings.Add(hinhAnh);


            dataGridView.DataSource = bindingSource;


        }


        private void btnThem_Click(object sender, EventArgs e)
        {
            xuLyThem = true;
            BatTatChucNang(true);
            cboLoaiSanPham.Text = "";
            cboHangSanXuat.Text = "";
            txtTenSanPham.Clear();
            txtMoTa.Clear();
            numSoLuong.Value = 0;
            numDonGia.Value = 0;
            picHinhAnh.Image = null;
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            xuLyThem = false;
            BatTatChucNang(true);
            id = Convert.ToInt32(dataGridView.CurrentRow.Cells["ID"].Value.ToString());
        }

        private void btnLuu_Click(object sender, EventArgs e)

        {
            // ===== VALIDATE =====
            if (string.IsNullOrWhiteSpace(cboLoaiSanPham.Text))
            {
                MessageBox.Show("Vui lòng chọn loại sản phẩm.", "Lỗi");
                return;
            }
            if (string.IsNullOrWhiteSpace(cboHangSanXuat.Text))
            {
                MessageBox.Show("Vui lòng chọn hãng sản xuất.", "Lỗi");
                return;
            }
            if (string.IsNullOrWhiteSpace(txtTenSanPham.Text))
            {
                MessageBox.Show("Vui lòng nhập tên sản phẩm.", "Lỗi");
                return;
            }
            if (numSoLuong.Value <= 0)
            {
                MessageBox.Show("Số lượng phải lớn hơn 0.", "Lỗi");
                return;
            }
            if (numDonGia.Value <= 0)
            {
                MessageBox.Show("Đơn giá phải lớn hơn 0.", "Lỗi");
                return;
            }

            // lấy tên ảnh từ ImageLocation
            string tenAnh = null;
            if (!string.IsNullOrEmpty(picHinhAnh.ImageLocation))
                tenAnh = Path.GetFileName(picHinhAnh.ImageLocation);

            // ===== XỬ LÝ THÊM / SỬA =====
            if (xuLyThem) // THÊM
            {
                SanPham sp = new SanPham
                {
                    TenSanPham = txtTenSanPham.Text,
                    LoaiSanPhamID = (int)cboLoaiSanPham.SelectedValue,
                    HangSanXuatID = (int)cboHangSanXuat.SelectedValue,
                    SoLuong = (int)numSoLuong.Value,
                    DonGia = (int)numDonGia.Value,
                    MoTa = txtMoTa.Text,
                    HinhAnh = tenAnh
                };

                context.SanPham.Add(sp);
                context.SaveChanges();

                MessageBox.Show("Thêm sản phẩm thành công!");
            }
            else // SỬA
            {
                SanPham sp = context.SanPham.Find(id);
                if (sp != null)
                {
                    sp.TenSanPham = txtTenSanPham.Text;
                    sp.LoaiSanPhamID = (int)cboLoaiSanPham.SelectedValue;
                    sp.HangSanXuatID = (int)cboHangSanXuat.SelectedValue;
                    sp.SoLuong = (int)numSoLuong.Value;
                    sp.DonGia = (int)numDonGia.Value;
                    sp.MoTa = txtMoTa.Text;

                    // chỉ cập nhật ảnh nếu có chọn ảnh
                    if (!string.IsNullOrEmpty(tenAnh))
                        sp.HinhAnh = tenAnh;

                    context.SaveChanges();
                    MessageBox.Show("Cập nhật sản phẩm thành công!");
                }
            }

            BatTatChucNang(false);
            frmSanPham_Load(sender, e);
        }



        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Xác nhận xóa sản phẩm " + txtTenSanPham.Text + "?", "Xóa", MessageBoxButtons.YesNo, MessageBoxIcon.Question) ==
DialogResult.Yes)
            {
                id = Convert.ToInt32(dataGridView.CurrentRow.Cells["ID"].Value.ToString());
                SanPham sp = context.SanPham.Find(id);
                if (sp != null)
                {
                    context.SanPham.Remove(sp);
                }
                context.SaveChanges();

                frmSanPham_Load(sender, e);
            }
        }

        private void btnHuyBo_Click(object sender, EventArgs e)
        {
            frmSanPham_Load(sender, e);
        }

        private void btnDoiAnh_Click(object sender, EventArgs e)
        {
            OpenFileDialog ofd = new OpenFileDialog();
            ofd.Title = "Chọn ảnh sản phẩm";
            ofd.Filter = "Image Files|*.jpg;*.jpeg;*.png";

            if (ofd.ShowDialog() == DialogResult.OK)
            {
                // tạo thư mục Images nếu chưa có
                if (!Directory.Exists(imagesFolder))
                    Directory.CreateDirectory(imagesFolder);

                // tạo tên ảnh mới để không trùng
                string tenAnh = Guid.NewGuid().ToString() + Path.GetExtension(ofd.FileName);

                // đường dẫn lưu ảnh
                string duongDanLuu = Path.Combine(imagesFolder, tenAnh);

                // copy ảnh vào thư mục Images
                File.Copy(ofd.FileName, duongDanLuu, true);

                // hiển thị ảnh (QUAN TRỌNG)
                picHinhAnh.ImageLocation = duongDanLuu;
                picHinhAnh.SizeMode = PictureBoxSizeMode.Zoom;
            }
        }

        private void btnTimKiem_Click(object sender, EventArgs e)
        {
            xulyTimKiem = true;
            xuLyThem = false;
            BatTatChucNang(false);
            txtTenSanPham.Enabled = true;
            txtTenSanPham.Focus();
        }

        private void txtTenSanPham_TextChanged(object sender, EventArgs e)
        {
            if (!xulyTimKiem) return;

            string key = txtTenSanPham.Text.Trim();

            var sp = context.SanPham
                .Where(r => r.TenSanPham.Contains(key))
                .Select(r => new DanhSachSanPham
                {
                    ID = r.ID,
                    LoaiSanPhamID = r.LoaiSanPhamID,
                    TenLoai = r.LoaiSanPham.TenLoai,
                    HangSanXuatID = r.HangSanXuatID,
                    TenHangSanXuat = r.HangSanXuat.TenHangSanXuat,
                    TenSanPham = r.TenSanPham,
                    SoLuong = r.SoLuong,
                    DonGia = r.DonGia,
                    MoTa = r.MoTa,
                    HinhAnh = r.HinhAnh
                })
                .ToList();

            dataGridView.DataSource = sp;
        }



        private void btnNhap_Click(object sender, EventArgs e)
        {
            OpenFileDialog openFileDialog = new OpenFileDialog();
            openFileDialog.Title = "Nhập dữ liệu từ tập tin Excel";
            openFileDialog.Filter = "Tập tin Excel|*.xls;*.xlsx";
            openFileDialog.Multiselect = false;

            if (openFileDialog.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    DataTable table = new DataTable();

                    using (XLWorkbook workbook = new XLWorkbook(openFileDialog.FileName))
                    {
                        IXLWorksheet worksheet = workbook.Worksheet(1);
                        bool firstRow = true;
                        string readRange = "";

                        foreach (IXLRow row in worksheet.RowsUsed())
                        {
                            if (firstRow)
                            {
                                readRange = "1:" + row.LastCellUsed().Address.ColumnNumber;

                                foreach (IXLCell cell in row.Cells(readRange))
                                {
                                    table.Columns.Add(cell.Value.ToString());
                                }

                                firstRow = false;
                            }
                            else
                            {
                                table.Rows.Add();
                                int cellIndex = 0;

                                foreach (IXLCell cell in row.Cells(readRange))
                                {
                                    table.Rows[table.Rows.Count - 1][cellIndex] = cell.Value.ToString();
                                    cellIndex++;
                                }
                            }
                        }

                        if (table.Rows.Count > 0)
                        {
                            foreach (DataRow r in table.Rows)
                            {
                                SanPham sp = new SanPham();

                                sp.LoaiSanPhamID = Convert.ToInt32(r["LoaiSanPhamID"]);
                                sp.HangSanXuatID = Convert.ToInt32(r["HangSanXuatID"]);
                                sp.TenSanPham = r["TenSanPham"].ToString();
                                sp.DonGia = Convert.ToInt32(r["DonGia"]);
                                sp.SoLuong = Convert.ToInt32(r["SoLuong"]);
                                sp.HinhAnh = r["HinhAnh"].ToString();

                                context.SanPham.Add(sp);
                            }

                            context.SaveChanges();

                            MessageBox.Show(
                                "Đã nhập thành công " + table.Rows.Count + " dòng.",
                                "Thành công",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Information
                            );

                            frmSanPham_Load(sender, e);
                        }
                        else
                        {
                            MessageBox.Show("Tập tin Excel rỗng.");
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message, "Lỗi");
                }
            }
        }
        private void btnXuat_Click(object sender, EventArgs e)
        {
            SaveFileDialog saveFileDialog = new SaveFileDialog();
            saveFileDialog.Title = "Xuất dữ liệu ra tập tin Excel";
            saveFileDialog.Filter = "Tập tin Excel|*.xlsx";
            saveFileDialog.FileName = "KhachHang.xlsx";

            if (saveFileDialog.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    DataTable table = new DataTable();

                    table.Columns.AddRange(new DataColumn[6] {
                    new DataColumn("LoaiSanPham", typeof(int)),
                    new DataColumn("HangSanXuatID", typeof(int)),
                    new DataColumn("TenSanPham", typeof(string)),
                    new DataColumn("DonGia", typeof(int)),
                    new DataColumn("SoLuong", typeof(int)),
                    new DataColumn("HinhAnh", typeof(string))
                });
                    var sanPham = context.SanPham.ToList();

                    foreach (var p in sanPham)
                    {
                        table.Rows.Add(
                            p.LoaiSanPhamID,
                            p.HangSanXuatID,
                            p.TenSanPham,
                            p.DonGia,
                            p.SoLuong,
                            p.HinhAnh
                        );
                    }

                    using (XLWorkbook wb = new XLWorkbook())
                    {
                        var sheet = wb.Worksheets.Add(table, "sanPham");
                        sheet.Columns().AdjustToContents();
                        wb.SaveAs(saveFileDialog.FileName);
                    }

                    MessageBox.Show("Xuất Excel thành công!");
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }
            }
        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            DialogResult traloi = MessageBox.Show("Bạn có chắc muốn thoát không?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (traloi == DialogResult.Yes)
            {
                this.Close();
            }
        }

        private void dataGridView_CellFormatting_1(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (dataGridView.Columns[e.ColumnIndex].Name == "HinhAnh" && e.Value != null)
            {
                string path = Path.Combine(imagesFolder, e.Value.ToString());

                if (File.Exists(path))
                {
                    Image img = Image.FromFile(path);
                    e.Value = new Bitmap(img, 60, 60);
                }
                else
                {
                    e.Value = null; // hoặc ảnh mặc định
                }
            }
        }

        private void dataGridView_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dataGridView.Rows[e.RowIndex];

                string hinh = dataGridView.CurrentRow.Cells["HinhAnh"].Value?.ToString();

                string path = Path.Combine(Application.StartupPath, "Images", hinh);

                if (File.Exists(path))
                {
                    picHinhAnh.Image = Image.FromFile(path);
                }
            }
        }

        private void frmSanPham_HelpRequested(object sender, HelpEventArgs hlpevent)
        {
            string helpPath = Path.Combine(Application.StartupPath, "Help", "SanPham.html");

            System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo
            {
                FileName = helpPath,
                UseShellExecute = true  // Mở bằng trình duyệt mặc định
            });

            hlpevent.Handled = true;
        }

    }
}
