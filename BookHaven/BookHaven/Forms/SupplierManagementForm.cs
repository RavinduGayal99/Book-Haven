using BookHaven.BLL.Services;
using BookHaven.DAL.Models;
using System;
using System.Windows.Forms;

namespace BookHaven.Forms
{
    public partial class SupplierManagementForm : Form
    {
        private readonly SupplierService _supplierService;
        public SupplierManagementForm()
        {
            InitializeComponent();
            _supplierService = new SupplierService();
        }

        private void SupplierManagementForm_Load(object sender, EventArgs e)
        {
            LoadSuppliers();
        }

        private void LoadSuppliers()
        {
            try
            {
                dgvSuppliers.DataSource = _supplierService.GetAllSuppliers();
                dgvSuppliers.Columns["SupplierID"].Visible = false;
            }
            catch (Exception ex) { MessageBox.Show("Failed to load suppliers: " + ex.Message, "Error"); }
        }

        private void dgvSuppliers_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvSuppliers.SelectedRows.Count > 0)
            {
                var row = dgvSuppliers.SelectedRows[0];
                txtSupplierID.Text = row.Cells["SupplierID"].Value.ToString();
                txtName.Text = row.Cells["Name"].Value.ToString();
                txtContactInfo.Text = row.Cells["ContactInfo"].Value.ToString();
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            txtSupplierID.Clear();
            txtName.Clear();
            txtContactInfo.Clear();
            dgvSuppliers.ClearSelection();
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            try
            {
                var supplier = new Supplier { Name = txtName.Text, ContactInfo = txtContactInfo.Text };
                _supplierService.AddSupplier(supplier);
                LoadSuppliers();
                MessageBox.Show("Supplier added successfully!", "Success");
            }
            catch (Exception ex) { MessageBox.Show("Error adding supplier: " + ex.Message, "Error"); }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtSupplierID.Text)) { MessageBox.Show("Please select a supplier to update.", "Warning"); return; }
            try
            {
                var supplier = new Supplier { SupplierID = int.Parse(txtSupplierID.Text), Name = txtName.Text, ContactInfo = txtContactInfo.Text };
                _supplierService.UpdateSupplier(supplier);
                LoadSuppliers();
                MessageBox.Show("Supplier updated successfully!", "Success");
            }
            catch (Exception ex) { MessageBox.Show("Error updating supplier: " + ex.Message, "Error"); }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtSupplierID.Text)) { MessageBox.Show("Please select a supplier to delete.", "Warning"); return; }
            if (MessageBox.Show("Are you sure?", "Confirm Delete", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                try
                {
                    _supplierService.DeleteSupplier(int.Parse(txtSupplierID.Text));
                    LoadSuppliers();
                    btnClear_Click(null, null);
                    MessageBox.Show("Supplier deleted successfully!", "Success");
                }
                catch (Exception ex) { MessageBox.Show("Error deleting supplier: " + ex.Message, "Error"); }
            }
        }
    }
}