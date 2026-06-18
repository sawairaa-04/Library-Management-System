using App.Core.Interfaces;

namespace App.WinForms.Views
{
    public partial class DashboardView : UserControl
    {
        private readonly IBookService   _books;
        private readonly IMemberService _members;
        private readonly IBorrowService _borrows;

        public DashboardView(IBookService books, IMemberService members, IBorrowService borrows)
        {
            _books   = books;
            _members = members;
            _borrows = borrows;
            InitializeComponent();
            this.Load += async (s, e) => await LoadStatsAsync();
        }

        private async Task LoadStatsAsync()
        {
            btnRefresh.Enabled = false;
            try
            {
                var allBooks   = await _books.GetAllAsync();
                var allMembers = await _members.GetAllAsync();
                var active     = await _borrows.GetActiveAsync();

                lblTotalBooks.Text    = allBooks.Count.ToString();
                lblAvailBooks.Text    = allBooks.Sum(b => b.Available).ToString();
                lblTotalMembers.Text  = allMembers.Count.ToString();
                lblActiveMembers.Text = allMembers.Count(m => m.IsActive).ToString();
                lblActiveBorrow.Text  = active.Count.ToString();
                lblOverdue.Text       = active.Count(r => r.Status == App.Core.Models.BorrowStatus.Overdue).ToString();

                var overdueCount = active.Count(r => r.Status == App.Core.Models.BorrowStatus.Overdue);
                lblOverdue.ForeColor = overdueCount > 0 ? Color.FromArgb(192, 57, 43) : Color.FromArgb(39, 174, 96);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Could not load stats:\n" + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally { btnRefresh.Enabled = true; }
        }

        private async void btnRefresh_Click(object sender, EventArgs e) => await LoadStatsAsync();
    }
}
