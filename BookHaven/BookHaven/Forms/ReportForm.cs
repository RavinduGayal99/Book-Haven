using BookHaven.BLL.Services;
using System;
using System.Windows.Forms;

namespace BookHaven.Forms
{
    public partial class ReportForm : Form
    {
        private readonly ReportService _reportService;
        public ReportForm()
        {
            InitializeComponent();
            _reportService = new ReportService();
        }

        private void ReportForm_Load(object sender, EventArgs e)
        {
            // Set default dates to the current month
            dtpStartDate.Value = new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1);
            dtpEndDate.Value = DateTime.Now;
        }

        private void btnGenerateReport_Click(object sender, EventArgs e)
        {
            try
            {
                DateTime startDate = dtpStartDate.Value.Date;
                DateTime endDate = dtpEndDate.Value.Date.AddDays(1).AddTicks(-1); // End of the selected day

                // 1. Get Summary Metrics
                lblTotalSalesValue.Text = _reportService.GetTotalSales(startDate, endDate).ToString("C");
                lblBooksSoldValue.Text = _reportService.GetTotalBooksSold(startDate, endDate).ToString();

                // 2. Get Best-Selling Books
                dgvBestSellers.DataSource = _reportService.GetBestSellingBooks(startDate, endDate, 10);

                // 3. Get Low Stock Items
                int threshold = (int)numLowStockThreshold.Value;
                dgvLowStock.DataSource = _reportService.GetLowStockItems(threshold);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Failed to generate report: " + ex.Message, "Error");
            }
        }
    }
}