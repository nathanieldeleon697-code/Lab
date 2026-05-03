using LibraryCatalog.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Lab
{
    public partial class Form1 : Form
    {
        private List<Book> _bookList = new List<Book>();

        public Form1()
        {
            InitializeComponent();
            UpdateListBox();
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtISBN.Text) || string.IsNullOrWhiteSpace(txtTitle.Text))
            {
                MessageBox.Show("Please enter the ISBN and Title!");
                return;
            }

            int.TryParse(txtYear.Text, out int year);
            int.TryParse(txtCopies.Text, out int copies);

            Book newBook = new Book(txtISBN.Text, txtTitle.Text, txtAuthor.Text, year, copies);
            _bookList.Add(newBook);

            UpdateListBox();
            btnClear_Click(sender, e);
        }

        private void btnRemove_Click(object sender, EventArgs e)
        {
            if (lstBooks.SelectedIndex != -1)
            {
                _bookList.RemoveAt(lstBooks.SelectedIndex);
                UpdateListBox();
                txtDetails.Clear();
            }
            else
            {
                MessageBox.Show("Please select a book from the list first.");
            }
        }

        private void btnBorrow_Click(object sender, EventArgs e)
        {
            if (lstBooks.SelectedIndex != -1)
            {
                Book selected = _bookList[lstBooks.SelectedIndex];
                if (!selected.BorrowCopy())
                {
                    MessageBox.Show("there's no available copies!");
                }
                txtDetails.Text = selected.GetDetails();
            }
        }

        private void btnReturn_Click(object sender, EventArgs e)
        {
            if (lstBooks.SelectedIndex != -1)
            {
                _bookList[lstBooks.SelectedIndex].ReturnCopy();
                txtDetails.Text = _bookList[lstBooks.SelectedIndex].GetDetails();
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            {
                txtISBN.Clear();
                txtTitle.Clear();
                txtAuthor.Clear();
                txtYear.Clear();
                txtCopies.Clear();

              
                txtISBN.Focus();
            }
        }
        


private void lstBooks_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (lstBooks.SelectedIndex != -1)
            {
                txtDetails.Text = _bookList[lstBooks.SelectedIndex].GetDetails();
            }
        }

       
        private void UpdateListBox()
        {
            lstBooks.Items.Clear();
            foreach (Book b in _bookList)
            {
                lstBooks.Items.Add($"{b.Title} - {b.ISBN}");
            }
        }
    }
}
    
    

    