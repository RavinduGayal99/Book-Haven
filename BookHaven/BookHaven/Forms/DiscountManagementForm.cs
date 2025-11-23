using BookHaven.BLL.Services;
using BookHaven.DAL.Models;
using System;
using System.Windows.Forms;

namespace BookHaven.Forms
{
    public partial class DiscountManagementForm : Form
    {
        private readonly DiscountService _discountService;
        public DiscountManagementForm()
        {
            InitializeComponent();
            _discountService = new DiscountService();
        }

        private void DiscountManagementForm_Load(object sender, EventArgs e)
        {
            LoadDiscounts();
        }

        private void LoadDiscounts()
        {
            try
            {
                dgvDiscounts.DataSource = _discountService.GetAllDiscounts();
                dgvDiscounts.Columns["DiscountID"].Visible = false;
            }
            catch (Exception ex) { MessageBox.Show("Failed to load discounts: " + ex.Message, "Error"); }
        }

        private void dgvDiscounts_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvDiscounts.SelectedRows.Count > 0)
            {
                var row = dgvDiscounts.SelectedRows[0];
                txtDiscountID.Text = row.Cells["DiscountID"].Value.ToString();
                txtDiscountName.Text = row.Cells["DiscountName"].Value.ToString();
                txtPercentage.Text = row.Cells["Percentage"].Value.ToString();
                chkIsActive.Checked = (bool)row.Cells["IsActive"].Value;
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            txtDiscountID.Clear();
            txtDiscountName.Clear();
            txtPercentage.Clear();
            chkIsActive.Checked = true;
            dgvDiscounts.ClearSelection();
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            try
            {
                var discount = new Discount
                {
                    DiscountName = txtDiscountName.Text,
                    Percentage = decimal.Parse(txtPercentage.Text),
                    IsActive = chkIsActive.Checked
                };
                _discountService.AddDiscount(discount);
                LoadDiscounts();
                MessageBox.Show("Discount added successfully!", "Success");
            }
            catch (Exception ex) { MessageBox.Show("Error adding discount: " + ex.Message, "Error"); }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtDiscountID.Text)) { MessageBox.Show("Please select a discount to update.", "Warning"); return; }
            try
            {
                var discount = new Discount
                {
                    DiscountID = int.Parse(txtDiscountID.Text),
                    DiscountName = txtDiscountName.Text,
                    Percentage = decimal.Parse(txtPercentage.Text),
                    IsActive = chkIsActive.Checked
                };
                _discountService.UpdateDiscount(discount);
                LoadDiscounts();
                MessageBox.Show("Discount updated successfully!", "Success");
            }
            catch (Exception ex) { MessageBox.Show("Error updating discount: " + ex.Message, "Error"); }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtDiscountID.Text)) { MessageBox.Show("Please select a discount to delete.", "Warning"); return; }
            if (MessageBox.Show("Are you sure?", "Confirm Delete", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                try
                {
                    _discountService.DeleteDiscount(int.Parse(txtDiscountID.Text));
                    LoadDiscounts();
                    btnClear_Click(null, null);
                    MessageBox.Show("Discount deleted successfully!", "Success");
                }
                catch (Exception ex) { MessageBox.Show("Error deleting discount: " + ex.Message, "Error"); }
            }
        }
    }
}