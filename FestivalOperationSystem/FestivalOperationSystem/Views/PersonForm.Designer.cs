namespace FestivalOperationSystem.Views
{
    partial class PersonForm
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            roleLabel = new Label();
            roleComboBox = new ComboBox();
            nameLabel = new Label();
            nameTextBox = new TextBox();
            telephoneLabel = new Label();
            telephoneTextBox = new TextBox();
            emailLabel = new Label();
            emailTextBox = new TextBox();
            performerGroupBox = new GroupBox();
            feeLabel = new Label();
            feeNumericUpDown = new NumericUpDown();
            genre1Label = new Label();
            genre1ComboBox = new ComboBox();
            genre2Label = new Label();
            genre2ComboBox = new ComboBox();
            crewGroupBox = new GroupBox();
            hourlyRateLabel = new Label();
            hourlyRateNumericUpDown = new NumericUpDown();
            employmentTypeLabel = new Label();
            employmentTypeComboBox = new ComboBox();
            weeklyHoursLabel = new Label();
            weeklyHoursNumericUpDown = new NumericUpDown();
            vendorGroupBox = new GroupBox();
            stallNameLabel = new Label();
            stallNameTextBox = new TextBox();
            category1Label = new Label();
            category1TextBox = new TextBox();
            category2Label = new Label();
            category2TextBox = new TextBox();
            category3Label = new Label();
            category3TextBox = new TextBox();
            saveButton = new Button();
            cancelEditButton = new Button();
            inputErrorProvider = new ErrorProvider(components);
            performerGroupBox.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)feeNumericUpDown).BeginInit();
            crewGroupBox.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)hourlyRateNumericUpDown).BeginInit();
            ((System.ComponentModel.ISupportInitialize)weeklyHoursNumericUpDown).BeginInit();
            vendorGroupBox.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)inputErrorProvider).BeginInit();
            SuspendLayout();
            //
            // roleLabel
            //
            roleLabel.AutoSize = true;
            roleLabel.Location = new Point(20, 23);
            roleLabel.Name = "roleLabel";
            roleLabel.Size = new Size(33, 15);
            roleLabel.TabIndex = 0;
            roleLabel.Text = "Role:";
            //
            // roleComboBox
            //
            roleComboBox.DropDownStyle = ComboBoxStyle.DropDownList;
            roleComboBox.Location = new Point(120, 20);
            roleComboBox.Name = "roleComboBox";
            roleComboBox.Size = new Size(150, 23);
            roleComboBox.TabIndex = 1;
            roleComboBox.SelectedIndexChanged += RoleComboBox_SelectedIndexChanged;
            //
            // nameLabel
            //
            nameLabel.AutoSize = true;
            nameLabel.Location = new Point(20, 58);
            nameLabel.Name = "nameLabel";
            nameLabel.Size = new Size(42, 15);
            nameLabel.TabIndex = 2;
            nameLabel.Text = "Name:";
            //
            // nameTextBox
            //
            nameTextBox.Location = new Point(120, 55);
            nameTextBox.MaxLength = 100;
            nameTextBox.Name = "nameTextBox";
            nameTextBox.Size = new Size(300, 23);
            nameTextBox.TabIndex = 3;
            //
            // telephoneLabel
            //
            telephoneLabel.AutoSize = true;
            telephoneLabel.Location = new Point(20, 93);
            telephoneLabel.Name = "telephoneLabel";
            telephoneLabel.Size = new Size(64, 15);
            telephoneLabel.TabIndex = 4;
            telephoneLabel.Text = "Telephone:";
            //
            // telephoneTextBox
            //
            telephoneTextBox.Location = new Point(120, 90);
            telephoneTextBox.MaxLength = 20;
            telephoneTextBox.Name = "telephoneTextBox";
            telephoneTextBox.Size = new Size(180, 23);
            telephoneTextBox.TabIndex = 5;
            //
            // emailLabel
            //
            emailLabel.AutoSize = true;
            emailLabel.Location = new Point(20, 128);
            emailLabel.Name = "emailLabel";
            emailLabel.Size = new Size(39, 15);
            emailLabel.TabIndex = 6;
            emailLabel.Text = "Email:";
            //
            // emailTextBox
            //
            emailTextBox.Location = new Point(120, 125);
            emailTextBox.MaxLength = 255;
            emailTextBox.Name = "emailTextBox";
            emailTextBox.Size = new Size(300, 23);
            emailTextBox.TabIndex = 7;
            emailTextBox.Leave += EmailTextBox_Leave;
            //
            // performerGroupBox
            //
            performerGroupBox.Controls.Add(feeLabel);
            performerGroupBox.Controls.Add(feeNumericUpDown);
            performerGroupBox.Controls.Add(genre1Label);
            performerGroupBox.Controls.Add(genre1ComboBox);
            performerGroupBox.Controls.Add(genre2Label);
            performerGroupBox.Controls.Add(genre2ComboBox);
            performerGroupBox.Location = new Point(20, 165);
            performerGroupBox.Name = "performerGroupBox";
            performerGroupBox.Size = new Size(430, 180);
            performerGroupBox.TabIndex = 8;
            performerGroupBox.TabStop = false;
            performerGroupBox.Text = "Performer";
            //
            // feeLabel
            //
            feeLabel.AutoSize = true;
            feeLabel.Location = new Point(15, 33);
            feeLabel.Name = "feeLabel";
            feeLabel.Size = new Size(28, 15);
            feeLabel.TabIndex = 0;
            feeLabel.Text = "Fee:";
            //
            // feeNumericUpDown
            //
            feeNumericUpDown.DecimalPlaces = 2;
            feeNumericUpDown.Location = new Point(110, 30);
            feeNumericUpDown.Maximum = new decimal(new int[] { 99999999, 0, 0, 0 });
            feeNumericUpDown.Name = "feeNumericUpDown";
            feeNumericUpDown.Size = new Size(150, 23);
            feeNumericUpDown.TabIndex = 1;
            feeNumericUpDown.ThousandsSeparator = true;
            //
            // genre1Label
            //
            genre1Label.AutoSize = true;
            genre1Label.Location = new Point(15, 68);
            genre1Label.Name = "genre1Label";
            genre1Label.Size = new Size(51, 15);
            genre1Label.TabIndex = 2;
            genre1Label.Text = "Genre 1:";
            //
            // genre1ComboBox
            //
            genre1ComboBox.Location = new Point(110, 65);
            genre1ComboBox.DropDownStyle = ComboBoxStyle.DropDownList;
            genre1ComboBox.Name = "genre1ComboBox";
            genre1ComboBox.Size = new Size(200, 23);
            genre1ComboBox.TabIndex = 3;
            //
            // genre2Label
            //
            genre2Label.AutoSize = true;
            genre2Label.Location = new Point(15, 103);
            genre2Label.Name = "genre2Label";
            genre2Label.Size = new Size(51, 15);
            genre2Label.TabIndex = 4;
            genre2Label.Text = "Genre 2:";
            //
            // genre2ComboBox
            //
            genre2ComboBox.Location = new Point(110, 100);
            genre2ComboBox.DropDownStyle = ComboBoxStyle.DropDownList;
            genre2ComboBox.Name = "genre2ComboBox";
            genre2ComboBox.Size = new Size(200, 23);
            genre2ComboBox.TabIndex = 5;
            //
            // crewGroupBox
            //
            crewGroupBox.Controls.Add(hourlyRateLabel);
            crewGroupBox.Controls.Add(hourlyRateNumericUpDown);
            crewGroupBox.Controls.Add(employmentTypeLabel);
            crewGroupBox.Controls.Add(employmentTypeComboBox);
            crewGroupBox.Controls.Add(weeklyHoursLabel);
            crewGroupBox.Controls.Add(weeklyHoursNumericUpDown);
            crewGroupBox.Location = new Point(20, 165);
            crewGroupBox.Name = "crewGroupBox";
            crewGroupBox.Size = new Size(430, 180);
            crewGroupBox.TabIndex = 9;
            crewGroupBox.TabStop = false;
            crewGroupBox.Text = "Crew";
            crewGroupBox.Visible = false;
            //
            // hourlyRateLabel
            //
            hourlyRateLabel.AutoSize = true;
            hourlyRateLabel.Location = new Point(15, 33);
            hourlyRateLabel.Name = "hourlyRateLabel";
            hourlyRateLabel.Size = new Size(70, 15);
            hourlyRateLabel.TabIndex = 0;
            hourlyRateLabel.Text = "Hourly rate:";
            //
            // hourlyRateNumericUpDown
            //
            hourlyRateNumericUpDown.DecimalPlaces = 2;
            hourlyRateNumericUpDown.Location = new Point(130, 30);
            hourlyRateNumericUpDown.Maximum = new decimal(new int[] { 999999, 0, 0, 0 });
            hourlyRateNumericUpDown.Minimum = new decimal(new int[] { 1, 0, 0, 131072 });
            hourlyRateNumericUpDown.Name = "hourlyRateNumericUpDown";
            hourlyRateNumericUpDown.Size = new Size(150, 23);
            hourlyRateNumericUpDown.TabIndex = 1;
            hourlyRateNumericUpDown.Value = new decimal(new int[] { 15, 0, 0, 0 });
            //
            // employmentTypeLabel
            //
            employmentTypeLabel.AutoSize = true;
            employmentTypeLabel.Location = new Point(15, 68);
            employmentTypeLabel.Name = "employmentTypeLabel";
            employmentTypeLabel.Size = new Size(103, 15);
            employmentTypeLabel.TabIndex = 2;
            employmentTypeLabel.Text = "Employment type:";
            //
            // employmentTypeComboBox
            //
            employmentTypeComboBox.DropDownStyle = ComboBoxStyle.DropDownList;
            employmentTypeComboBox.Location = new Point(130, 65);
            employmentTypeComboBox.Name = "employmentTypeComboBox";
            employmentTypeComboBox.Size = new Size(150, 23);
            employmentTypeComboBox.TabIndex = 3;
            employmentTypeComboBox.SelectedIndexChanged += EmploymentTypeComboBox_SelectedIndexChanged;
            //
            // weeklyHoursLabel
            //
            weeklyHoursLabel.AutoSize = true;
            weeklyHoursLabel.Location = new Point(15, 103);
            weeklyHoursLabel.Name = "weeklyHoursLabel";
            weeklyHoursLabel.Size = new Size(80, 15);
            weeklyHoursLabel.TabIndex = 4;
            weeklyHoursLabel.Text = "Weekly hours:";
            //
            // weeklyHoursNumericUpDown
            //
            weeklyHoursNumericUpDown.Location = new Point(130, 100);
            weeklyHoursNumericUpDown.Maximum = new decimal(new int[] { 40, 0, 0, 0 });
            weeklyHoursNumericUpDown.Minimum = new decimal(new int[] { 25, 0, 0, 0 });
            weeklyHoursNumericUpDown.Name = "weeklyHoursNumericUpDown";
            weeklyHoursNumericUpDown.Size = new Size(80, 23);
            weeklyHoursNumericUpDown.TabIndex = 5;
            weeklyHoursNumericUpDown.Value = new decimal(new int[] { 40, 0, 0, 0 });
            //
            // vendorGroupBox
            //
            vendorGroupBox.Controls.Add(stallNameLabel);
            vendorGroupBox.Controls.Add(stallNameTextBox);
            vendorGroupBox.Controls.Add(category1Label);
            vendorGroupBox.Controls.Add(category1TextBox);
            vendorGroupBox.Controls.Add(category2Label);
            vendorGroupBox.Controls.Add(category2TextBox);
            vendorGroupBox.Controls.Add(category3Label);
            vendorGroupBox.Controls.Add(category3TextBox);
            vendorGroupBox.Location = new Point(20, 165);
            vendorGroupBox.Name = "vendorGroupBox";
            vendorGroupBox.Size = new Size(430, 180);
            vendorGroupBox.TabIndex = 10;
            vendorGroupBox.TabStop = false;
            vendorGroupBox.Text = "Vendor";
            vendorGroupBox.Visible = false;
            //
            // stallNameLabel
            //
            stallNameLabel.AutoSize = true;
            stallNameLabel.Location = new Point(15, 33);
            stallNameLabel.Name = "stallNameLabel";
            stallNameLabel.Size = new Size(67, 15);
            stallNameLabel.TabIndex = 0;
            stallNameLabel.Text = "Stall name:";
            //
            // stallNameTextBox
            //
            stallNameTextBox.Location = new Point(110, 30);
            stallNameTextBox.MaxLength = 100;
            stallNameTextBox.Name = "stallNameTextBox";
            stallNameTextBox.Size = new Size(290, 23);
            stallNameTextBox.TabIndex = 1;
            //
            // category1Label
            //
            category1Label.AutoSize = true;
            category1Label.Location = new Point(15, 68);
            category1Label.Name = "category1Label";
            category1Label.Size = new Size(67, 15);
            category1Label.TabIndex = 2;
            category1Label.Text = "Category 1:";
            //
            // category1TextBox
            //
            category1TextBox.Location = new Point(110, 65);
            category1TextBox.MaxLength = 50;
            category1TextBox.Name = "category1TextBox";
            category1TextBox.Size = new Size(290, 23);
            category1TextBox.TabIndex = 3;
            //
            // category2Label
            //
            category2Label.AutoSize = true;
            category2Label.Location = new Point(15, 103);
            category2Label.Name = "category2Label";
            category2Label.Size = new Size(67, 15);
            category2Label.TabIndex = 4;
            category2Label.Text = "Category 2:";
            //
            // category2TextBox
            //
            category2TextBox.Location = new Point(110, 100);
            category2TextBox.MaxLength = 50;
            category2TextBox.Name = "category2TextBox";
            category2TextBox.Size = new Size(290, 23);
            category2TextBox.TabIndex = 5;
            //
            // category3Label
            //
            category3Label.AutoSize = true;
            category3Label.Location = new Point(15, 138);
            category3Label.Name = "category3Label";
            category3Label.Size = new Size(67, 15);
            category3Label.TabIndex = 6;
            category3Label.Text = "Category 3:";
            //
            // category3TextBox
            //
            category3TextBox.Location = new Point(110, 135);
            category3TextBox.MaxLength = 50;
            category3TextBox.Name = "category3TextBox";
            category3TextBox.Size = new Size(290, 23);
            category3TextBox.TabIndex = 7;
            //
            // saveButton
            //
            saveButton.Location = new Point(264, 362);
            saveButton.Name = "saveButton";
            saveButton.Size = new Size(90, 30);
            saveButton.TabIndex = 11;
            saveButton.Text = "&Save";
            saveButton.UseVisualStyleBackColor = true;
            saveButton.Click += SaveButton_Click;
            //
            // cancelEditButton
            //
            cancelEditButton.DialogResult = DialogResult.Cancel;
            cancelEditButton.Location = new Point(360, 362);
            cancelEditButton.Name = "cancelEditButton";
            cancelEditButton.Size = new Size(90, 30);
            cancelEditButton.TabIndex = 12;
            cancelEditButton.Text = "Cancel";
            cancelEditButton.UseVisualStyleBackColor = true;
            //
            // inputErrorProvider
            //
            inputErrorProvider.BlinkStyle = ErrorBlinkStyle.NeverBlink;
            inputErrorProvider.ContainerControl = this;
            //
            // PersonForm
            //
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            CancelButton = cancelEditButton;
            ClientSize = new Size(474, 410);
            Controls.Add(roleLabel);
            Controls.Add(roleComboBox);
            Controls.Add(nameLabel);
            Controls.Add(nameTextBox);
            Controls.Add(telephoneLabel);
            Controls.Add(telephoneTextBox);
            Controls.Add(emailLabel);
            Controls.Add(emailTextBox);
            Controls.Add(performerGroupBox);
            Controls.Add(crewGroupBox);
            Controls.Add(vendorGroupBox);
            Controls.Add(saveButton);
            Controls.Add(cancelEditButton);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "PersonForm";
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.CenterParent;
            Text = "Record";
            performerGroupBox.ResumeLayout(false);
            performerGroupBox.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)feeNumericUpDown).EndInit();
            crewGroupBox.ResumeLayout(false);
            crewGroupBox.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)hourlyRateNumericUpDown).EndInit();
            ((System.ComponentModel.ISupportInitialize)weeklyHoursNumericUpDown).EndInit();
            vendorGroupBox.ResumeLayout(false);
            vendorGroupBox.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)inputErrorProvider).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label roleLabel;
        private ComboBox roleComboBox;
        private Label nameLabel;
        private TextBox nameTextBox;
        private Label telephoneLabel;
        private TextBox telephoneTextBox;
        private Label emailLabel;
        private TextBox emailTextBox;
        private GroupBox performerGroupBox;
        private Label feeLabel;
        private NumericUpDown feeNumericUpDown;
        private Label genre1Label;
        private ComboBox genre1ComboBox;
        private Label genre2Label;
        private ComboBox genre2ComboBox;
        private GroupBox crewGroupBox;
        private Label hourlyRateLabel;
        private NumericUpDown hourlyRateNumericUpDown;
        private Label employmentTypeLabel;
        private ComboBox employmentTypeComboBox;
        private Label weeklyHoursLabel;
        private NumericUpDown weeklyHoursNumericUpDown;
        private GroupBox vendorGroupBox;
        private Label stallNameLabel;
        private TextBox stallNameTextBox;
        private Label category1Label;
        private TextBox category1TextBox;
        private Label category2Label;
        private TextBox category2TextBox;
        private Label category3Label;
        private TextBox category3TextBox;
        private Button saveButton;
        private Button cancelEditButton;
        private ErrorProvider inputErrorProvider;
    }
}
