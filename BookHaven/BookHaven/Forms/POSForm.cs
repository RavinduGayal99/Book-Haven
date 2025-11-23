using BookHaven.BLL.Services;
using BookHaven.DAL.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Windows.Forms;

namespace BookHaven.Forms
{
    public partial class POSForm : Form
    {
        private readonly BookService _bookService;
        private readonly SaleService _saleService;
        private readonly CustomerService _customerService;
        private BindingList<SaleItem> _cart = new BindingList<SaleItem>();
        private List<Book> _availableBooks;

        public POSForm()
        {
            InitializeComponent();
            _bookService = new BookService();
            _saleService = new SaleService();
            _customerService = new CustomerService();
        }

        private void POSForm_Load(object sender, EventArgs e)
        {
            try
            {
                _availableBooks = _bookService.GetAllBooks();
                dgvAvailableBooks.DataSource = _availableBooks;
                dgvCart.DataSource = _cart;
                ConfigureGrids();
                LoadComboBoxes();
            }
            catch (Exception ex) { MessageBox.Show("Failed to load POS form: " + ex.Message, "Error"); }
        }

        private void ConfigureGrids()
        {
            dgvAvailableBooks.AutoGenerateColumns = false; dgvAvailableBooks.Columns.Clear();
            dgvAvailableBooks.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Title", DataPropertyName = "Title", FillWeight = 40 });
            dgvAvailableBooks.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Author", DataPropertyName = "Author", FillWeight = 30 });
            dgvAvailableBooks.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Price", DataPropertyName = "Price", FillWeight = 15, DefaultCellStyle = { Format = "C" } });
            dgvAvailableBooks.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Stock", DataPropertyName = "StockQuantity", FillWeight = 15 });

            dgvCart.AutoGenerateColumns = false; dgvCart.Columns.Clear();
            dgvCart.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Title", DataPropertyName = "Book.Title", FillWeight = 50, ReadOnly = true });
            dgvCart.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Qty", DataPropertyName = "Quantity", FillWeight = 15 });
            dgvCart.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Price", DataPropertyName = "PriceAtTimeOfSale", FillWeight = 20, ReadOnly = true, DefaultCellStyle = { Format = "C" } });
            dgvCart.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Total", DataPropertyName = "Total", FillWeight = 20, ReadOnly = true, DefaultCellStyle = { Format = "C" } });
        }

        private void LoadComboBoxes()
        {
            cmbCustomers.DataSource = _customerService.GetAllCustomers();
            cmbCustomers.DisplayMember = "Name"; cmbCustomers.ValueMember = "CustomerID"; cmbCustomers.SelectedItem = null;
            cmbDiscounts.DataSource = _saleService.GetActiveDiscounts();
            cmbDiscounts.DisplayMember = "DiscountName"; cmbDiscounts.ValueMember = "DiscountID"; cmbDiscounts.SelectedItem = null;
        }

        private void btnAddToCart_Click(object sender, EventArgs e)
        {
            if (dgvAvailableBooks.SelectedRows.Count == 0) return;
            var selectedBook = (Book)dgvAvailableBooks.SelectedRows[0].DataBoundItem;
            if (selectedBook.StockQuantity <= 0) { MessageBox.Show("This book is out of stock.", "Out of Stock"); return; }

            var cartItem = _cart.FirstOrDefault(item => item.BookID == selectedBook.BookID);
            if (cartItem != null) { cartItem.Quantity++; }
            else { _cart.Add(new SaleItem { BookID = selectedBook.BookID, Book = selectedBook, Quantity = 1, PriceAtTimeOfSale = selectedBook.Price }); }
            selectedBook.StockQuantity--;
            RefreshGrids();
        }

        private void btnRemoveFromCart_Click(object sender, EventArgs e)
        {
            if (dgvCart.SelectedRows.Count == 0) return;
            var selectedCartItem = (SaleItem)dgvCart.SelectedRows[0].DataBoundItem;
            var bookInStock = _availableBooks.First(b => b.BookID == selectedCartItem.BookID);
            bookInStock.StockQuantity += selectedCartItem.Quantity;
            _cart.Remove(selectedCartItem);
            RefreshGrids();
        }

        private void RefreshGrids()
        {
            dgvAvailableBooks.Refresh();
            dgvCart.DataSource = null; dgvCart.DataSource = _cart;
            UpdateTotals();
        }

        private void UpdateTotals()
        {
            decimal subTotal = _cart.Sum(item => item.Total);
            decimal discountAmount = 0;
            if (cmbDiscounts.SelectedItem is Discount selectedDiscount) { discountAmount = subTotal * (selectedDiscount.Percentage / 100); }
            decimal finalTotal = subTotal - discountAmount;
            lblSubTotal.Text = $"SubTotal: {subTotal:C}";
            lblDiscount.Text = $"Discount: -{discountAmount:C}";
            lblFinalTotal.Text = $"Final Total: {finalTotal:C}";
        }

        private void btnCompleteSale_Click(object sender, EventArgs e)
        {
            if (_cart.Count == 0) { MessageBox.Show("The cart is empty.", "Warning"); return; }
            var sale = new Sale { CustomerID = (int?)cmbCustomers.SelectedValue, DiscountID = (int?)cmbDiscounts.SelectedValue, SaleItems = _cart.ToList() };
            try
            {
                _saleService.ProcessSale(sale);
                MessageBox.Show("Sale completed successfully!", "Success");
                ResetForm();
            }
            catch (Exception ex) { MessageBox.Show("Error completing sale: " + ex.Message, "Error"); }
        }

        private void ResetForm()
        {
            _cart.Clear();
            _availableBooks = _bookService.GetAllBooks();
            dgvAvailableBooks.DataSource = _availableBooks;
            cmbCustomers.SelectedItem = null; cmbDiscounts.SelectedItem = null;
            RefreshGrids();
        }

        private void cmbDiscounts_SelectedIndexChanged(object sender, EventArgs e) { UpdateTotals(); }
    }
}