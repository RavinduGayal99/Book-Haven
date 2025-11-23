using BookHaven.BLL.Services;
using BookHaven.DAL.Models;
using System;
using System.Windows.Forms;

namespace BookHaven.Forms
{
    public partial class UserManagementForm : Form
    {
        private readonly UserService _userService;
        public UserManagementForm()
        {
            InitializeComponent();
            _userService = new UserService();
        }

        private void UserManagementForm_Load(object sender, EventArgs e)
        {
            LoadUsers();
            LoadRoles();
        }

        private void LoadUsers()
        {
            try
            {
                dgvUsers.DataSource = _userService.GetAllUsers();
                dgvUsers.Columns["UserID"].Visible = false;
                dgvUsers.Columns["Password"].Visible = false; // Don't show password
                dgvUsers.Columns["Role"].DisplayIndex = 2; // Move Role column
            }
            catch (Exception ex) { MessageBox.Show("Failed to load users: " + ex.Message, "Error"); }
        }

        private void LoadRoles()
        {
            try
            {
                cmbRole.DataSource = _userService.GetAllRoles();
                cmbRole.DisplayMember = "RoleName";
                cmbRole.ValueMember = "RoleID";
            }
            catch (Exception ex) { MessageBox.Show("Failed to load roles: " + ex.Message, "Error"); }
        }

        private void dgvUsers_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvUsers.SelectedRows.Count > 0)
            {
                var user = (User)dgvUsers.SelectedRows[0].DataBoundItem;
                txtUserID.Text = user.UserID.ToString();
                txtUsername.Text = user.Username;
                cmbRole.SelectedValue = user.RoleID;
                txtPassword.Clear(); // Clear password field for security
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            txtUserID.Clear();
            txtUsername.Clear();
            txtPassword.Clear();
            cmbRole.SelectedIndex = -1;
            dgvUsers.ClearSelection();
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtPassword.Text)) { MessageBox.Show("Password is required for new users.", "Warning"); return; }
            try
            {
                var user = new User { Username = txtUsername.Text, Password = txtPassword.Text, RoleID = (int)cmbRole.SelectedValue };
                _userService.AddUser(user);
                LoadUsers();
                MessageBox.Show("User added successfully!", "Success");
            }
            catch (Exception ex) { MessageBox.Show("Error adding user: " + ex.Message, "Error"); }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtUserID.Text)) { MessageBox.Show("Please select a user to update.", "Warning"); return; }
            try
            {
                var user = new User { UserID = int.Parse(txtUserID.Text), Username = txtUsername.Text, Password = txtPassword.Text, RoleID = (int)cmbRole.SelectedValue };
                _userService.UpdateUser(user);
                LoadUsers();
                MessageBox.Show("User updated successfully!", "Success");
            }
            catch (Exception ex) { MessageBox.Show("Error updating user: " + ex.Message, "Error"); }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtUserID.Text)) { MessageBox.Show("Please select a user to delete.", "Warning"); return; }
            if (MessageBox.Show("Are you sure?", "Confirm Delete", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                try
                {
                    _userService.DeleteUser(int.Parse(txtUserID.Text));
                    LoadUsers();
                    btnClear_Click(null, null);
                    MessageBox.Show("User deleted successfully!", "Success");
                }
                catch (Exception ex) { MessageBox.Show("Error deleting user: " + ex.Message, "Error"); }
            }
        }
    }
}