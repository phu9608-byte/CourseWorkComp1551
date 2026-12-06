using FestivalOperationSystem.Models;

namespace FestivalOperationSystem.Services
{
    /// <summary>
    /// Figures for the cost report (extension feature: report), filled in by PersonService.GetCostReport.
    /// It only holds numbers; the cost report window decides how to show them.
    /// </summary>
    public class CostReport
    {
        /// <summary>Number of active people in each role.</summary>
        public Dictionary<PersonRole, int> PeopleByRole { get; } = new Dictionary<PersonRole, int>();

        /// <summary>
        /// Estimated cost of each role: performer fees, one week of crew pay, and 0 for vendors
        /// (vendors pay the festival for their stall, so they cost nothing).
        /// </summary>
        public Dictionary<PersonRole, decimal> CostByRole { get; } = new Dictionary<PersonRole, decimal>();

        /// <summary>Number of performers for each genre, sorted by genre name.</summary>
        public SortedDictionary<string, int> PerformersByGenre { get; } = new SortedDictionary<string, int>();

        /// <summary>Number of vendors for each product category, sorted by category name.</summary>
        public SortedDictionary<string, int> VendorsByCategory { get; } = new SortedDictionary<string, int>();

        /// <summary>Total estimated cost of every active person.</summary>
        public decimal TotalCost => CostByRole.Values.Sum();
    }
}
