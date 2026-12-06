using System.Globalization;

namespace FestivalOperationSystem.Models
{
    /// <summary>
    /// An artist or DJ who plays at the festival.
    /// Adds a fee and a list of music genres to the shared Person fields (inheritance).
    /// </summary>
    public class Performer : Person
    {
        /// <summary>Longest genre name the Genres.GenreName column can hold.</summary>
        public const int MaxGenreLength = 50;

        /// <summary>Creates a performer; every value is checked before it is stored.</summary>
        public Performer(string name, string telephone, string email, decimal fee, IEnumerable<string> genres)
            : base(name, telephone, email)
        {
            Fee = CheckFee(fee);
            SetGenres(genres);
        }

        /// <inheritdoc />
        public override PersonRole Role => PersonRole.Performer;

        /// <summary>Fee paid to the performer for the festival. Cannot be negative.</summary>
        public decimal Fee { get; private set; }

        /// <summary>
        /// Music genres of the performer. Read-only from outside the class;
        /// use <see cref="SetGenres"/> to replace them.
        /// </summary>
        public IReadOnlyList<string> Genres { get; private set; } = Array.Empty<string>();

        /// <summary>Replaces the genre list after trimming and checking each name.</summary>
        public void SetGenres(IEnumerable<string> genres)
        {
            // The exact number of genres (two) is a business rule, so PersonService checks it, not the Model.
            // AsReadOnly stops outside code from casting the list back and adding genres to it.
            Genres = CleanNames(genres, "Genre", MaxGenreLength).AsReadOnly();
        }

        /// <inheritdoc />
        public override string GetRoleDetails()
        {
            return $"Fee {Fee.ToString("N2", CultureInfo.CurrentCulture)} | Genres: {string.Join(", ", Genres)}";
        }

        /// <summary>A fee of 0 is allowed (for example an unpaid charity act); a negative fee is not.</summary>
        private static decimal CheckFee(decimal fee)
        {
            if (fee < 0)
            {
                throw new ArgumentException("Fee cannot be negative.");
            }
            return fee;
        }

        /// <summary>A performer costs their fee.</summary>
        public override decimal EstimateCost()
        {
            // The fee is a one-off payment, so it is the whole cost of the performer.
            return Fee;
        }
    }
}
