using System.Globalization;
using FestivalOperationSystem.Controllers;
using FestivalOperationSystem.Models;
using FestivalOperationSystem.Services;

namespace FestivalOperationSystem.Views
{
    /// <summary>
    /// Cost report window (View in MVC, extension feature: report).
    /// It only displays the figures; PersonService works them out.
    /// </summary>
    public partial class CostReportForm : Form
    {
        // Like the other forms, this window talks only to the controller.
        private readonly PersonController _controller;

        /// <summary>Creates the window; the controller comes from the main form.</summary>
        public CostReportForm(PersonController controller)
        {
            InitializeComponent();
            _controller = controller;
        }

        /// <summary>Runs when the window opens: loads the report and fills the three tables.</summary>
        private void CostReportForm_Load(object sender, EventArgs e)
        {
            OperationResult<CostReport> result = _controller.GetCostReport();
            if (!result.Success)
            {
                MessageBox.Show(this, result.Message, Text, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            CostReport report = result.Value;

            // Table 1: one row per role with the number of people and their estimated cost.
            foreach (PersonRole role in report.CostByRole.Keys)
            {
                roleCostDataGridView.Rows.Add(role, report.PeopleByRole[role], FormatMoney(report.CostByRole[role]));
            }
            totalCostLabel.Text = "Total estimated cost: " + FormatMoney(report.TotalCost);

            // Tables 2 and 3: how many performers play each genre and how many vendors sell each category.
            foreach (KeyValuePair<string, int> genre in report.PerformersByGenre)
            {
                genreDataGridView.Rows.Add(genre.Key, genre.Value);
            }
            foreach (KeyValuePair<string, int> category in report.VendorsByCategory)
            {
                categoryDataGridView.Rows.Add(category.Key, category.Value);
            }
        }

        /// <summary>Money with a thousands separator and two decimals, e.g. 8,500.00.</summary>
        private static string FormatMoney(decimal amount)
        {
            return amount.ToString("N2", CultureInfo.CurrentCulture);
        }

        /// <summary>Close button.</summary>
        private void CloseButton_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
