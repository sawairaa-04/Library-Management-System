namespace App.WinForms.Views
{
    partial class MembersView
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.lblHeading  = new System.Windows.Forms.Label();
            this.pnlToolbar  = new System.Windows.Forms.FlowLayoutPanel();
            this.txtSearch   = new System.Windows.Forms.TextBox();
            this.cmbType     = new System.Windows.Forms.ComboBox();
            this.btnSearch   = new System.Windows.Forms.Button();
            this.btnAdd      = new System.Windows.Forms.Button();
            this.btnEdit     = new System.Windows.Forms.Button();
            this.btnDelete   = new System.Windows.Forms.Button();
            this.btnRefresh  = new System.Windows.Forms.Button();
            this.dgv         = new System.Windows.Forms.DataGridView();
            this.lblStatus   = new System.Windows.Forms.Label();
            this.pnlToolbar.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgv)).BeginInit();
            this.SuspendLayout();

            // lblHeading
            this.lblHeading.Text      = "👥  Members";
            this.lblHeading.Font      = new System.Drawing.Font("Segoe UI", 15f, System.Drawing.FontStyle.Bold);
            this.lblHeading.ForeColor = System.Drawing.Color.FromArgb(44, 62, 80);
            this.lblHeading.Dock      = System.Windows.Forms.DockStyle.Top;
            this.lblHeading.Height    = 44;
            this.lblHeading.Name      = "lblHeading";
            this.lblHeading.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;

            // txtSearch
            this.txtSearch.Width           = 180;
            this.txtSearch.PlaceholderText = "Search name / email…";
            this.txtSearch.Name            = "txtSearch";
            this.txtSearch.KeyDown        += new System.Windows.Forms.KeyEventHandler(this.txtSearch_KeyDown);

            // cmbType
            this.cmbType.Width         = 110;
            this.cmbType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbType.Name          = "cmbType";

            // btnSearch
            this.btnSearch.Text      = "🔍 Search";
            this.btnSearch.Height    = 30;
            this.btnSearch.AutoSize  = true;
            this.btnSearch.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSearch.BackColor = System.Drawing.Color.FromArgb(52, 152, 219);
            this.btnSearch.ForeColor = System.Drawing.Color.White;
            this.btnSearch.Font      = new System.Drawing.Font("Segoe UI", 8.5f);
            this.btnSearch.Cursor    = System.Windows.Forms.Cursors.Hand;
            this.btnSearch.FlatAppearance.BorderSize = 0;
            this.btnSearch.Name      = "btnSearch";
            this.btnSearch.Click    += new System.EventHandler(this.btnSearch_Click);

            // btnAdd
            this.btnAdd.Text      = "＋ Add";
            this.btnAdd.Height    = 30;
            this.btnAdd.AutoSize  = true;
            this.btnAdd.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAdd.BackColor = System.Drawing.Color.FromArgb(39, 174, 96);
            this.btnAdd.ForeColor = System.Drawing.Color.White;
            this.btnAdd.Font      = new System.Drawing.Font("Segoe UI", 8.5f);
            this.btnAdd.Cursor    = System.Windows.Forms.Cursors.Hand;
            this.btnAdd.FlatAppearance.BorderSize = 0;
            this.btnAdd.Name      = "btnAdd";
            this.btnAdd.Click    += new System.EventHandler(this.btnAdd_Click);

            // btnEdit
            this.btnEdit.Text      = "✎  Edit";
            this.btnEdit.Height    = 30;
            this.btnEdit.AutoSize  = true;
            this.btnEdit.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnEdit.BackColor = System.Drawing.Color.FromArgb(243, 156, 18);
            this.btnEdit.ForeColor = System.Drawing.Color.White;
            this.btnEdit.Font      = new System.Drawing.Font("Segoe UI", 8.5f);
            this.btnEdit.Cursor    = System.Windows.Forms.Cursors.Hand;
            this.btnEdit.FlatAppearance.BorderSize = 0;
            this.btnEdit.Name      = "btnEdit";
            this.btnEdit.Click    += new System.EventHandler(this.btnEdit_Click);

            // btnDelete
            this.btnDelete.Text      = "✕  Delete";
            this.btnDelete.Height    = 30;
            this.btnDelete.AutoSize  = true;
            this.btnDelete.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDelete.BackColor = System.Drawing.Color.FromArgb(192, 57, 43);
            this.btnDelete.ForeColor = System.Drawing.Color.White;
            this.btnDelete.Font      = new System.Drawing.Font("Segoe UI", 8.5f);
            this.btnDelete.Cursor    = System.Windows.Forms.Cursors.Hand;
            this.btnDelete.FlatAppearance.BorderSize = 0;
            this.btnDelete.Name      = "btnDelete";
            this.btnDelete.Click    += new System.EventHandler(this.btnDelete_Click);

            // btnRefresh
            this.btnRefresh.Text      = "⟳ Refresh";
            this.btnRefresh.Height    = 30;
            this.btnRefresh.AutoSize  = true;
            this.btnRefresh.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRefresh.BackColor = System.Drawing.Color.FromArgb(127, 140, 141);
            this.btnRefresh.ForeColor = System.Drawing.Color.White;
            this.btnRefresh.Font      = new System.Drawing.Font("Segoe UI", 8.5f);
            this.btnRefresh.Cursor    = System.Windows.Forms.Cursors.Hand;
            this.btnRefresh.FlatAppearance.BorderSize = 0;
            this.btnRefresh.Name      = "btnRefresh";
            this.btnRefresh.Click    += new System.EventHandler(this.btnRefresh_Click);

            // pnlToolbar
            this.pnlToolbar.Dock          = System.Windows.Forms.DockStyle.Top;
            this.pnlToolbar.Height        = 42;
            this.pnlToolbar.FlowDirection = System.Windows.Forms.FlowDirection.LeftToRight;
            this.pnlToolbar.Padding       = new System.Windows.Forms.Padding(0, 4, 0, 0);
            this.pnlToolbar.Name          = "pnlToolbar";
            this.pnlToolbar.Controls.AddRange(new System.Windows.Forms.Control[] {
                this.txtSearch, this.cmbType, this.btnSearch,
                this.btnAdd, this.btnEdit, this.btnDelete, this.btnRefresh
            });

            // dgv
            this.dgv.Dock                  = System.Windows.Forms.DockStyle.Fill;
            this.dgv.AutoGenerateColumns   = true;
            this.dgv.AutoSizeColumnsMode   = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgv.SelectionMode         = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgv.MultiSelect           = false;
            this.dgv.ReadOnly              = true;
            this.dgv.AllowUserToAddRows    = false;
            this.dgv.AllowUserToDeleteRows = false;
            this.dgv.BackgroundColor       = System.Drawing.Color.White;
            this.dgv.BorderStyle           = System.Windows.Forms.BorderStyle.None;
            this.dgv.Font                  = new System.Drawing.Font("Segoe UI", 9f);
            this.dgv.RowHeadersVisible     = false;
            this.dgv.Name                  = "dgv";
            this.dgv.ColumnHeadersDefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(52, 73, 94);
            this.dgv.ColumnHeadersDefaultCellStyle.ForeColor = System.Drawing.Color.White;
            this.dgv.ColumnHeadersDefaultCellStyle.Font = new System.Drawing.Font("Segoe UI", 9f, System.Drawing.FontStyle.Bold);

            // lblStatus
            this.lblStatus.Dock      = System.Windows.Forms.DockStyle.Bottom;
            this.lblStatus.Height    = 22;
            this.lblStatus.Text      = "Ready";
            this.lblStatus.ForeColor = System.Drawing.Color.Gray;
            this.lblStatus.Font      = new System.Drawing.Font("Segoe UI", 8.5f);
            this.lblStatus.Name      = "lblStatus";

            // MembersView
            this.Dock    = System.Windows.Forms.DockStyle.Fill;
            this.Padding = new System.Windows.Forms.Padding(10);
            this.Name    = "MembersView";
            this.Controls.Add(this.dgv);
            this.Controls.Add(this.lblStatus);
            this.Controls.Add(this.pnlToolbar);
            this.Controls.Add(this.lblHeading);
            this.pnlToolbar.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgv)).EndInit();
            this.ResumeLayout(false);
        }

        private System.Windows.Forms.Label           lblHeading = null!, lblStatus = null!;
        private System.Windows.Forms.FlowLayoutPanel pnlToolbar = null!;
        private System.Windows.Forms.TextBox         txtSearch  = null!;
        private System.Windows.Forms.ComboBox        cmbType    = null!;
        private System.Windows.Forms.Button          btnSearch  = null!, btnAdd    = null!,
                                                     btnEdit    = null!, btnDelete = null!, btnRefresh = null!;
        private System.Windows.Forms.DataGridView    dgv        = null!;
    }
}
