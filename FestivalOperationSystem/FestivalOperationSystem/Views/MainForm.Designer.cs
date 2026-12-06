namespace FestivalOperationSystem.Views
{
    partial class MainForm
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
            appMenuStrip = new MenuStrip();
            fileMenuItem = new ToolStripMenuItem();
            exitMenuItem = new ToolStripMenuItem();
            recordsMenuItem = new ToolStripMenuItem();
            addMenuItem = new ToolStripMenuItem();
            editMenuItem = new ToolStripMenuItem();
            deleteMenuItem = new ToolStripMenuItem();
            viewMenuItem = new ToolStripMenuItem();
            allRecordsMenuItem = new ToolStripMenuItem();
            performersMenuItem = new ToolStripMenuItem();
            crewMenuItem = new ToolStripMenuItem();
            vendorsMenuItem = new ToolStripMenuItem();
            viewMenuSeparator = new ToolStripSeparator();
            deletedRecordsMenuItem = new ToolStripMenuItem();
            exportCsvMenuItem = new ToolStripMenuItem();
            fileMenuSeparator = new ToolStripSeparator();
            toolsMenuItem = new ToolStripMenuItem();
            searchMenuItem = new ToolStripMenuItem();
            costReportMenuItem = new ToolStripMenuItem();
            toolBarPanel = new Panel();
            roleLabel = new Label();
            roleComboBox = new ComboBox();
            personIdLabel = new Label();
            personIdNumericUpDown = new NumericUpDown();
            editButton = new Button();
            deleteButton = new Button();
            addButton = new Button();
            searchLabel = new Label();
            searchTextBox = new TextBox();
            searchButton = new Button();
            clearSearchButton = new Button();
            peopleDataGridView = new DataGridView();
            idColumn = new DataGridViewTextBoxColumn();
            nameColumn = new DataGridViewTextBoxColumn();
            roleColumn = new DataGridViewTextBoxColumn();
            telephoneColumn = new DataGridViewTextBoxColumn();
            emailColumn = new DataGridViewTextBoxColumn();
            detailsColumn = new DataGridViewTextBoxColumn();
            appStatusStrip = new StatusStrip();
            statusLabel = new ToolStripStatusLabel();
            appMenuStrip.SuspendLayout();
            toolBarPanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)personIdNumericUpDown).BeginInit();
            ((System.ComponentModel.ISupportInitialize)peopleDataGridView).BeginInit();
            appStatusStrip.SuspendLayout();
            SuspendLayout();
            //
            // appMenuStrip
            //
            appMenuStrip.Items.AddRange(new ToolStripItem[] { fileMenuItem, recordsMenuItem, viewMenuItem, toolsMenuItem });
            appMenuStrip.Location = new Point(0, 0);
            appMenuStrip.Name = "appMenuStrip";
            appMenuStrip.Size = new Size(1000, 24);
            appMenuStrip.TabIndex = 0;
            //
            // fileMenuItem
            //
            fileMenuItem.DropDownItems.AddRange(new ToolStripItem[] { exportCsvMenuItem, fileMenuSeparator, exitMenuItem });
            fileMenuItem.Name = "fileMenuItem";
            fileMenuItem.Text = "&File";
            //
            // exitMenuItem
            //
            exitMenuItem.Name = "exitMenuItem";
            exitMenuItem.Text = "E&xit";
            exitMenuItem.Click += ExitMenuItem_Click;
            //
            // recordsMenuItem
            //
            recordsMenuItem.DropDownItems.AddRange(new ToolStripItem[] { addMenuItem, editMenuItem, deleteMenuItem });
            recordsMenuItem.Name = "recordsMenuItem";
            recordsMenuItem.Text = "&Records";
            //
            // addMenuItem
            //
            addMenuItem.Name = "addMenuItem";
            addMenuItem.ShortcutKeys = Keys.Control | Keys.N;
            addMenuItem.Text = "&Add new record...";
            addMenuItem.Click += AddMenuItem_Click;
            //
            // editMenuItem
            //
            editMenuItem.Name = "editMenuItem";
            editMenuItem.Text = "&Edit record by ID";
            editMenuItem.Click += EditMenuItem_Click;
            //
            // deleteMenuItem
            //
            deleteMenuItem.Name = "deleteMenuItem";
            deleteMenuItem.Text = "&Delete record by ID";
            deleteMenuItem.Click += DeleteMenuItem_Click;
            //
            // viewMenuItem
            //
            viewMenuItem.DropDownItems.AddRange(new ToolStripItem[] { allRecordsMenuItem, performersMenuItem, crewMenuItem, vendorsMenuItem, viewMenuSeparator, deletedRecordsMenuItem });
            viewMenuItem.Name = "viewMenuItem";
            viewMenuItem.Text = "&View";
            //
            // allRecordsMenuItem
            //
            allRecordsMenuItem.Name = "allRecordsMenuItem";
            allRecordsMenuItem.Text = "&All records";
            allRecordsMenuItem.Click += AllRecordsMenuItem_Click;
            //
            // performersMenuItem
            //
            performersMenuItem.Name = "performersMenuItem";
            performersMenuItem.Text = "&Performers only";
            performersMenuItem.Click += PerformersMenuItem_Click;
            //
            // crewMenuItem
            //
            crewMenuItem.Name = "crewMenuItem";
            crewMenuItem.Text = "&Crew only";
            crewMenuItem.Click += CrewMenuItem_Click;
            //
            // vendorsMenuItem
            //
            vendorsMenuItem.Name = "vendorsMenuItem";
            vendorsMenuItem.Text = "&Vendors only";
            vendorsMenuItem.Click += VendorsMenuItem_Click;
            //
            // viewMenuSeparator
            //
            viewMenuSeparator.Name = "viewMenuSeparator";
            //
            // deletedRecordsMenuItem
            //
            deletedRecordsMenuItem.Name = "deletedRecordsMenuItem";
            deletedRecordsMenuItem.Text = "&Deleted records...";
            deletedRecordsMenuItem.Click += DeletedRecordsMenuItem_Click;
            //
            // exportCsvMenuItem
            //
            exportCsvMenuItem.Name = "exportCsvMenuItem";
            exportCsvMenuItem.Text = "&Export to CSV...";
            exportCsvMenuItem.Click += ExportCsvMenuItem_Click;
            //
            // fileMenuSeparator
            //
            fileMenuSeparator.Name = "fileMenuSeparator";
            //
            // toolsMenuItem
            //
            toolsMenuItem.DropDownItems.AddRange(new ToolStripItem[] { searchMenuItem, costReportMenuItem });
            toolsMenuItem.Name = "toolsMenuItem";
            toolsMenuItem.Text = "&Tools";
            //
            // searchMenuItem
            //
            searchMenuItem.Name = "searchMenuItem";
            searchMenuItem.ShortcutKeys = Keys.Control | Keys.F;
            searchMenuItem.Text = "&Search by name or email";
            searchMenuItem.Click += SearchMenuItem_Click;
            //
            // costReportMenuItem
            //
            costReportMenuItem.Name = "costReportMenuItem";
            costReportMenuItem.Text = "&Cost report...";
            costReportMenuItem.Click += CostReportMenuItem_Click;
            //
            // toolBarPanel
            //
            toolBarPanel.Controls.Add(searchLabel);
            toolBarPanel.Controls.Add(searchTextBox);
            toolBarPanel.Controls.Add(searchButton);
            toolBarPanel.Controls.Add(clearSearchButton);
            toolBarPanel.Controls.Add(roleLabel);
            toolBarPanel.Controls.Add(roleComboBox);
            toolBarPanel.Controls.Add(personIdLabel);
            toolBarPanel.Controls.Add(personIdNumericUpDown);
            toolBarPanel.Controls.Add(editButton);
            toolBarPanel.Controls.Add(deleteButton);
            toolBarPanel.Controls.Add(addButton);
            toolBarPanel.Dock = DockStyle.Top;
            toolBarPanel.Location = new Point(0, 24);
            toolBarPanel.Name = "toolBarPanel";
            toolBarPanel.Size = new Size(1000, 84);
            toolBarPanel.TabIndex = 1;
            //
            // searchLabel
            //
            searchLabel.AutoSize = true;
            searchLabel.Location = new Point(12, 53);
            searchLabel.Name = "searchLabel";
            searchLabel.Size = new Size(45, 15);
            searchLabel.TabIndex = 7;
            searchLabel.Text = "Search:";
            //
            // searchTextBox
            //
            searchTextBox.Location = new Point(70, 49);
            searchTextBox.MaxLength = 100;
            searchTextBox.Name = "searchTextBox";
            searchTextBox.PlaceholderText = "Part of a name or email";
            searchTextBox.Size = new Size(300, 23);
            searchTextBox.TabIndex = 8;
            searchTextBox.KeyDown += SearchTextBox_KeyDown;
            //
            // searchButton
            //
            searchButton.Location = new Point(380, 47);
            searchButton.Name = "searchButton";
            searchButton.Size = new Size(90, 27);
            searchButton.TabIndex = 9;
            searchButton.Text = "&Search";
            searchButton.UseVisualStyleBackColor = true;
            searchButton.Click += SearchButton_Click;
            //
            // clearSearchButton
            //
            clearSearchButton.Location = new Point(476, 47);
            clearSearchButton.Name = "clearSearchButton";
            clearSearchButton.Size = new Size(90, 27);
            clearSearchButton.TabIndex = 10;
            clearSearchButton.Text = "C&lear";
            clearSearchButton.UseVisualStyleBackColor = true;
            clearSearchButton.Click += ClearSearchButton_Click;
            //
            // roleLabel
            //
            roleLabel.AutoSize = true;
            roleLabel.Location = new Point(12, 15);
            roleLabel.Name = "roleLabel";
            roleLabel.Size = new Size(33, 15);
            roleLabel.TabIndex = 0;
            roleLabel.Text = "Role:";
            //
            // roleComboBox
            //
            roleComboBox.DropDownStyle = ComboBoxStyle.DropDownList;
            roleComboBox.Location = new Point(55, 11);
            roleComboBox.Name = "roleComboBox";
            roleComboBox.Size = new Size(130, 23);
            roleComboBox.TabIndex = 1;
            roleComboBox.SelectedIndexChanged += RoleComboBox_SelectedIndexChanged;
            //
            // personIdLabel
            //
            personIdLabel.AutoSize = true;
            personIdLabel.Location = new Point(215, 15);
            personIdLabel.Name = "personIdLabel";
            personIdLabel.Size = new Size(57, 15);
            personIdLabel.TabIndex = 2;
            personIdLabel.Text = "PersonID:";
            //
            // personIdNumericUpDown
            //
            personIdNumericUpDown.Location = new Point(280, 11);
            personIdNumericUpDown.Maximum = new decimal(new int[] { 1000000, 0, 0, 0 });
            personIdNumericUpDown.Name = "personIdNumericUpDown";
            personIdNumericUpDown.Size = new Size(90, 23);
            personIdNumericUpDown.TabIndex = 3;
            //
            // editButton
            //
            editButton.Location = new Point(380, 9);
            editButton.Name = "editButton";
            editButton.Size = new Size(90, 27);
            editButton.TabIndex = 4;
            editButton.Text = "&Edit";
            editButton.UseVisualStyleBackColor = true;
            editButton.Click += EditButton_Click;
            //
            // deleteButton
            //
            deleteButton.Location = new Point(476, 9);
            deleteButton.Name = "deleteButton";
            deleteButton.Size = new Size(90, 27);
            deleteButton.TabIndex = 5;
            deleteButton.Text = "&Delete";
            deleteButton.UseVisualStyleBackColor = true;
            deleteButton.Click += DeleteButton_Click;
            //
            // addButton
            //
            addButton.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            addButton.Location = new Point(878, 9);
            addButton.Name = "addButton";
            addButton.Size = new Size(110, 27);
            addButton.TabIndex = 6;
            addButton.Text = "&Add new...";
            addButton.UseVisualStyleBackColor = true;
            addButton.Click += AddButton_Click;
            //
            // peopleDataGridView
            //
            peopleDataGridView.AllowUserToAddRows = false;
            peopleDataGridView.AllowUserToDeleteRows = false;
            peopleDataGridView.AllowUserToResizeRows = false;
            peopleDataGridView.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            peopleDataGridView.Columns.AddRange(new DataGridViewColumn[] { idColumn, nameColumn, roleColumn, telephoneColumn, emailColumn, detailsColumn });
            peopleDataGridView.Dock = DockStyle.Fill;
            peopleDataGridView.Location = new Point(0, 108);
            peopleDataGridView.MultiSelect = false;
            peopleDataGridView.Name = "peopleDataGridView";
            peopleDataGridView.ReadOnly = true;
            peopleDataGridView.RowHeadersVisible = false;
            peopleDataGridView.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            peopleDataGridView.Size = new Size(1000, 470);
            peopleDataGridView.TabIndex = 2;
            peopleDataGridView.CellDoubleClick += PeopleDataGridView_CellDoubleClick;
            peopleDataGridView.SelectionChanged += PeopleDataGridView_SelectionChanged;
            //
            // idColumn
            //
            idColumn.HeaderText = "ID";
            idColumn.Name = "idColumn";
            idColumn.ReadOnly = true;
            idColumn.Width = 50;
            //
            // nameColumn
            //
            nameColumn.HeaderText = "Name";
            nameColumn.Name = "nameColumn";
            nameColumn.ReadOnly = true;
            nameColumn.Width = 170;
            //
            // roleColumn
            //
            roleColumn.HeaderText = "Role";
            roleColumn.Name = "roleColumn";
            roleColumn.ReadOnly = true;
            roleColumn.Width = 90;
            //
            // telephoneColumn
            //
            telephoneColumn.HeaderText = "Telephone";
            telephoneColumn.Name = "telephoneColumn";
            telephoneColumn.ReadOnly = true;
            telephoneColumn.Width = 130;
            //
            // emailColumn
            //
            emailColumn.HeaderText = "Email";
            emailColumn.Name = "emailColumn";
            emailColumn.ReadOnly = true;
            emailColumn.Width = 220;
            //
            // detailsColumn
            //
            detailsColumn.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            detailsColumn.HeaderText = "Details";
            detailsColumn.Name = "detailsColumn";
            detailsColumn.ReadOnly = true;
            //
            // appStatusStrip
            //
            appStatusStrip.Items.AddRange(new ToolStripItem[] { statusLabel });
            appStatusStrip.Location = new Point(0, 578);
            appStatusStrip.Name = "appStatusStrip";
            appStatusStrip.Size = new Size(1000, 22);
            appStatusStrip.TabIndex = 3;
            //
            // statusLabel
            //
            statusLabel.Name = "statusLabel";
            statusLabel.Text = "Ready";
            //
            // MainForm
            //
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1000, 600);
            Controls.Add(peopleDataGridView);
            Controls.Add(toolBarPanel);
            Controls.Add(appStatusStrip);
            Controls.Add(appMenuStrip);
            MainMenuStrip = appMenuStrip;
            MinimumSize = new Size(800, 400);
            Name = "MainForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Festival Operations System";
            Load += MainForm_Load;
            appMenuStrip.ResumeLayout(false);
            appMenuStrip.PerformLayout();
            toolBarPanel.ResumeLayout(false);
            toolBarPanel.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)personIdNumericUpDown).EndInit();
            ((System.ComponentModel.ISupportInitialize)peopleDataGridView).EndInit();
            appStatusStrip.ResumeLayout(false);
            appStatusStrip.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private MenuStrip appMenuStrip;
        private ToolStripMenuItem fileMenuItem;
        private ToolStripMenuItem exitMenuItem;
        private ToolStripMenuItem recordsMenuItem;
        private ToolStripMenuItem addMenuItem;
        private ToolStripMenuItem editMenuItem;
        private ToolStripMenuItem deleteMenuItem;
        private ToolStripMenuItem viewMenuItem;
        private ToolStripMenuItem allRecordsMenuItem;
        private ToolStripMenuItem performersMenuItem;
        private ToolStripMenuItem crewMenuItem;
        private ToolStripMenuItem vendorsMenuItem;
        private ToolStripSeparator viewMenuSeparator;
        private ToolStripMenuItem deletedRecordsMenuItem;
        private Panel toolBarPanel;
        private Label roleLabel;
        private ComboBox roleComboBox;
        private Label personIdLabel;
        private NumericUpDown personIdNumericUpDown;
        private Button editButton;
        private Button deleteButton;
        private Button addButton;
        private Label searchLabel;
        private TextBox searchTextBox;
        private Button searchButton;
        private Button clearSearchButton;
        private ToolStripMenuItem exportCsvMenuItem;
        private ToolStripSeparator fileMenuSeparator;
        private ToolStripMenuItem toolsMenuItem;
        private ToolStripMenuItem searchMenuItem;
        private ToolStripMenuItem costReportMenuItem;
        private DataGridView peopleDataGridView;
        private DataGridViewTextBoxColumn idColumn;
        private DataGridViewTextBoxColumn nameColumn;
        private DataGridViewTextBoxColumn roleColumn;
        private DataGridViewTextBoxColumn telephoneColumn;
        private DataGridViewTextBoxColumn emailColumn;
        private DataGridViewTextBoxColumn detailsColumn;
        private StatusStrip appStatusStrip;
        private ToolStripStatusLabel statusLabel;
    }
}
