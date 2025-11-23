using BookHaven.BLL.Services;
using BookHaven.DAL.Models;
using System;
using System.Windows.Forms;

namespace BookHaven.Forms
{
    public partial class BookManagementForm : Form
    {
        private readonly BookService _bookService;
        public BookManagementForm() { InitializeComponent(); _bookService = new BookService(); }
        private void BookManagementForm_Load(object sender, EventArgs e) { LoadBooks(); }
        private void LoadBooks()
        {
            try
            {
                dgvBooks.DataSource = _bookService.GetAllBooks();
                dgvBooks.Columns["BookID"].Visible = false;
            }
            catch (Exception ex) { MessageBox.Show("Failed to load books: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }
        private void dgvBooks_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvBooks.SelectedRows.Count > 0)
            {
                var row = dgvBooks.SelectedRows[0];
                txtBookID.Text = row.Cells["BookID"].Value.ToString();
                txtISBN.Text = row.Cells["ISBN"].Value.ToString();
                txtTitle.Text = row.Cells["Title"].Value.ToString();
                txtAuthor.Text = row.Cells["Author"].Value.ToString();
                txtGenre.Text = row.Cells["Genre"].Value.ToString();
                txtPrice.Text = row.Cells["Price"].Value.ToString();
                txtStock.Text = row.Cells["StockQuantity"].Value.ToString();
            }
        }
        private void btnClear_Click(object sender, EventArgs e)
        {
            txtBookID.Clear(); txtISBN.Clear(); txtTitle.Clear(); txtAuthor.Clear(); txtGenre.Clear(); txtPrice.Clear(); txtStock.Clear();
            dgvBooks.ClearSelection();
        }
        private void btnAdd_Click(object sender, EventArgs e)
        {
            try
            {
                var book = new Book { ISBN = txtISBN.Text, Title = txtTitle.Text, Author = txtAuthor.Text, Genre = txtGenre.Text, Price = decimal.Parse(txtPrice.Text), StockQuantity = int.Parse(txtStock.Text) };
                _bookService.AddBook(book);
                LoadBooks();
                MessageBox.Show("Book added successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex) { MessageBox.Show("Error adding book: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }
        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtBookID.Text)) { MessageBox.Show("Please select a book to update.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
            try
            {
                var book = new Book { BookID = int.Parse(txtBookID.Text), ISBN = txtISBN.Text, Title = txtTitle.Text, Author = txtAuthor.Text, Genre = txtGenre.Text, Price = decimal.Parse(txtPrice.Text), StockQuantity = int.Parse(txtStock.Text) };
                _bookService.UpdateBook(book);
                LoadBooks();
                MessageBox.Show("Book updated successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex) { MessageBox.Show("Error updating book: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }
        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtBookID.Text)) { MessageBox.Show("Please select a book to delete.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
            if (MessageBox.Show("Are you sure you want to delete this book?", "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                try
                {
                    _bookService.DeleteBook(int.Parse(txtBookID.Text));
                    LoadBooks();
                    btnClear_Click(null, null);
                    MessageBox.Show("Book deleted successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex) { MessageBox.Show("Error deleting book: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error); }
            }
        }
    }
}