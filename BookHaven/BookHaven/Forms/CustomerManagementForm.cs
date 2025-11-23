using System;
using System.Windows.Forms;
using System.Xml.Linq;
using BookHaven.BLL.Services;
using BookHaven.DAL.Models;

namespace BookHaven.Forms
{
    public partial class CustomerManagementForm : Form
    {
        private readonly CustomerService _customerService;
        public CustomerManagementForm()
        {
            InitializeComponent();
            _customerService = new CustomerService();
        }

        private void CustomerManagementForm_Load(object sender, EventArgs e)
        {
            LoadCustomers();
        }

        private void LoadCustomers()
        {
            try
            {
                dgvCustomers.DataSource = _customerService.GetAllCustomers();
                dgvCustomers.Columns["CustomerID"].Visible = false;
            }
            catch (Exception ex) { MessageBox.Show("Failed to load customers: " + ex.Message, "Error"); }
        }

        private void dgvCustomers_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvCustomers.SelectedRows.Count > 0)
            {
                var row = dgvCustomers.SelectedRows[0];
                txtCustomerID.Text = row.Cells["CustomerID"].Value.ToString();
                txtName.Text = row.Cells["Name"].Value.ToString();
                txtContactInfo.Text = row.Cells["ContactInfo"].Value.ToString();
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            txtCustomerID.Clear();
            txtName.Clear();
            txtContactInfo.Clear();
            dgvCustomers.ClearSelection();
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            try
            {
                var customer = new Customer { Name = txtName.Text, ContactInfo = txtContactInfo.Text };
                _customerService.AddCustomer(customer);
                LoadCustomers();
                MessageBox.Show("Customer added successfully!", "Success");
            }
            catch (Exception ex) { MessageBox.Show("Error adding customer: " + ex.Message, "Error"); }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtCustomerID.Text)) { MessageBox.Show("Please select a customer to update.", "Warning"); return; }
            try
            {
                var customer = new Customer { CustomerID = int.Parse(txtCustomerID.Text), Name = txtName.Text, ContactInfo = txtContactInfo.Text };
                _customerService.UpdateCustomer(customer);
                LoadCustomers();
                MessageBox.Show("Customer updated successfully!", "Success");
            }
            catch (Exception ex) { MessageBox.Show("Error updating customer: " + ex.Message, "Error"); }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtCustomerID.Text)) { MessageBox.Show("Please select a customer to delete.", "Warning"); return; }
            if (MessageBox.Show("Are you sure?", "Confirm Delete", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                try
                {
                    _customerService.DeleteCustomer(int.Parse(txtCustomerID.Text));
                    LoadCustomers();
                    btnClear_Click(null, null);
                    MessageBox.Show("Customer deleted successfully!", "Success");
                }
                catch (Exception ex) { MessageBox.Show("Error deleting customer: " + ex.Message, "Error"); }
            }
        }
    }
}