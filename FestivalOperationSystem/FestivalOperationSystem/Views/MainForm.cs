using System.ComponentModel;
using FestivalOperationSystem.Controllers;
using FestivalOperationSystem.Models;

namespace FestivalOperationSystem.Views
{
    /// <summary>
    /// Main window (View in MVC). Shows the list of people with a menu bar, a role filter
    /// and a PersonID box for editing or deleting by ID.
    /// Every event handler only collects input, calls the controller and shows the result.
    /// </summary>
    public partial class MainForm : Form
    {
        // The form's only dependency: it never uses the service or the repository directly.
        private readonly PersonController _controller;

        /// <summary>Creates the main window; the controller is passed in by Program.</summary>
        public MainForm(PersonController controller)
        {
            InitializeComponent();
            _controller = controller;

            // Role filter: "All" first, then one entry per role.
            roleComboBox.Items.Add("All");
            foreach (PersonRole role in Enum.GetValues<PersonRole>())
            {
                roleComboBox.Items.Add(role);
            }

            // Extension feature: sort. Clicking a column header sorts the grid by that column;
            // clicking it again reverses the order. Automatic mode lets the DataGridView do the sorting itself.
            // The ID cells hold int values, so IDs sort as numbers (2 before 10), not as text.
            foreach (DataGridViewColumn column in peopleDataGridView.Columns)
            {
                column.SortMode = DataGridViewColumnSortMode.Automatic;
            }
        }

        /// <summary>Runs once when the window opens and loads the first list.</summary>
        private void MainForm_Load(object sender, EventArgs e)
        {
            // Selecting "All" fires RoleComboBox_SelectedIndexChanged, which loads the list.
            roleComboBox.SelectedIndex = 0;
        }

        /// <summary>Reloads the grid for the selected role and the text in the search box.</summary>
        private void LoadPeople()
        {
            // An empty search box simply means "no search"; the controller then returns the normal list.
            string searchText = searchTextBox.Text.Trim();
            OperationResult<List<Person>> result = _controller.FindPeople(GetSelectedRole(), searchText);
            // Clear the grid even when loading fails, so it never shows out-of-date rows.
            peopleDataGridView.Rows.Clear();
            if (!result.Success)
            {
                statusLabel.Text = "Could not load records.";
                ShowError(result.Message);
                return;
            }

            // Polymorphism: GetRoleDetails() returns the right text for each subclass,
            // so this loop never needs to check which kind of person it has.
            foreach (Person person in result.Value)
            {
                peopleDataGridView.Rows.Add(person.PersonId, person.Name, person.Role,
                    person.Telephone, person.Email, person.GetRoleDetails());
            }
            // Reloading adds rows in ID order, so if the user had sorted by a column, sort again by it.
            ReapplySort();

            // The status bar shows how many records match the current filter (and search, if any).
            string searchInfo = searchText.Length > 0 ? $" matching \"{searchText}\"" : string.Empty;
            statusLabel.Text = result.Value.Count == 0
                ? $"No records found{searchInfo}."
                : $"{result.Value.Count} record(s){searchInfo}";
        }

        /// <summary>Sorts the grid again by the column the user last clicked, if any.</summary>
        private void ReapplySort()
        {
            DataGridViewColumn? sortedColumn = peopleDataGridView.SortedColumn;
            if (sortedColumn == null)
            {
                return;
            }
            // SortOrder (what the grid remembers) and ListSortDirection (what Sort() needs) are different enums.
            ListSortDirection direction = peopleDataGridView.SortOrder == SortOrder.Descending
                ? ListSortDirection.Descending
                : ListSortDirection.Ascending;
            peopleDataGridView.Sort(sortedColumn, direction);
        }

        /// <summary>Asks where to save, then exports the list currently on screen to a CSV file.</summary>
        private void ExportToCsv()
        {
            // The dialog only chooses the file; the controller builds and writes it.
            using SaveFileDialog dialog = new SaveFileDialog
            {
                Title = "Export records to CSV",
                Filter = "CSV files (*.csv)|*.csv",
                FileName = $"festival-records-{DateTime.Now:yyyy-MM-dd}.csv"
            };
            if (dialog.ShowDialog(this) != DialogResult.OK)
            {
                return;
            }

            // Same role filter and search text as the grid, so the file matches what the user sees.
            OperationResult result = _controller.ExportToCsv(dialog.FileName, GetSelectedRole(), searchTextBox.Text.Trim());
            if (result.Success)
            {
                ShowInfo(result.Message);
            }
            else
            {
                ShowError(result.Message);
            }
        }

        /// <summary>The role chosen in the filter, or null for "All".</summary>
        private PersonRole? GetSelectedRole()
        {
            // The first entry is the text "All", so any item that is not a PersonRole means no filter.
            return roleComboBox.SelectedItem is PersonRole role ? role : null;
        }

        /// <summary>Opens the add dialog and refreshes the list if a record was saved.</summary>
        private void AddPerson()
        {
            // The dialog closes with OK only after a successful save, so Cancel never reloads the list.
            using PersonForm form = new PersonForm(_controller);
            if (form.ShowDialog(this) == DialogResult.OK)
            {
                LoadPeople();
            }
        }

        /// <summary>Opens the edit dialog for the ID in the PersonID box.</summary>
        private void EditPerson()
        {
            // The ID comes from the PersonID box, which the user can type into or fill by clicking a row.
            // The controller checks it first, so an unknown or deleted ID shows "Record not found".
            int personId = (int)personIdNumericUpDown.Value;
            OperationResult<PersonInput> result = _controller.GetPersonInput(personId);
            if (!result.Success)
            {
                ShowError(result.Message);
                return;
            }

            // Edit mode: the dialog opens with the current values already filled in.
            using PersonForm form = new PersonForm(_controller, personId, result.Value);
            if (form.ShowDialog(this) == DialogResult.OK)
            {
                LoadPeople();
            }
        }

        /// <summary>Soft deletes the person in the PersonID box after asking for confirmation.</summary>
        private void DeletePerson()
        {
            // Look the person up first so the confirmation question can show their name and role.
            int personId = (int)personIdNumericUpDown.Value;
            OperationResult<Person> found = _controller.GetPerson(personId);
            if (!found.Success)
            {
                ShowError(found.Message);
                return;
            }

            // "No" is the default button, so pressing Enter by accident does not delete anything.
            DialogResult answer = MessageBox.Show(this,
                $"Delete {found.Value}?\n\nThe record will move to View > Deleted records and can be restored later.",
                "Confirm delete", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2);
            if (answer != DialogResult.Yes)
            {
                return;
            }

            // The user said Yes: the controller soft deletes the record.
            OperationResult result = _controller.DeletePerson(personId);
            if (result.Success)
            {
                ShowInfo(result.Message);
            }
            else
            {
                ShowError(result.Message);
            }
            LoadPeople();
        }

        /// <summary>Shows a success message in an information box.</summary>
        private void ShowInfo(string message)
        {
            MessageBox.Show(this, message, Text, MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        /// <summary>Shows an error message in a warning box; the application keeps running.</summary>
        private void ShowError(string message)
        {
            MessageBox.Show(this, message, Text, MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        // ----- Event handlers: each one forwards to a method above -----

        /// <summary>Changing the role filter reloads the list for that role.</summary>
        private void RoleComboBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadPeople();
        }

        /// <summary>Keeps the PersonID box in step with the selected row.</summary>
        private void PeopleDataGridView_SelectionChanged(object sender, EventArgs e)
        {
            // Clicking a row copies its ID into the PersonID box.
            // SelectedRows is used because CurrentRow still points at the old row while this event runs.
            if (peopleDataGridView.SelectedRows.Count > 0
                && peopleDataGridView.SelectedRows[0].Cells[idColumn.Index].Value is int personId)
            {
                // The ID box is a NumericUpDown, so it can only ever hold a whole number.
                personIdNumericUpDown.Value = personId;
            }
        }

        /// <summary>Double-clicking a row opens it for editing; the click has already copied its ID.</summary>
        private void PeopleDataGridView_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            // RowIndex is -1 when the header row is double-clicked.
            if (e.RowIndex >= 0)
            {
                EditPerson();
            }
        }

        // Buttons and menu items call the same methods, so both routes behave identically.
        private void AddButton_Click(object sender, EventArgs e) => AddPerson();
        private void EditButton_Click(object sender, EventArgs e) => EditPerson();
        private void DeleteButton_Click(object sender, EventArgs e) => DeletePerson();
        private void AddMenuItem_Click(object sender, EventArgs e) => AddPerson();
        private void EditMenuItem_Click(object sender, EventArgs e) => EditPerson();
        private void DeleteMenuItem_Click(object sender, EventArgs e) => DeletePerson();

        // View menu: each item selects the matching entry in the role filter.
        private void AllRecordsMenuItem_Click(object sender, EventArgs e) => roleComboBox.SelectedIndex = 0;
        private void PerformersMenuItem_Click(object sender, EventArgs e) => roleComboBox.SelectedItem = PersonRole.Performer;
        private void CrewMenuItem_Click(object sender, EventArgs e) => roleComboBox.SelectedItem = PersonRole.Crew;
        private void VendorsMenuItem_Click(object sender, EventArgs e) => roleComboBox.SelectedItem = PersonRole.Vendor;

        /// <summary>Opens the deleted records window as a dialog.</summary>
        private void DeletedRecordsMenuItem_Click(object sender, EventArgs e)
        {
            using DeletedRecordsForm form = new DeletedRecordsForm(_controller);
            // ShowDialog waits until the window is closed, so the reload below sees any restores.
            form.ShowDialog(this);
            // Restored records must reappear in the main list.
            LoadPeople();
        }

        // ----- Extension features: search, cost report, export to CSV -----

        /// <summary>Search button: reload the list using the text in the search box.</summary>
        private void SearchButton_Click(object sender, EventArgs e) => LoadPeople();

        /// <summary>Clear button: empty the search box and show the full list again.</summary>
        private void ClearSearchButton_Click(object sender, EventArgs e)
        {
            searchTextBox.Clear();
            LoadPeople();
        }

        /// <summary>Pressing Enter in the search box searches straight away.</summary>
        private void SearchTextBox_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                // Stops Windows playing the "ding" sound for Enter in a single-line text box.
                e.SuppressKeyPress = true;
                LoadPeople();
            }
        }

        /// <summary>Tools > Search: put the cursor in the search box.</summary>
        private void SearchMenuItem_Click(object sender, EventArgs e) => searchTextBox.Focus();

        /// <summary>Tools > Cost report: opens the report window as a dialog.</summary>
        private void CostReportMenuItem_Click(object sender, EventArgs e)
        {
            using CostReportForm form = new CostReportForm(_controller);
            form.ShowDialog(this);
        }

        /// <summary>File > Export to CSV.</summary>
        private void ExportCsvMenuItem_Click(object sender, EventArgs e) => ExportToCsv();

        /// <summary>File > Exit: closing the main window ends the application.</summary>
        private void ExitMenuItem_Click(object sender, EventArgs e)
        {
            // Closing the main window ends Application.Run in Program.
            Close();
        }
    }
}
