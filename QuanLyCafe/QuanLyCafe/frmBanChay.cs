using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;

namespace QuanLyCafe
{
    public partial class frmBanChay : Form
    {
        public frmBanChay()
        {
            InitializeComponent();
        }
        private void LoadData()
        {
            string strSQL = $@"SELECT DU.TenDU, SUM(CTHD.SoLuong) AS SoLuongBan
                                FROM ChiTietHoaDon CTHD
                                INNER JOIN DoUong DU ON CTHD.MaDU = DU.MaDU
                                INNER JOIN HoaDon HD ON CTHD.MaHD = HD.MaHD
                                WHERE HD.NgayLap BETWEEN '{dtDFrom.Value:yyyyMMdd}' AND '{dtDTo.Value:yyyyMMdd}'
                                GROUP BY DU.TenDU
                                ORDER BY SoLuongBan DESC";
            DataTable dt = ConnectSQL.Load(strSQL);

            // Clear series cũ
            chart1.Series.Clear();

            // Tạo series mới
            Series series = new Series("Đồ uống bán chạy");
            series.ChartType = SeriesChartType.Column; // Biểu đồ cột
            Series series1 = new Series("Đồ uống bán chạy nhất");
            series1.ChartType = SeriesChartType.Column;

            // Đổ dữ liệu từ DataTable vào biểu đồ
            foreach (DataRow row in dt.Rows)
            {
                string tenDoUong = row["TenDU"].ToString();
                int soLuong = int.Parse(row["SoLuongBan"].ToString());
                series.Points.AddXY(tenDoUong, soLuong);
            }

            // Thêm series vào chart
            chart1.Series.Add(series);
            chart1.Series.Add(series1);

            // Tuỳ chỉnh hiển thị
            chart1.ChartAreas[0].AxisX.Title = "Tên đồ uống";
            chart1.ChartAreas[0].AxisY.Title = "Số lượng bán";
            chart1.ChartAreas[0].AxisX.Interval = 1; // hiện đủ tên trên trục X

            // Đổi màu cột có đồ uống bán chạy nhất
            int maxValue = 0;
            foreach (DataPoint point in series.Points)
            {
                int value = (int)point.YValues[0];
                if (value > maxValue)
                    maxValue = value;
            }
            foreach (DataPoint point in series.Points)
            {
                if ((int)point.YValues[0] == maxValue)
                {
                    point.Color = System.Drawing.Color.Orange;
                }
                else
                {
                    point.Color = System.Drawing.Color.SteelBlue; // màu mặc định
                }
            }
        }
        private void frmBanChay_Load(object sender, EventArgs e)
        {
            LoadData();
        }

        private void btnThanhToan_Click(object sender, EventArgs e)
        {
            LoadData();
        }
    }
}
