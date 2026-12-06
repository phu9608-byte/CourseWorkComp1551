using FestivalOperationSystem.Controllers;
using FestivalOperationSystem.Models;

namespace FestivalOperationSystem.Views
{
    /// <summary>
    /// Dialog for adding a new person or editing an existing one (View in MVC).
    /// It only checks that required boxes are filled in; all other rules are checked
    /// by the Model and Service layers through the controller.
    /// </summary>
    public partial class PersonForm : Form
    {
        // Used to save, to load the genre list and to check emails; the form has no other dependency.
        private readonly PersonController _controller;

        // 0 while adding a new record; the record's ID while editing.
        private readonly int _personId;

        /// <summary>Opens the dialog in "add" mode.</summary>
        public PersonForm(PersonController controller)
            : this(controller, 0, null)
        {
        }

        /// <summary>Opens the dialog in "edit" mode, filled with the current values.</summary>
        public PersonForm(PersonController controller, int personId, PersonInput? existing)
        {
            InitializeComponent();
            _controller = controller;
            _personId = personId;

            // Fill the drop-down lists from the enums so they always match the Model.
            foreach (PersonRole role in Enum.GetValues<PersonRole>())
            {
                roleComboBox.Items.Add(role);
            }
            foreach (EmploymentType type in Enum.GetValues<EmploymentType>())
            {
                employmentTypeComboBox.Items.Add(type);
            }
            // FullTime is the default; selecting it also sets the 25-40 hour range.
            employmentTypeComboBox.SelectedItem = EmploymentType.FullTime;
            // Load the genres before filling the fields, so an existing genre can be selected.
            LoadGenres();

            // No existing values means "add" mode; otherwise the boxes are filled for editing.
            if (existing == null)
            {
                Text = "Add new record";
                // Performer is the default role for a new record; the user can change it.
                roleComboBox.SelectedItem = PersonRole.Performer;
            }
            else
            {
                Text = $"Edit record #{personId}";
                // Fill the boxes before locking the Role box, so the right group of fields is shown.
                FillFields(existing);
                // Changing the role of an existing record is not allowed.
                roleComboBox.Enabled = false;
            }
        }

        /// <summary>The role currently chosen in the Role box.</summary>
        private PersonRole SelectedRole => (PersonRole)roleComboBox.SelectedItem!;

        /// <summary>Fills both genre drop-down lists with the genres stored in the database.</summary>
        private void LoadGenres()
        {
            OperationResult<List<string>> result = _controller.GetGenres();
            if (!result.Success)
            {
                MessageBox.Show(this, result.Message, "Cannot load genres", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            // Both lists offer the same genres; the service rejects the same genre chosen twice.
            genre1ComboBox.Items.AddRange(result.Value.ToArray());
            genre2ComboBox.Items.AddRange(result.Value.ToArray());
        }

        /// <summary>Puts the values of an existing person into the boxes.</summary>
        private void FillFields(PersonInput input)
        {
            roleComboBox.SelectedItem = input.Role;
            nameTextBox.Text = input.Name;
            telephoneTextBox.Text = input.Telephone;
            emailTextBox.Text = input.Email;

            // Values are clamped to each control's range so an unusual stored value cannot throw.
            feeNumericUpDown.Value = Math.Clamp(input.Fee, feeNumericUpDown.Minimum, feeNumericUpDown.Maximum);
            genre1ComboBox.SelectedItem = input.Genres.ElementAtOrDefault(0);
            genre2ComboBox.SelectedItem = input.Genres.ElementAtOrDefault(1);

            if (input.Role == PersonRole.Crew)
            {
                hourlyRateNumericUpDown.Value = Math.Clamp(input.HourlyRate, hourlyRateNumericUpDown.Minimum, hourlyRateNumericUpDown.Maximum);
                // Selecting the type first sets the allowed range for the hours box.
                employmentTypeComboBox.SelectedItem = input.EmploymentType;
                weeklyHoursNumericUpDown.Value = Math.Clamp(input.WeeklyHours, weeklyHoursNumericUpDown.Minimum, weeklyHoursNumericUpDown.Maximum);
            }

            // A missing category becomes an empty box instead of null.
            stallNameTextBox.Text = input.StallName;
            category1TextBox.Text = input.Categories.ElementAtOrDefault(0) ?? string.Empty;
            category2TextBox.Text = input.Categories.ElementAtOrDefault(1) ?? string.Empty;
            category3TextBox.Text = input.Categories.ElementAtOrDefault(2) ?? string.Empty;
        }

        /// <summary>Collects the values from the boxes into a PersonInput for the controller.</summary>
        private PersonInput ReadInput()
        {
            // Every box is read whatever the role; the controller only uses the fields of the chosen role.
            // Number boxes cannot hold letters, so no parsing errors are possible here.
            return new PersonInput
            {
                Role = SelectedRole,
                Name = nameTextBox.Text,
                Telephone = telephoneTextBox.Text,
                Email = emailTextBox.Text,
                Fee = feeNumericUpDown.Value,
                Genres = new List<string> { genre1ComboBox.Text, genre2ComboBox.Text },
                HourlyRate = hourlyRateNumericUpDown.Value,
                EmploymentType = (EmploymentType)employmentTypeComboBox.SelectedItem!,
                WeeklyHours = (int)weeklyHoursNumericUpDown.Value,
                StallName = stallNameTextBox.Text,
                Categories = new List<string> { category1TextBox.Text, category2TextBox.Text, category3TextBox.Text }
            };
        }

        /// <summary>
        /// Marks every empty required box with an error icon.
        /// Returns true when all required boxes for the chosen role are filled in.
        /// A drop-down list with nothing selected has empty Text, so one check covers both kinds of box.
        /// </summary>
        private bool CheckRequiredFields()
        {
            List<Control> required = new List<Control> { nameTextBox, telephoneTextBox, emailTextBox };
            if (SelectedRole == PersonRole.Performer)
            {
                required.AddRange(new Control[] { genre1ComboBox, genre2ComboBox });
            }
            else if (SelectedRole == PersonRole.Vendor)
            {
                required.AddRange(new Control[] { stallNameTextBox, category1TextBox, category2TextBox, category3TextBox });
            }

            // Every box is checked (no early exit) so all missing fields are marked at once.
            bool allFilled = true;
            foreach (Control box in required)
            {
                bool isEmpty = string.IsNullOrWhiteSpace(box.Text);
                // An empty message removes the error icon from a box that is now filled in.
                inputErrorProvider.SetError(box, isEmpty ? "This field is required." : string.Empty);
                allFilled &= !isEmpty;
            }
            // false keeps the dialog open so the user can fill in the marked boxes.
            return allFilled;
        }

        /// <summary>
        /// Sets the allowed range of the weekly hours box.
        /// The order matters: NumericUpDown refuses a minimum above its current maximum.
        /// </summary>
        private void SetWeeklyHoursRange(int min, int max)
        {
            // Moving up (PartTime to FullTime): raise the maximum first, then the minimum.
            // Moving down: lower the minimum first, then the maximum.
            if (min > weeklyHoursNumericUpDown.Maximum)
            {
                weeklyHoursNumericUpDown.Maximum = max;
                weeklyHoursNumericUpDown.Minimum = min;
            }
            else
            {
                weeklyHoursNumericUpDown.Minimum = min;
                weeklyHoursNumericUpDown.Maximum = max;
            }
        }

        // ----- Event handlers -----

        /// <summary>Shows the group of fields for the chosen role and hides the others.</summary>
        private void RoleComboBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            // Show only the box of fields that belongs to the chosen role.
            performerGroupBox.Visible = SelectedRole == PersonRole.Performer;
            crewGroupBox.Visible = SelectedRole == PersonRole.Crew;
            vendorGroupBox.Visible = SelectedRole == PersonRole.Vendor;
        }

        /// <summary>Updates the allowed weekly hours when the contract type changes.</summary>
        private void EmploymentTypeComboBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            // FullTime allows 25-40 hours, PartTime 1-24; the box clamps its value automatically.
            EmploymentType type = (EmploymentType)employmentTypeComboBox.SelectedItem!;
            SetWeeklyHoursRange(Crew.GetMinHours(type), Crew.GetMaxHours(type));
        }

        /// <summary>Checks the email as soon as the user leaves the Email box.</summary>
        private void EmailTextBox_Leave(object sender, EventArgs e)
        {
            // Report a duplicate email straight away instead of waiting for Save.
            if (string.IsNullOrWhiteSpace(emailTextBox.Text))
            {
                return;
            }
            // _personId lets an edited record keep its own email without an error.
            OperationResult result = _controller.CheckEmail(emailTextBox.Text, _personId);
            inputErrorProvider.SetError(emailTextBox, result.Success ? string.Empty : result.Message);
        }

        /// <summary>Checks the required boxes, saves through the controller and closes on success.</summary>
        private void SaveButton_Click(object sender, EventArgs e)
        {
            if (!CheckRequiredFields())
            {
                return;
            }

            // _personId is 0 in add mode, so the same button either adds or updates.
            PersonInput input = ReadInput();
            OperationResult result = _personId == 0
                ? _controller.AddPerson(input)
                : _controller.UpdatePerson(_personId, input);

            if (!result.Success)
            {
                // Keep the dialog open with everything the user typed, so they can fix it.
                MessageBox.Show(this, result.Message, "Cannot save", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Confirm the save, including the new PersonID when a record was added.
            MessageBox.Show(this, result.Message, "Saved", MessageBoxButtons.OK, MessageBoxIcon.Information);
            // Setting DialogResult closes the dialog and tells MainForm to reload its list.
            DialogResult = DialogResult.OK;
        }
    }
}
