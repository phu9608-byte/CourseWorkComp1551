namespace FestivalOperationSystem.Models
{
    /// <summary>
    /// A food or merchandise stall at the festival.
    /// Adds a stall name and product categories to the shared Person fields (inheritance).
    /// The shared Name field holds the contact person's name.
    /// </summary>
    public class Vendor : Person
    {
        /// <summary>Longest category name the Categories.CategoryName column can hold.</summary>
        public const int MaxCategoryLength = 50;

        // Vendor does not override EstimateCost: stalls pay the festival, so the base value 0 is used.

        /// <summary>Creates a vendor; every value is checked before it is stored.</summary>
        public Vendor(string name, string telephone, string email, string stallName, IEnumerable<string> categories)
            : base(name, telephone, email)
        {
            // Same 100-character limit as Name, because the StallName column has the same size.
            StallName = RequireText(stallName, "Stall name", MaxNameLength);
            SetCategories(categories);
        }

        /// <inheritdoc />
        public override PersonRole Role => PersonRole.Vendor;

        /// <summary>Name of the stall. Required, at most 100 characters.</summary>
        public string StallName { get; private set; }

        /// <summary>
        /// Product categories sold at the stall. Read-only from outside the class;
        /// use <see cref="SetCategories"/> to replace them.
        /// </summary>
        public IReadOnlyList<string> Categories { get; private set; } = Array.Empty<string>();

        /// <summary>Replaces the category list after trimming and checking each name.</summary>
        public void SetCategories(IEnumerable<string> categories)
        {
            // The exact number of categories (three) is a business rule checked in PersonService.
            // AsReadOnly stops outside code from casting the list back and adding categories to it.
            Categories = CleanNames(categories, "Category", MaxCategoryLength).AsReadOnly();
        }

        /// <inheritdoc />
        public override string GetRoleDetails()
        {
            return $"Stall: {StallName} | Categories: {string.Join(", ", Categories)}";
        }
    }
}
