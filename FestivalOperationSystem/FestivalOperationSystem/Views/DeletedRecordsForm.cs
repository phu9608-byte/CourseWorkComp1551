using FestivalOperationSystem.Controllers;
using FestivalOperationSystem.Models;

namespace FestivalOperationSystem.Views
{
    /// <summary>
    /// Window listing soft-deleted records, with a Restore button (View in MVC).
    /// </summary>
    public partial class DeletedRecordsForm : Form
    {
        // Shared with the main form, so both windows work on the same data.
        private readonly PersonController _controller;

        /// <summary>Creates the window; the controller comes from the main form.</summary>
        public DeletedRecordsForm(PersonController controller)
        {
            InitializeComponent();
            _controller = controller;
        }

        /// <summary>Reloads the list of deleted records.</summary>
        private void LoadDeletedPeople()
        {
            OperationResult<List<Person>> result = _controller.GetDeletedPeople();
            // Clear first so the grid never mixes old and new rows.
            deletedDataGridView.Rows.Clear();
            if (!result.Success)
            {
                summaryLabel.Text = "Could not load deleted records.";
                MessageBox.Show(this, result.Message, Text, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // The Deleted at column shows when each record was removed (day/month/year, 24-hour clock).
            foreach (Person person in result.Value)
            {
                deletedDataGridView.Rows.Add(person.PersonId, person.Name, person.Role, person.Email,
                    person.DeletedAt?.ToString("dd/MM/yyyy HH:mm") ?? string.Empty);
            }
            // The summary line tells the user what to do next.
            summaryLabel.Text = result.Value.Count == 0
                ? "No deleted records."
                : $"{result.Value.Count} deleted record(s). Select one and click Restore.";
        }

        /// <summary>Fills the list when the window opens.</summary>
        private void DeletedRecordsForm_Load(object sender, EventArgs e)
        {
            LoadDeletedPeople();
        }

        /// <summary>Restores the selected record after the user confirms.</summary>
        private void RestoreButton_Click(object sender, EventArgs e)
        {
            // The selected row decides which record to restore; nothing happens without a selection.
            DataGridViewRow? row = deletedDataGridView.CurrentRow;
            if (row?.Cells[idColumn.Index].Value is not int personId)
            {
                MessageBox.Show(this, "Select a record to restore first.", Text, MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            // Showing the name in the question lets the user check they picked the right record.
            string name = row.Cells[nameColumn.Index].Value?.ToString() ?? string.Empty;
            DialogResult answer = MessageBox.Show(this, $"Restore #{personId} {name}?", "Confirm restore",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            // Asking first avoids restoring the wrong record by accident.
            if (answer != DialogResult.Yes)
            {
                return;
            }

            // The controller reports success, or the reason it failed (for example already restored).
            OperationResult result = _controller.RestorePerson(personId);
            MessageBox.Show(this, result.Message, Text, MessageBoxButtons.OK,
                result.Success ? MessageBoxIcon.Information : MessageBoxIcon.Warning);
            // Reload so the restored record disappears from this list.
            LoadDeletedPeople();
        }

        /// <summary>Closes the window; the main form then refreshes its own list.</summary>
        private void CloseButton_Click(object sender, EventArgs e)
        {
            // Closing returns control to MainForm, which reloads its own list.
            Close();
        }
    }
}
