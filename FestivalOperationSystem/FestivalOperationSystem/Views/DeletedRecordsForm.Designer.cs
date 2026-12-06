namespace FestivalOperationSystem.Views
{
    partial class DeletedRecordsForm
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
            deletedDataGridView = new DataGridView();
            idColumn = new DataGridViewTextBoxColumn();
            nameColumn = new DataGridViewTextBoxColumn();
            roleColumn = new DataGridViewTextBoxColumn();
            emailColumn = new DataGridViewTextBoxColumn();
            deletedAtColumn = new DataGridViewTextBoxColumn();
            bottomPanel = new Panel();
            summaryLabel = new Label();
            restoreButton = new Button();
            closeButton = new Button();
            ((System.ComponentModel.ISupportInitialize)deletedDataGridView).BeginInit();
            bottomPanel.SuspendLayout();
            SuspendLayout();
            //
            // deletedDataGridView
            //
            deletedDataGridView.AllowUserToAddRows = false;
            deletedDataGridView.AllowUserToDeleteRows = false;
            deletedDataGridView.AllowUserToResizeRows = false;
            deletedDataGridView.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            deletedDataGridView.Columns.AddRange(new DataGridViewColumn[] { idColumn, nameColumn, roleColumn, emailColumn, deletedAtColumn });
            deletedDataGridView.Dock = DockStyle.Fill;
            deletedDataGridView.Location = new Point(0, 0);
            deletedDataGridView.MultiSelect = false;
            deletedDataGridView.Name = "deletedDataGridView";
            deletedDataGridView.ReadOnly = true;
            deletedDataGridView.RowHeadersVisible = false;
            deletedDataGridView.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            deletedDataGridView.Size = new Size(760, 350);
            deletedDataGridView.TabIndex = 0;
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
            // emailColumn
            //
            emailColumn.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            emailColumn.HeaderText = "Email";
            emailColumn.Name = "emailColumn";
            emailColumn.ReadOnly = true;
            //
            // deletedAtColumn
            //
            deletedAtColumn.HeaderText = "Deleted at";
            deletedAtColumn.Name = "deletedAtColumn";
            deletedAtColumn.ReadOnly = true;
            deletedAtColumn.Width = 130;
            //
            // bottomPanel
            //
            bottomPanel.Controls.Add(summaryLabel);
            bottomPanel.Controls.Add(restoreButton);
            bottomPanel.Controls.Add(closeButton);
            bottomPanel.Dock = DockStyle.Bottom;
            bottomPanel.Location = new Point(0, 350);
            bottomPanel.Name = "bottomPanel";
            bottomPanel.Size = new Size(760, 50);
            bottomPanel.TabIndex = 1;
            //
            // summaryLabel
            //
            summaryLabel.AutoSize = true;
            summaryLabel.Location = new Point(12, 18);
            summaryLabel.Name = "summaryLabel";
            summaryLabel.Size = new Size(0, 15);
            summaryLabel.TabIndex = 0;
            //
            // restoreButton
            //
            restoreButton.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            restoreButton.Location = new Point(562, 11);
            restoreButton.Name = "restoreButton";
            restoreButton.Size = new Size(90, 28);
            restoreButton.TabIndex = 1;
            restoreButton.Text = "&Restore";
            restoreButton.UseVisualStyleBackColor = true;
            restoreButton.Click += RestoreButton_Click;
            //
            // closeButton
            //
            closeButton.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            closeButton.DialogResult = DialogResult.Cancel;
            closeButton.Location = new Point(658, 11);
            closeButton.Name = "closeButton";
            closeButton.Size = new Size(90, 28);
            closeButton.TabIndex = 2;
            closeButton.Text = "&Close";
            closeButton.UseVisualStyleBackColor = true;
            closeButton.Click += CloseButton_Click;
            //
            // DeletedRecordsForm
            //
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            CancelButton = closeButton;
            ClientSize = new Size(760, 400);
            Controls.Add(deletedDataGridView);
            Controls.Add(bottomPanel);
            MinimizeBox = false;
            MinimumSize = new Size(600, 300);
            Name = "DeletedRecordsForm";
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.CenterParent;
            Text = "Deleted records";
            Load += DeletedRecordsForm_Load;
            ((System.ComponentModel.ISupportInitialize)deletedDataGridView).EndInit();
            bottomPanel.ResumeLayout(false);
            bottomPanel.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private DataGridView deletedDataGridView;
        private DataGridViewTextBoxColumn idColumn;
        private DataGridViewTextBoxColumn nameColumn;
        private DataGridViewTextBoxColumn roleColumn;
        private DataGridViewTextBoxColumn emailColumn;
        private DataGridViewTextBoxColumn deletedAtColumn;
        private Panel bottomPanel;
        private Label summaryLabel;
        private Button restoreButton;
        private Button closeButton;
    }
}
