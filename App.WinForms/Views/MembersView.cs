using App.Core.Interfaces;
using App.Core.Models;
using App.WinForms.Forms;

namespace App.WinForms.Views
{
    public partial class MembersView : UserControl
    {
        private readonly IMemberService _service;
        private BindingSource _bs = new();

        public MembersView(IMemberService service)
        {
            _service = service;
            InitializeComponent();

            cmbType.Items.Add("All Types");
            foreach (var t in Enum.GetValues<MemberType>())
                cmbType.Items.Add(t.ToString());
            cmbType.SelectedIndex = 0;

            this.Load += async (s, e) => await LoadAsync();
        }

        private async Task LoadAsync()
        {
            SetBusy(true, "Loading members...");
            try
            {
                var list = await _service.GetAllAsync();
                _bs.DataSource = list;
                dgv.DataSource = _bs;
                HideColumns();
                lblStatus.Text = $"{list.Count} member(s).";
            }
            catch (Exception ex) { ShowError(ex); }
            finally { SetBusy(false); }
        }

        private async Task SearchAsync()
        {
            SetBusy(true, "Searching...");
            try
            {
                string text = txtSearch.Text.Trim();
                MemberType? type = cmbType.SelectedIndex > 0
                    ? (MemberType?)Enum.Parse<MemberType>(cmbType.SelectedItem!.ToString()!)
                    : null;
                var list = await _service.SearchAsync(text, type);
                _bs.DataSource = list;
                dgv.DataSource = _bs;
                HideColumns();
                lblStatus.Text = $"{list.Count} result(s).";
            }
            catch (Exception ex) { ShowError(ex); }
            finally { SetBusy(false); }
        }

        private async void btnAdd_Click(object sender, EventArgs e)
        {
            using var form = new MemberForm(null);
            if (form.ShowDialog() == DialogResult.OK)
            {
                try { await _service.AddAsync(form.Result!); await LoadAsync(); }
                catch (Exception ex) { ShowError(ex); }
            }
        }

        private async void btnEdit_Click(object sender, EventArgs e)
        {
            var sel = _bs.Current as Member;
            if (sel == null) { MessageBox.Show("Select a member."); return; }
            using var form = new MemberForm(sel);
            if (form.ShowDialog() == DialogResult.OK)
            {
                try { await _service.UpdateAsync(form.Result!); await LoadAsync(); }
                catch (Exception ex) { ShowError(ex); }
            }
        }

        private async void btnDelete_Click(object sender, EventArgs e)
        {
            var sel = _bs.Current as Member;
            if (sel == null) { MessageBox.Show("Select a member."); return; }
            if (MessageBox.Show($"Remove member \"{sel.FullName}\"?", "Confirm",
                MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes) return;
            try { await _service.DeleteAsync(sel.Id); await LoadAsync(); }
            catch (Exception ex) { ShowError(ex); }
        }

        private async void btnRefresh_Click(object sender, EventArgs e) => await LoadAsync();
        private async void btnSearch_Click(object sender, EventArgs e)  => await SearchAsync();
        private async void txtSearch_KeyDown(object sender, KeyEventArgs e)
        { if (e.KeyCode == Keys.Enter) await SearchAsync(); }

        private void HideColumns()
        {
            if (dgv.Columns.Contains("Id"))            dgv.Columns["Id"]!.Visible = false;
            if (dgv.Columns.Contains("StatusDisplay")) dgv.Columns["StatusDisplay"]!.HeaderText = "Status";
            if (dgv.Columns.Contains("IsActive"))      dgv.Columns["IsActive"]!.Visible = false;
            if (dgv.Columns.Contains("JoinedOn"))      dgv.Columns["JoinedOn"]!.HeaderText = "Joined On";
        }

        private void SetBusy(bool busy, string msg = "")
        {
            btnAdd.Enabled = btnEdit.Enabled = btnDelete.Enabled = btnRefresh.Enabled = !busy;
            if (busy) lblStatus.Text = msg;
        }

        private static void ShowError(Exception ex) =>
            MessageBox.Show("Error:\n" + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
    }
}
