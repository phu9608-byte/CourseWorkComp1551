namespace FestivalOperationSystem.Views
{
    partial class CostReportForm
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
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            roleCostLabel = new Label();
            roleCostDataGridView = new DataGridView();
            costRoleColumn = new DataGridViewTextBoxColumn();
            costPeopleColumn = new DataGridViewTextBoxColumn();
            costAmountColumn = new DataGridViewTextBoxColumn();
            totalCostLabel = new Label();
            costNoteLabel = new Label();
            genreLabel = new Label();
            genreDataGridView = new DataGridView();
            genreNameColumn = new DataGridViewTextBoxColumn();
            genreCountColumn = new DataGridViewTextBoxColumn();
            categoryLabel = new Label();
            categoryDataGridView = new DataGridView();
            categoryNameColumn = new DataGridViewTextBoxColumn();
            categoryCountColumn = new DataGridViewTextBoxColumn();
            closeButton = new Button();
            ((System.ComponentModel.ISupportInitialize)roleCostDataGridView).BeginInit();
            ((System.ComponentModel.ISupportInitialize)genreDataGridView).BeginInit();
            ((System.ComponentModel.ISupportInitialize)categoryDataGridView).BeginInit();
            SuspendLayout();
            // 
            // roleCostLabel
            // 
            roleCostLabel.AutoSize = true;
            roleCostLabel.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            roleCostLabel.Location = new Point(14, 16);
            roleCostLabel.Name = "roleCostLabel";
            roleCostLabel.Size = new Size(92, 20);
            roleCostLabel.TabIndex = 0;
            roleCostLabel.Text = "Cost by role";
            // 
            // roleCostDataGridView
            // 
            roleCostDataGridView.AllowUserToAddRows = false;
            roleCostDataGridView.AllowUserToDeleteRows = false;
            roleCostDataGridView.AllowUserToResizeRows = false;
            roleCostDataGridView.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            roleCostDataGridView.Columns.AddRange(new DataGridViewColumn[] { costRoleColumn, costPeopleColumn, costAmountColumn });
            roleCostDataGridView.Location = new Point(14, 43);
            roleCostDataGridView.Margin = new Padding(3, 4, 3, 4);
            roleCostDataGridView.Name = "roleCostDataGridView";
            roleCostDataGridView.ReadOnly = true;
            roleCostDataGridView.RowHeadersVisible = false;
            roleCostDataGridView.RowHeadersWidth = 51;
            roleCostDataGridView.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            roleCostDataGridView.Size = new Size(613, 147);
            roleCostDataGridView.TabIndex = 1;
            // 
            // costRoleColumn
            // 
            costRoleColumn.HeaderText = "Role";
            costRoleColumn.MinimumWidth = 6;
            costRoleColumn.Name = "costRoleColumn";
            costRoleColumn.ReadOnly = true;
            costRoleColumn.Width = 140;
            // 
            // costPeopleColumn
            // 
            costPeopleColumn.HeaderText = "People";
            costPeopleColumn.MinimumWidth = 6;
            costPeopleColumn.Name = "costPeopleColumn";
            costPeopleColumn.ReadOnly = true;
            costPeopleColumn.Width = 90;
            // 
            // costAmountColumn
            // 
            costAmountColumn.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleRight;
            costAmountColumn.DefaultCellStyle = dataGridViewCellStyle1;
            costAmountColumn.HeaderText = "Estimated cost";
            costAmountColumn.MinimumWidth = 6;
            costAmountColumn.Name = "costAmountColumn";
            costAmountColumn.ReadOnly = true;
            // 
            // totalCostLabel
            // 
            totalCostLabel.AutoSize = true;
            totalCostLabel.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            totalCostLabel.Location = new Point(14, 200);
            totalCostLabel.Name = "totalCostLabel";
            totalCostLabel.Size = new Size(176, 23);
            totalCostLabel.TabIndex = 2;
            totalCostLabel.Text = "Total estimated cost:";
            // 
            // costNoteLabel
            // 
            costNoteLabel.ForeColor = SystemColors.GrayText;
            costNoteLabel.Location = new Point(14, 232);
            costNoteLabel.Name = "costNoteLabel";
            costNoteLabel.Size = new Size(613, 43);
            costNoteLabel.TabIndex = 3;
            costNoteLabel.Text = "Performer = fee. Crew = hourly rate x weekly hours (one week). Vendors pay the festival for their stall, so they cost 0. Deleted records are not included.";
            // 
            // genreLabel
            // 
            genreLabel.AutoSize = true;
            genreLabel.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            genreLabel.Location = new Point(14, 285);
            genreLabel.Name = "genreLabel";
            genreLabel.Size = new Size(153, 20);
            genreLabel.TabIndex = 4;
            genreLabel.Text = "Performers by genre";
            // 
            // genreDataGridView
            // 
            genreDataGridView.AllowUserToAddRows = false;
            genreDataGridView.AllowUserToDeleteRows = false;
            genreDataGridView.AllowUserToResizeRows = false;
            genreDataGridView.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            genreDataGridView.Columns.AddRange(new DataGridViewColumn[] { genreNameColumn, genreCountColumn });
            genreDataGridView.Location = new Point(14, 312);
            genreDataGridView.Margin = new Padding(3, 4, 3, 4);
            genreDataGridView.Name = "genreDataGridView";
            genreDataGridView.ReadOnly = true;
            genreDataGridView.RowHeadersVisible = false;
            genreDataGridView.RowHeadersWidth = 51;
            genreDataGridView.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            genreDataGridView.Size = new Size(299, 200);
            genreDataGridView.TabIndex = 5;
            // 
            // genreNameColumn
            // 
            genreNameColumn.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            genreNameColumn.HeaderText = "Genre";
            genreNameColumn.MinimumWidth = 6;
            genreNameColumn.Name = "genreNameColumn";
            genreNameColumn.ReadOnly = true;
            // 
            // genreCountColumn
            // 
            genreCountColumn.HeaderText = "Performers";
            genreCountColumn.MinimumWidth = 6;
            genreCountColumn.Name = "genreCountColumn";
            genreCountColumn.ReadOnly = true;
            genreCountColumn.Width = 90;
            // 
            // categoryLabel
            // 
            categoryLabel.AutoSize = true;
            categoryLabel.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            categoryLabel.Location = new Point(327, 285);
            categoryLabel.Name = "categoryLabel";
            categoryLabel.Size = new Size(153, 20);
            categoryLabel.TabIndex = 6;
            categoryLabel.Text = "Vendors by category";
            // 
            // categoryDataGridView
            // 
            categoryDataGridView.AllowUserToAddRows = false;
            categoryDataGridView.AllowUserToDeleteRows = false;
            categoryDataGridView.AllowUserToResizeRows = false;
            categoryDataGridView.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            categoryDataGridView.Columns.AddRange(new DataGridViewColumn[] { categoryNameColumn, categoryCountColumn });
            categoryDataGridView.Location = new Point(327, 312);
            categoryDataGridView.Margin = new Padding(3, 4, 3, 4);
            categoryDataGridView.Name = "categoryDataGridView";
            categoryDataGridView.ReadOnly = true;
            categoryDataGridView.RowHeadersVisible = false;
            categoryDataGridView.RowHeadersWidth = 51;
            categoryDataGridView.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            categoryDataGridView.Size = new Size(299, 200);
            categoryDataGridView.TabIndex = 7;
            // 
            // categoryNameColumn
            // 
            categoryNameColumn.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            categoryNameColumn.HeaderText = "Category";
            categoryNameColumn.MinimumWidth = 6;
            categoryNameColumn.Name = "categoryNameColumn";
            categoryNameColumn.ReadOnly = true;
            // 
            // categoryCountColumn
            // 
            categoryCountColumn.HeaderText = "Vendors";
            categoryCountColumn.MinimumWidth = 6;
            categoryCountColumn.Name = "categoryCountColumn";
            categoryCountColumn.ReadOnly = true;
            categoryCountColumn.Width = 90;
            // 
            // closeButton
            // 
            closeButton.DialogResult = DialogResult.Cancel;
            closeButton.Location = new Point(523, 528);
            closeButton.Margin = new Padding(3, 4, 3, 4);
            closeButton.Name = "closeButton";
            closeButton.Size = new Size(103, 37);
            closeButton.TabIndex = 8;
            closeButton.Text = "&Close";
            closeButton.UseVisualStyleBackColor = true;
            closeButton.Click += CloseButton_Click;
            // 
            // CostReportForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            CancelButton = closeButton;
            ClientSize = new Size(640, 581);
            Controls.Add(roleCostLabel);
            Controls.Add(roleCostDataGridView);
            Controls.Add(totalCostLabel);
            Controls.Add(costNoteLabel);
            Controls.Add(genreLabel);
            Controls.Add(genreDataGridView);
            Controls.Add(categoryLabel);
            Controls.Add(categoryDataGridView);
            Controls.Add(closeButton);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            Margin = new Padding(3, 4, 3, 4);
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "CostReportForm";
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.CenterParent;
            Text = "Cost report";
            Load += CostReportForm_Load;
            ((System.ComponentModel.ISupportInitialize)roleCostDataGridView).EndInit();
            ((System.ComponentModel.ISupportInitialize)genreDataGridView).EndInit();
            ((System.ComponentModel.ISupportInitialize)categoryDataGridView).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label roleCostLabel;
        private DataGridView roleCostDataGridView;
        private DataGridViewTextBoxColumn costRoleColumn;
        private DataGridViewTextBoxColumn costPeopleColumn;
        private DataGridViewTextBoxColumn costAmountColumn;
        private Label totalCostLabel;
        private Label costNoteLabel;
        private Label genreLabel;
        private DataGridView genreDataGridView;
        private DataGridViewTextBoxColumn genreNameColumn;
        private DataGridViewTextBoxColumn genreCountColumn;
        private Label categoryLabel;
        private DataGridView categoryDataGridView;
        private DataGridViewTextBoxColumn categoryNameColumn;
        private DataGridViewTextBoxColumn categoryCountColumn;
        private Button closeButton;
    }
}
