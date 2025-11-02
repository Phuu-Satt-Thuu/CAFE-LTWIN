using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace QuanLyCafe
{
    public partial class frmDoiMatKhau : Form
    {
        public frmDoiMatKhau()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void btnDoiMatKhau_Click(object sender, EventArgs e)
        {
            if (txtMatKhauCu.Text != frmDangNhap.MatKhau)
            {
                MessageBox.Show("Mật khẩu cũ không trùng khớp");
                txtMatKhauCu.Focus();
                return;
            }
            if (string.IsNullOrEmpty(txtMatKhauMoi.Text))
            {
                MessageBox.Show("Mật khẩu mới không được trống");
                txtMatKhauMoi.Focus();
                return;
            }
            if (txtMatKhauMoi.Text != txtXacNhanMatKhau.Text)
            {
                MessageBox.Show("Nhập lại mật khẩu không đúng");
                txtXacNhanMatKhau.Focus();
                return;
            }
            string strSQL=$@"UPDATE NhanVien SET MatKhau='{txtMatKhauMoi.Text}' WHERE MaNV='{frmDangNhap.MaNV}'";
            ConnectSQL.RunQuery(strSQL);
            MessageBox.Show("Đổi mật khẩu thành công");
            this.Close();
        }
    }
}
