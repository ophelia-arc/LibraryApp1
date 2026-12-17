using System;
using System.Windows.Forms;
using LibraryApp.Business;
using LibraryApp.Entities;

namespace LibraryApp.UI
{
    public partial class Form1 : Form
    {
        private readonly AuthorService _authorService = new AuthorService();
        private readonly BookService _bookService = new BookService();
        private readonly MemberService _memberService = new MemberService();
        private readonly LoanService _loanService = new LoanService();

        public Form1()
        {
            InitializeComponent();
            this.Load += Form1_Load;
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            try
            {
                RefreshAll();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Baza bağlantısı xətası: " + ex.Message, "Xəta", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void RefreshAll()
        {
            var authors = _authorService.GetAll();
            dgvAuthors.DataSource = null;
            dgvAuthors.DataSource = authors;
            cmbBookAuthor.DataSource = null;
            cmbBookAuthor.DataSource = authors;
            cmbBookAuthor.DisplayMember = "FullName";
            cmbBookAuthor.ValueMember = "AuthorId";

            var books = _bookService.GetAll();
            dgvBooks.DataSource = null;
            dgvBooks.DataSource = books;
            if (dgvBooks.Columns["AuthorId"] != null) dgvBooks.Columns["AuthorId"].Visible = false;
            cmbLoanBook.DataSource = null;
            cmbLoanBook.DataSource = books;
            cmbLoanBook.DisplayMember = "Title";
            cmbLoanBook.ValueMember = "BookId";

            var members = _memberService.GetAll();
            dgvMembers.DataSource = null;
            dgvMembers.DataSource = members;
            cmbLoanMember.DataSource = null;
            cmbLoanMember.DataSource = members;
            cmbLoanMember.DisplayMember = "FullName";
            cmbLoanMember.ValueMember = "MemberId";

            var loans = _loanService.GetAll();
            dgvLoans.DataSource = null;
            dgvLoans.DataSource = loans;
            if (dgvLoans.Columns["BookId"] != null) dgvLoans.Columns["BookId"].Visible = false;
            if (dgvLoans.Columns["MemberId"] != null) dgvLoans.Columns["MemberId"].Visible = false;
        }

        private void btnAddAuthor_Click(object sender, EventArgs e)
        {
            try
            {
                _authorService.Add(new Author { FullName = txtAuthName.Text.Trim(), Country = txtAuthCountry.Text.Trim() });
                txtAuthName.Clear();
                txtAuthCountry.Clear();
                RefreshAll();
            }
            catch (Exception ex) { MessageBox.Show(ex.Message); }
        }

        private void btnDeleteAuthor_Click(object sender, EventArgs e)
        {
            try
            {
                if (dgvAuthors.CurrentRow?.DataBoundItem is Author a)
                {
                    _authorService.Delete(a.AuthorId);
                    RefreshAll();
                }
            }
            catch (Exception ex) { MessageBox.Show(ex.Message); }
        }

        private void btnAddBook_Click(object sender, EventArgs e)
        {
            try
            {
                int? year = null;
                if (int.TryParse(txtBookYear.Text.Trim(), out int y)) year = y;
                _bookService.Add(new Book
                {
                    Title = txtBookTitle.Text.Trim(),
                    ISBN = txtBookIsbn.Text.Trim(),
                    PublishYear = year,
                    AuthorId = cmbBookAuthor.SelectedValue is int aid ? aid : 0
                });
                txtBookTitle.Clear();
                txtBookIsbn.Clear();
                txtBookYear.Clear();
                RefreshAll();
            }
            catch (Exception ex) { MessageBox.Show(ex.Message); }
        }

        private void btnDeleteBook_Click(object sender, EventArgs e)
        {
            try
            {
                if (dgvBooks.CurrentRow?.DataBoundItem is Book b)
                {
                    _bookService.Delete(b.BookId);
                    RefreshAll();
                }
            }
            catch (Exception ex) { MessageBox.Show(ex.Message); }
        }

        private void btnAddMember_Click(object sender, EventArgs e)
        {
            try
            {
                _memberService.Add(new Member
                {
                    FullName = txtMemName.Text.Trim(),
                    Email = txtMemEmail.Text.Trim(),
                    Phone = txtMemPhone.Text.Trim()
                });
                txtMemName.Clear();
                txtMemEmail.Clear();
                txtMemPhone.Clear();
                RefreshAll();
            }
            catch (Exception ex) { MessageBox.Show(ex.Message); }
        }

        private void btnDeleteMember_Click(object sender, EventArgs e)
        {
            try
            {
                if (dgvMembers.CurrentRow?.DataBoundItem is Member m)
                {
                    _memberService.Delete(m.MemberId);
                    RefreshAll();
                }
            }
            catch (Exception ex) { MessageBox.Show(ex.Message); }
        }

        private void btnAddLoan_Click(object sender, EventArgs e)
        {
            try
            {
                _loanService.Add(new Loan
                {
                    BookId = cmbLoanBook.SelectedValue is int bid ? bid : 0,
                    MemberId = cmbLoanMember.SelectedValue is int mid ? mid : 0,
                    LoanDate = dtpLoanDate.Value.Date
                });
                RefreshAll();
            }
            catch (Exception ex) { MessageBox.Show(ex.Message); }
        }

        private void btnDeleteLoan_Click(object sender, EventArgs e)
        {
            try
            {
                if (dgvLoans.CurrentRow?.DataBoundItem is Loan l)
                {
                    _loanService.Delete(l.LoanId);
                    RefreshAll();
                }
            }
            catch (Exception ex) { MessageBox.Show(ex.Message); }
        }
    }
}
