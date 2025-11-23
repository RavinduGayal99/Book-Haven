using BookHaven.DAL.Models;
using System;
using System.Windows.Forms;

namespace BookHaven.Forms
{
    public partial class MainForm : Form
    {
        private readonly User _currentUser;
        public MainForm(User user)
        {
            InitializeComponent();
            _currentUser = user;
            SetupFormForUserRole();
        }

        private void SetupFormForUserRole()
        {
            lblStatus.Text = $"User: {_currentUser.Username} | Role: {_currentUser.Role.RoleName}";
            bool isAdmin = _currentUser.Role.RoleName == "Admin";
            managementToolStripMenuItem.Visible = isAdmin;
            reportsToolStripMenuItem.Visible = isAdmin;
            inventoryToolStripMenuItem.Visible = isAdmin;
        }

        // --- File Menu ---
        private void exitToolStripMenuItem_Click(object sender, EventArgs e) { Application.Exit(); }
        private void logoutToolStripMenuItem_Click(object sender, EventArgs e) { this.Hide(); new LoginForm().Show(); this.Close(); }

        // --- Sales Menu ---
        private void newSalePOSToolStripMenuItem_Click(object sender, EventArgs e) { new POSForm().ShowDialog(this); }

        // --- Inventory Menu ---
        private void manageBooksToolStripMenuItem_Click(object sender, EventArgs e) { new BookManagementForm().ShowDialog(this); }

        // --- Management Menu (FULLY IMPLEMENTED) ---
        private void manageCustomersToolStripMenuItem_Click(object sender, EventArgs e)
        {
            new CustomerManagementForm().ShowDialog(this);
        }

        private void manageSuppliersToolStripMenuItem_Click(object sender, EventArgs e)
        {
            new SupplierManagementForm().ShowDialog(this);
        }

        private void manageDiscountsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            new DiscountManagementForm().ShowDialog(this);
        }

        private void manageUsersToolStripMenuItem_Click(object sender, EventArgs e)
        {
            new UserManagementForm().ShowDialog(this);
        }

        // --- Reports Menu (FULLY IMPLEMENTED) ---
        private void salesInventoryReportToolStripMenuItem_Click(object sender, EventArgs e)
        {
            new ReportForm().ShowDialog(this);
        }
    }
}