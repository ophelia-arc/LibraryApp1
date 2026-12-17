namespace LibraryApp.UI
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.TabControl tabMain;

        private System.Windows.Forms.TabPage tabAuthors;
        private System.Windows.Forms.Label lblAuthName;
        private System.Windows.Forms.TextBox txtAuthName;
        private System.Windows.Forms.Label lblAuthCountry;
        private System.Windows.Forms.TextBox txtAuthCountry;
        private System.Windows.Forms.Button btnAddAuthor;
        private System.Windows.Forms.Button btnDeleteAuthor;
        private System.Windows.Forms.DataGridView dgvAuthors;

        private System.Windows.Forms.TabPage tabBooks;
        private System.Windows.Forms.Label lblBookTitle;
        private System.Windows.Forms.TextBox txtBookTitle;
        private System.Windows.Forms.Label lblBookIsbn;
        private System.Windows.Forms.TextBox txtBookIsbn;
        private System.Windows.Forms.Label lblBookYear;
        private System.Windows.Forms.TextBox txtBookYear;
        private System.Windows.Forms.Label lblBookAuthor;
        private System.Windows.Forms.ComboBox cmbBookAuthor;
        private System.Windows.Forms.Button btnAddBook;
        private System.Windows.Forms.Button btnDeleteBook;
        private System.Windows.Forms.DataGridView dgvBooks;

        private System.Windows.Forms.TabPage tabMembers;
        private System.Windows.Forms.Label lblMemName;
        private System.Windows.Forms.TextBox txtMemName;
        private System.Windows.Forms.Label lblMemEmail;
        private System.Windows.Forms.TextBox txtMemEmail;
        private System.Windows.Forms.Label lblMemPhone;
        private System.Windows.Forms.TextBox txtMemPhone;
        private System.Windows.Forms.Button btnAddMember;
        private System.Windows.Forms.Button btnDeleteMember;
        private System.Windows.Forms.DataGridView dgvMembers;

        private System.Windows.Forms.TabPage tabLoans;
        private System.Windows.Forms.Label lblLoanBook;
        private System.Windows.Forms.ComboBox cmbLoanBook;
        private System.Windows.Forms.Label lblLoanMember;
        private System.Windows.Forms.ComboBox cmbLoanMember;
        private System.Windows.Forms.Label lblLoanDate;
        private System.Windows.Forms.DateTimePicker dtpLoanDate;
        private System.Windows.Forms.Button btnAddLoan;
        private System.Windows.Forms.Button btnDeleteLoan;
        private System.Windows.Forms.DataGridView dgvLoans;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.tabMain = new System.Windows.Forms.TabControl();

            this.tabAuthors = new System.Windows.Forms.TabPage();
            this.lblAuthName = new System.Windows.Forms.Label();
            this.txtAuthName = new System.Windows.Forms.TextBox();
            this.lblAuthCountry = new System.Windows.Forms.Label();
            this.txtAuthCountry = new System.Windows.Forms.TextBox();
            this.btnAddAuthor = new System.Windows.Forms.Button();
            this.btnDeleteAuthor = new System.Windows.Forms.Button();
            this.dgvAuthors = new System.Windows.Forms.DataGridView();

            this.tabBooks = new System.Windows.Forms.TabPage();
            this.lblBookTitle = new System.Windows.Forms.Label();
            this.txtBookTitle = new System.Windows.Forms.TextBox();
            this.lblBookIsbn = new System.Windows.Forms.Label();
            this.txtBookIsbn = new System.Windows.Forms.TextBox();
            this.lblBookYear = new System.Windows.Forms.Label();
            this.txtBookYear = new System.Windows.Forms.TextBox();
            this.lblBookAuthor = new System.Windows.Forms.Label();
            this.cmbBookAuthor = new System.Windows.Forms.ComboBox();
            this.btnAddBook = new System.Windows.Forms.Button();
            this.btnDeleteBook = new System.Windows.Forms.Button();
            this.dgvBooks = new System.Windows.Forms.DataGridView();

            this.tabMembers = new System.Windows.Forms.TabPage();
            this.lblMemName = new System.Windows.Forms.Label();
            this.txtMemName = new System.Windows.Forms.TextBox();
            this.lblMemEmail = new System.Windows.Forms.Label();
            this.txtMemEmail = new System.Windows.Forms.TextBox();
            this.lblMemPhone = new System.Windows.Forms.Label();
            this.txtMemPhone = new System.Windows.Forms.TextBox();
            this.btnAddMember = new System.Windows.Forms.Button();
            this.btnDeleteMember = new System.Windows.Forms.Button();
            this.dgvMembers = new System.Windows.Forms.DataGridView();

            this.tabLoans = new System.Windows.Forms.TabPage();
            this.lblLoanBook = new System.Windows.Forms.Label();
            this.cmbLoanBook = new System.Windows.Forms.ComboBox();
            this.lblLoanMember = new System.Windows.Forms.Label();
            this.cmbLoanMember = new System.Windows.Forms.ComboBox();
            this.lblLoanDate = new System.Windows.Forms.Label();
            this.dtpLoanDate = new System.Windows.Forms.DateTimePicker();
            this.btnAddLoan = new System.Windows.Forms.Button();
            this.btnDeleteLoan = new System.Windows.Forms.Button();
            this.dgvLoans = new System.Windows.Forms.DataGridView();

            this.SuspendLayout();
            this.ClientSize = new System.Drawing.Size(900, 560);
            this.Text = "LibraryApp — Kitabxana İdarəetmə Sistemi (Generic Repository)";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;

            this.tabMain.Dock = System.Windows.Forms.DockStyle.Fill;

            // 1. Authors
            this.tabAuthors.Text = "Müəlliflər (Authors)";
            this.lblAuthName.Text = "Ad Soyad:";
            this.lblAuthName.Location = new System.Drawing.Point(20, 20);
            this.lblAuthName.AutoSize = true;
            this.txtAuthName.Location = new System.Drawing.Point(95, 17);
            this.txtAuthName.Size = new System.Drawing.Size(200, 22);
            this.lblAuthCountry.Text = "Ölkə:";
            this.lblAuthCountry.Location = new System.Drawing.Point(320, 20);
            this.lblAuthCountry.AutoSize = true;
            this.txtAuthCountry.Location = new System.Drawing.Point(365, 17);
            this.txtAuthCountry.Size = new System.Drawing.Size(160, 22);
            this.btnAddAuthor.Text = "Əlavə Et";
            this.btnAddAuthor.Location = new System.Drawing.Point(550, 15);
            this.btnAddAuthor.Size = new System.Drawing.Size(100, 28);
            this.btnAddAuthor.Click += new System.EventHandler(this.btnAddAuthor_Click);
            this.btnDeleteAuthor.Text = "Sil";
            this.btnDeleteAuthor.Location = new System.Drawing.Point(660, 15);
            this.btnDeleteAuthor.Size = new System.Drawing.Size(80, 28);
            this.btnDeleteAuthor.Click += new System.EventHandler(this.btnDeleteAuthor_Click);
            this.dgvAuthors.Location = new System.Drawing.Point(20, 60);
            this.dgvAuthors.Size = new System.Drawing.Size(840, 440);
            this.dgvAuthors.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvAuthors.ReadOnly = true;
            this.dgvAuthors.AllowUserToAddRows = false;
            this.dgvAuthors.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.tabAuthors.Controls.AddRange(new System.Windows.Forms.Control[] {
                this.lblAuthName, this.txtAuthName, this.lblAuthCountry, this.txtAuthCountry,
                this.btnAddAuthor, this.btnDeleteAuthor, this.dgvAuthors
            });

            // 2. Books
            this.tabBooks.Text = "Kitablar (Books)";
            this.lblBookTitle.Text = "Kitab adı:";
            this.lblBookTitle.Location = new System.Drawing.Point(20, 20);
            this.lblBookTitle.AutoSize = true;
            this.txtBookTitle.Location = new System.Drawing.Point(90, 17);
            this.txtBookTitle.Size = new System.Drawing.Size(180, 22);
            this.lblBookIsbn.Text = "ISBN:";
            this.lblBookIsbn.Location = new System.Drawing.Point(285, 20);
            this.lblBookIsbn.AutoSize = true;
            this.txtBookIsbn.Location = new System.Drawing.Point(325, 17);
            this.txtBookIsbn.Size = new System.Drawing.Size(120, 22);
            this.lblBookYear.Text = "İl:";
            this.lblBookYear.Location = new System.Drawing.Point(460, 20);
            this.lblBookYear.AutoSize = true;
            this.txtBookYear.Location = new System.Drawing.Point(485, 17);
            this.txtBookYear.Size = new System.Drawing.Size(65, 22);
            this.lblBookAuthor.Text = "Müəllif:";
            this.lblBookAuthor.Location = new System.Drawing.Point(565, 20);
            this.lblBookAuthor.AutoSize = true;
            this.cmbBookAuthor.Location = new System.Drawing.Point(620, 17);
            this.cmbBookAuthor.Size = new System.Drawing.Size(160, 22);
            this.cmbBookAuthor.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.btnAddBook.Text = "Əlavə Et";
            this.btnAddBook.Location = new System.Drawing.Point(20, 50);
            this.btnAddBook.Size = new System.Drawing.Size(100, 28);
            this.btnAddBook.Click += new System.EventHandler(this.btnAddBook_Click);
            this.btnDeleteBook.Text = "Sil";
            this.btnDeleteBook.Location = new System.Drawing.Point(130, 50);
            this.btnDeleteBook.Size = new System.Drawing.Size(80, 28);
            this.btnDeleteBook.Click += new System.EventHandler(this.btnDeleteBook_Click);
            this.dgvBooks.Location = new System.Drawing.Point(20, 90);
            this.dgvBooks.Size = new System.Drawing.Size(840, 410);
            this.dgvBooks.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvBooks.ReadOnly = true;
            this.dgvBooks.AllowUserToAddRows = false;
            this.dgvBooks.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.tabBooks.Controls.AddRange(new System.Windows.Forms.Control[] {
                this.lblBookTitle, this.txtBookTitle, this.lblBookIsbn, this.txtBookIsbn,
                this.lblBookYear, this.txtBookYear, this.lblBookAuthor, this.cmbBookAuthor,
                this.btnAddBook, this.btnDeleteBook, this.dgvBooks
            });

            // 3. Members
            this.tabMembers.Text = "Üzvlər (Members)";
            this.lblMemName.Text = "Ad Soyad:";
            this.lblMemName.Location = new System.Drawing.Point(20, 20);
            this.lblMemName.AutoSize = true;
            this.txtMemName.Location = new System.Drawing.Point(90, 17);
            this.txtMemName.Size = new System.Drawing.Size(180, 22);
            this.lblMemEmail.Text = "Email:";
            this.lblMemEmail.Location = new System.Drawing.Point(285, 20);
            this.lblMemEmail.AutoSize = true;
            this.txtMemEmail.Location = new System.Drawing.Point(330, 17);
            this.txtMemEmail.Size = new System.Drawing.Size(180, 22);
            this.lblMemPhone.Text = "Telefon:";
            this.lblMemPhone.Location = new System.Drawing.Point(525, 20);
            this.lblMemPhone.AutoSize = true;
            this.txtMemPhone.Location = new System.Drawing.Point(580, 17);
            this.txtMemPhone.Size = new System.Drawing.Size(130, 22);
            this.btnAddMember.Text = "Əlavə Et";
            this.btnAddMember.Location = new System.Drawing.Point(20, 50);
            this.btnAddMember.Size = new System.Drawing.Size(100, 28);
            this.btnAddMember.Click += new System.EventHandler(this.btnAddMember_Click);
            this.btnDeleteMember.Text = "Sil";
            this.btnDeleteMember.Location = new System.Drawing.Point(130, 50);
            this.btnDeleteMember.Size = new System.Drawing.Size(80, 28);
            this.btnDeleteMember.Click += new System.EventHandler(this.btnDeleteMember_Click);
            this.dgvMembers.Location = new System.Drawing.Point(20, 90);
            this.dgvMembers.Size = new System.Drawing.Size(840, 410);
            this.dgvMembers.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvMembers.ReadOnly = true;
            this.dgvMembers.AllowUserToAddRows = false;
            this.dgvMembers.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.tabMembers.Controls.AddRange(new System.Windows.Forms.Control[] {
                this.lblMemName, this.txtMemName, this.lblMemEmail, this.txtMemEmail,
                this.lblMemPhone, this.txtMemPhone, this.btnAddMember, this.btnDeleteMember, this.dgvMembers
            });

            // 4. Loans
            this.tabLoans.Text = "İcarələr (Loans)";
            this.lblLoanBook.Text = "Kitab:";
            this.lblLoanBook.Location = new System.Drawing.Point(20, 20);
            this.lblLoanBook.AutoSize = true;
            this.cmbLoanBook.Location = new System.Drawing.Point(65, 17);
            this.cmbLoanBook.Size = new System.Drawing.Size(200, 22);
            this.cmbLoanBook.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.lblLoanMember.Text = "Üzv:";
            this.lblLoanMember.Location = new System.Drawing.Point(280, 20);
            this.lblLoanMember.AutoSize = true;
            this.cmbLoanMember.Location = new System.Drawing.Point(320, 17);
            this.cmbLoanMember.Size = new System.Drawing.Size(200, 22);
            this.cmbLoanMember.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.lblLoanDate.Text = "Tarix:";
            this.lblLoanDate.Location = new System.Drawing.Point(535, 20);
            this.lblLoanDate.AutoSize = true;
            this.dtpLoanDate.Location = new System.Drawing.Point(580, 17);
            this.dtpLoanDate.Size = new System.Drawing.Size(130, 22);
            this.dtpLoanDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.btnAddLoan.Text = "İcarə Ver";
            this.btnAddLoan.Location = new System.Drawing.Point(20, 50);
            this.btnAddLoan.Size = new System.Drawing.Size(100, 28);
            this.btnAddLoan.Click += new System.EventHandler(this.btnAddLoan_Click);
            this.btnDeleteLoan.Text = "Sil";
            this.btnDeleteLoan.Location = new System.Drawing.Point(130, 50);
            this.btnDeleteLoan.Size = new System.Drawing.Size(80, 28);
            this.btnDeleteLoan.Click += new System.EventHandler(this.btnDeleteLoan_Click);
            this.dgvLoans.Location = new System.Drawing.Point(20, 90);
            this.dgvLoans.Size = new System.Drawing.Size(840, 410);
            this.dgvLoans.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvLoans.ReadOnly = true;
            this.dgvLoans.AllowUserToAddRows = false;
            this.dgvLoans.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.tabLoans.Controls.AddRange(new System.Windows.Forms.Control[] {
                this.lblLoanBook, this.cmbLoanBook, this.lblLoanMember, this.cmbLoanMember,
                this.lblLoanDate, this.dtpLoanDate, this.btnAddLoan, this.btnDeleteLoan, this.dgvLoans
            });

            this.tabMain.TabPages.AddRange(new System.Windows.Forms.TabPage[] {
                this.tabAuthors, this.tabBooks, this.tabMembers, this.tabLoans
            });
            this.Controls.Add(this.tabMain);
            this.ResumeLayout(false);
        }
    }
}
