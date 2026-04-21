using QuanLyCuaHangMyPham.Data;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using BC = BCrypt.Net.BCrypt;

namespace QuanLyCuaHangMyPham.Forms
{
    public partial class frmDangNhap : Form
    {

        public frmDangNhap()
        {
            InitializeComponent();
            txtMatKhau.UseSystemPasswordChar = true; // Mặc định ẩn bằng dấu chấm hệ thống 
        }

        private void frmDangNhap_Load(object sender, EventArgs e)
        {
            chkHienMatKhau.Checked = false;

            // 1. LÀM MỜ KHUNG PANEL THÀNH MÀU TRẮNG NGÀ
            // Mã (100, 255, 255, 255) -> 100 là độ mờ, ba số 255 là màu Trắng Tinh.
            // Nếu ní muốn khung mờ đục hơn thì tăng số 100 lên (ví dụ 120, 150).
            // Nếu muốn khung trong suốt hơn thì giảm xuống (ví dụ 80, 50).
            groupBox1.BackColor = Color.FromArgb(100, 255, 255, 255);

            // 2. ÉP TẤT CẢ CHỮ BÊN TRONG KHUNG THÀNH MÀU TRẮNG
            foreach (Control c in groupBox1.Controls)
            {
                // Đặc trị cho các dòng chữ (Tên đăng nhập, Mật khẩu) và ô CheckBox
                if (c is Label || c is CheckBox)
                {
                    c.BackColor = Color.Transparent; // Bỏ cái nền đen/xám của chữ
                    c.ForeColor = Color.White;       // Ép chữ thành màu Trắng
                }
                // Đặc trị riêng cho dòng Quên mật khẩu (LinkLabel)
                else if (c is LinkLabel link)
                {
                    link.ForeColor= Color.White;           // Màu chữ mặc định là Trắng
                    link.BackColor = Color.Transparent;
                    link.LinkColor = Color.White;           // Chữ Trắng
                    link.ActiveLinkColor = Color.LightGray; // Khi bấm vào chuyển xám nhạt
                    link.VisitedLinkColor = Color.White;    // Bấm xong vẫn Trắng
                    link.LinkBehavior = LinkBehavior.HoverUnderline; // Chỉ hiện gạch chân khi rê chuột
                }
            }

        }

        private void chkHienMatKhau_CheckedChanged(object sender, EventArgs e)
        {
            // Nếu Check là True (Hiện) thì UseSystemPasswordChar là False và ngược lại 
            txtMatKhau.UseSystemPasswordChar = !chkHienMatKhau.Checked;

            // Đảm bảo PasswordChar không giữ ký tự '*' khi muốn hiện mật khẩu 
            if (chkHienMatKhau.Checked)
            {
                txtMatKhau.PasswordChar = '\0';
            }
        }

        private void btnDangNhap_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.OK;
        }

        private void btnHuy_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
        }





        private void txtMatKhau_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                btnDangNhap_Click(sender, e);
            }
        }

        private void lnkQuenMatKhau_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            //Lấy tên đăng nhập từ TextBox 
            string tenDN = txtTenDangNhap.Text.Trim();

            if (string.IsNullOrEmpty(tenDN))
            {
                MessageBox.Show("Vui lòng nhập tên đăng nhập !", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtTenDangNhap.Focus();
                return;
            }

            // Xác nhận xem người dùng có thực sự muốn Reset không
            var result = MessageBox.Show($"Bạn có chắc muốn đặt lại mật khẩu cho tài khoản '{tenDN}' về mặc định không?",
                                         "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                try
                {
                    using (var _context = new QLCHMPDbContext())
                    {
                        // Tìm tài khoản trong Database
                        var taiKhoan = _context.TaiKhoan.FirstOrDefault(tk => tk.TenDangNhap == tenDN);

                        if (taiKhoan != null)
                        {
                            //Reset mật khẩu về "123" và băm lại bằng BCrypt
                            string matKhauMacDinh = "123";
                            taiKhoan.MatKhau = BC.HashPassword(matKhauMacDinh);

                            _context.SaveChanges();

                            MessageBox.Show($"Mật khẩu đã được đưa về '{matKhauMacDinh}'. Đăng nhập và đổi mật khẩu ngay nhé!",
                                            "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        }
                        else
                        {
                            MessageBox.Show("Tên đăng nhập này không có trong hệ thống!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi hệ thống: " + ex.Message);
                }
            }
        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }
    }
}