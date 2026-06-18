namespace App.WinForms.Views
{
    partial class DashboardView
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            lblHeading = new Label();
            pnlCards = new TableLayoutPanel();
            cardBooks = new Panel();
            lblAvailBooks = new Label();
            lblAvailLabel = new Label();
            lblTotalBooks = new Label();
            lblBooksHeader = new Label();
            cardMembers = new Panel();
            lblActiveMembers = new Label();
            lblActiveLabel = new Label();
            lblTotalMembers = new Label();
            lblMembersHeader = new Label();
            cardBorrows = new Panel();
            lblOverdue = new Label();
            lblOverdueLabel = new Label();
            lblActiveBorrow = new Label();
            lblBorrowsHeader = new Label();
            pnlBtn = new FlowLayoutPanel();
            btnRefresh = new Button();
            pnlCards.SuspendLayout();
            cardBooks.SuspendLayout();
            cardMembers.SuspendLayout();
            cardBorrows.SuspendLayout();
            pnlBtn.SuspendLayout();
            SuspendLayout();
            // 
            // lblHeading
            // 
            lblHeading.Dock = DockStyle.Top;
            lblHeading.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            lblHeading.ForeColor = Color.FromArgb(44, 62, 80);
            lblHeading.Location = new Point(20, 20);
            lblHeading.Name = "lblHeading";
            lblHeading.Size = new Size(1782, 50);
            lblHeading.TabIndex = 2;
            lblHeading.Text = "Dashboard — Library Overview";
            lblHeading.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // pnlCards
            // 
            pnlCards.ColumnCount = 3;
            pnlCards.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.3F));
            pnlCards.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.3F));
            pnlCards.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.3F));
            pnlCards.Controls.Add(cardBooks, 0, 0);
            pnlCards.Controls.Add(cardMembers, 1, 0);
            pnlCards.Controls.Add(cardBorrows, 2, 0);
            pnlCards.Dock = DockStyle.Top;
            pnlCards.Location = new Point(20, 70);
            pnlCards.Name = "pnlCards";
            pnlCards.Padding = new Padding(0, 10, 0, 10);
            pnlCards.RowCount = 1;
            pnlCards.RowStyles.Add(new RowStyle(SizeType.Absolute, 20F));
            pnlCards.Size = new Size(1782, 200);
            pnlCards.TabIndex = 1;
            // 
            // cardBooks
            // 
            cardBooks.BackColor = Color.White;
            cardBooks.Controls.Add(lblAvailBooks);
            cardBooks.Controls.Add(lblAvailLabel);
            cardBooks.Controls.Add(lblTotalBooks);
            cardBooks.Controls.Add(lblBooksHeader);
            cardBooks.Dock = DockStyle.Fill;
            cardBooks.Location = new Point(6, 16);
            cardBooks.Margin = new Padding(6);
            cardBooks.Name = "cardBooks";
            cardBooks.Size = new Size(582, 168);
            cardBooks.TabIndex = 0;
            // 
            // lblAvailBooks
            // 
            lblAvailBooks.Dock = DockStyle.Top;
            lblAvailBooks.Font = new Font("Segoe UI", 11F);
            lblAvailBooks.ForeColor = Color.Gray;
            lblAvailBooks.Location = new Point(0, 113);
            lblAvailBooks.Name = "lblAvailBooks";
            lblAvailBooks.Padding = new Padding(12, 0, 0, 0);
            lblAvailBooks.Size = new Size(582, 24);
            lblAvailBooks.TabIndex = 0;
            lblAvailBooks.Text = "...";
            lblAvailBooks.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblAvailLabel
            // 
            lblAvailLabel.Dock = DockStyle.Top;
            lblAvailLabel.Font = new Font("Segoe UI", 9F);
            lblAvailLabel.ForeColor = Color.FromArgb(149, 165, 166);
            lblAvailLabel.Location = new Point(0, 93);
            lblAvailLabel.Name = "lblAvailLabel";
            lblAvailLabel.Padding = new Padding(12, 0, 0, 0);
            lblAvailLabel.Size = new Size(582, 20);
            lblAvailLabel.TabIndex = 1;
            lblAvailLabel.Text = "Available copies:";
            lblAvailLabel.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblTotalBooks
            // 
            lblTotalBooks.Dock = DockStyle.Top;
            lblTotalBooks.Font = new Font("Segoe UI", 28F, FontStyle.Bold);
            lblTotalBooks.ForeColor = Color.FromArgb(41, 128, 185);
            lblTotalBooks.Location = new Point(0, 28);
            lblTotalBooks.Name = "lblTotalBooks";
            lblTotalBooks.Padding = new Padding(10, 0, 0, 0);
            lblTotalBooks.Size = new Size(582, 65);
            lblTotalBooks.TabIndex = 2;
            lblTotalBooks.Text = "...";
            lblTotalBooks.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblBooksHeader
            // 
            lblBooksHeader.Dock = DockStyle.Top;
            lblBooksHeader.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblBooksHeader.ForeColor = Color.FromArgb(127, 140, 141);
            lblBooksHeader.Location = new Point(0, 0);
            lblBooksHeader.Name = "lblBooksHeader";
            lblBooksHeader.Padding = new Padding(8, 0, 0, 0);
            lblBooksHeader.Size = new Size(582, 28);
            lblBooksHeader.TabIndex = 3;
            lblBooksHeader.Text = "📗 Total Books";
            lblBooksHeader.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // cardMembers
            // 
            cardMembers.BackColor = Color.White;
            cardMembers.Controls.Add(lblActiveMembers);
            cardMembers.Controls.Add(lblActiveLabel);
            cardMembers.Controls.Add(lblTotalMembers);
            cardMembers.Controls.Add(lblMembersHeader);
            cardMembers.Dock = DockStyle.Fill;
            cardMembers.Location = new Point(600, 16);
            cardMembers.Margin = new Padding(6);
            cardMembers.Name = "cardMembers";
            cardMembers.Size = new Size(582, 168);
            cardMembers.TabIndex = 1;
            // 
            // lblActiveMembers
            // 
            lblActiveMembers.Dock = DockStyle.Top;
            lblActiveMembers.Font = new Font("Segoe UI", 11F);
            lblActiveMembers.ForeColor = Color.Gray;
            lblActiveMembers.Location = new Point(0, 113);
            lblActiveMembers.Name = "lblActiveMembers";
            lblActiveMembers.Padding = new Padding(12, 0, 0, 0);
            lblActiveMembers.Size = new Size(582, 24);
            lblActiveMembers.TabIndex = 0;
            lblActiveMembers.Text = "...";
            lblActiveMembers.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblActiveLabel
            // 
            lblActiveLabel.Dock = DockStyle.Top;
            lblActiveLabel.Font = new Font("Segoe UI", 9F);
            lblActiveLabel.ForeColor = Color.FromArgb(149, 165, 166);
            lblActiveLabel.Location = new Point(0, 93);
            lblActiveLabel.Name = "lblActiveLabel";
            lblActiveLabel.Padding = new Padding(12, 0, 0, 0);
            lblActiveLabel.Size = new Size(582, 20);
            lblActiveLabel.TabIndex = 1;
            lblActiveLabel.Text = "Active members:";
            lblActiveLabel.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblTotalMembers
            // 
            lblTotalMembers.Dock = DockStyle.Top;
            lblTotalMembers.Font = new Font("Segoe UI", 28F, FontStyle.Bold);
            lblTotalMembers.ForeColor = Color.FromArgb(39, 174, 96);
            lblTotalMembers.Location = new Point(0, 28);
            lblTotalMembers.Name = "lblTotalMembers";
            lblTotalMembers.Padding = new Padding(10, 0, 0, 0);
            lblTotalMembers.Size = new Size(582, 65);
            lblTotalMembers.TabIndex = 2;
            lblTotalMembers.Text = "...";
            lblTotalMembers.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblMembersHeader
            // 
            lblMembersHeader.Dock = DockStyle.Top;
            lblMembersHeader.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblMembersHeader.ForeColor = Color.FromArgb(127, 140, 141);
            lblMembersHeader.Location = new Point(0, 0);
            lblMembersHeader.Name = "lblMembersHeader";
            lblMembersHeader.Padding = new Padding(8, 0, 0, 0);
            lblMembersHeader.Size = new Size(582, 28);
            lblMembersHeader.TabIndex = 3;
            lblMembersHeader.Text = "👥 Members";
            lblMembersHeader.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // cardBorrows
            // 
            cardBorrows.BackColor = Color.White;
            cardBorrows.Controls.Add(lblOverdue);
            cardBorrows.Controls.Add(lblOverdueLabel);
            cardBorrows.Controls.Add(lblActiveBorrow);
            cardBorrows.Controls.Add(lblBorrowsHeader);
            cardBorrows.Dock = DockStyle.Fill;
            cardBorrows.Location = new Point(1194, 16);
            cardBorrows.Margin = new Padding(6);
            cardBorrows.Name = "cardBorrows";
            cardBorrows.Size = new Size(582, 168);
            cardBorrows.TabIndex = 2;
            // 
            // lblOverdue
            // 
            lblOverdue.Dock = DockStyle.Top;
            lblOverdue.Font = new Font("Segoe UI", 11F);
            lblOverdue.ForeColor = Color.Gray;
            lblOverdue.Location = new Point(0, 113);
            lblOverdue.Name = "lblOverdue";
            lblOverdue.Padding = new Padding(12, 0, 0, 0);
            lblOverdue.Size = new Size(582, 24);
            lblOverdue.TabIndex = 0;
            lblOverdue.Text = "...";
            lblOverdue.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblOverdueLabel
            // 
            lblOverdueLabel.Dock = DockStyle.Top;
            lblOverdueLabel.Font = new Font("Segoe UI", 9F);
            lblOverdueLabel.ForeColor = Color.FromArgb(149, 165, 166);
            lblOverdueLabel.Location = new Point(0, 93);
            lblOverdueLabel.Name = "lblOverdueLabel";
            lblOverdueLabel.Padding = new Padding(12, 0, 0, 0);
            lblOverdueLabel.Size = new Size(582, 20);
            lblOverdueLabel.TabIndex = 1;
            lblOverdueLabel.Text = "Overdue:";
            lblOverdueLabel.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblActiveBorrow
            // 
            lblActiveBorrow.Dock = DockStyle.Top;
            lblActiveBorrow.Font = new Font("Segoe UI", 28F, FontStyle.Bold);
            lblActiveBorrow.ForeColor = Color.FromArgb(243, 156, 18);
            lblActiveBorrow.Location = new Point(0, 28);
            lblActiveBorrow.Name = "lblActiveBorrow";
            lblActiveBorrow.Padding = new Padding(10, 0, 0, 0);
            lblActiveBorrow.Size = new Size(582, 65);
            lblActiveBorrow.TabIndex = 2;
            lblActiveBorrow.Text = "...";
            lblActiveBorrow.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblBorrowsHeader
            // 
            lblBorrowsHeader.Dock = DockStyle.Top;
            lblBorrowsHeader.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblBorrowsHeader.ForeColor = Color.FromArgb(127, 140, 141);
            lblBorrowsHeader.Location = new Point(0, 0);
            lblBorrowsHeader.Name = "lblBorrowsHeader";
            lblBorrowsHeader.Padding = new Padding(8, 0, 0, 0);
            lblBorrowsHeader.Size = new Size(582, 28);
            lblBorrowsHeader.TabIndex = 3;
            lblBorrowsHeader.Text = "🔁 Active Borrows";
            lblBorrowsHeader.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // pnlBtn
            // 
            pnlBtn.Controls.Add(btnRefresh);
            pnlBtn.Dock = DockStyle.Top;
            pnlBtn.Location = new Point(20, 270);
            pnlBtn.Name = "pnlBtn";
            pnlBtn.Padding = new Padding(0, 8, 0, 0);
            pnlBtn.Size = new Size(1782, 50);
            pnlBtn.TabIndex = 0;
            // 
            // btnRefresh
            // 
            btnRefresh.BackColor = Color.FromArgb(52, 152, 219);
            btnRefresh.Cursor = Cursors.Hand;
            btnRefresh.FlatAppearance.BorderSize = 0;
            btnRefresh.FlatStyle = FlatStyle.Flat;
            btnRefresh.Font = new Font("Segoe UI", 9F);
            btnRefresh.ForeColor = Color.White;
            btnRefresh.Location = new Point(3, 11);
            btnRefresh.Name = "btnRefresh";
            btnRefresh.Size = new Size(140, 34);
            btnRefresh.TabIndex = 0;
            btnRefresh.Text = "⟳  Refresh Stats";
            btnRefresh.UseVisualStyleBackColor = false;
            btnRefresh.Click += btnRefresh_Click;
            // 
            // DashboardView
            // 
            Controls.Add(pnlBtn);
            Controls.Add(pnlCards);
            Controls.Add(lblHeading);
            Name = "DashboardView";
            Padding = new Padding(20);
            Size = new Size(1822, 591);
            pnlCards.ResumeLayout(false);
            cardBooks.ResumeLayout(false);
            cardMembers.ResumeLayout(false);
            cardBorrows.ResumeLayout(false);
            pnlBtn.ResumeLayout(false);
            ResumeLayout(false);
        }

        private System.Windows.Forms.Label lblHeading = null!;
        private System.Windows.Forms.TableLayoutPanel pnlCards = null!;
        private System.Windows.Forms.Panel cardBooks = null!, cardMembers = null!, cardBorrows = null!;
        private System.Windows.Forms.Label lblBooksHeader = null!, lblTotalBooks = null!, lblAvailLabel = null!, lblAvailBooks = null!;
        private System.Windows.Forms.Label lblMembersHeader = null!, lblTotalMembers = null!, lblActiveLabel = null!, lblActiveMembers = null!;
        private System.Windows.Forms.Label lblBorrowsHeader = null!, lblActiveBorrow = null!, lblOverdueLabel = null!, lblOverdue = null!;
        private System.Windows.Forms.FlowLayoutPanel pnlBtn = null!;
        private System.Windows.Forms.Button btnRefresh = null!;
    }
}
