using FestivalOperationSystem.Models;
using Microsoft.Data.SqlClient;

namespace FestivalOperationSystem.Repositories
{
    /// <summary>
    /// SQL Server implementation of <see cref="IPersonRepository"/>.
    /// This is the only class in the application that contains SQL.
    /// Every value is passed as a parameter (never joined into the SQL text) to prevent SQL injection.
    /// </summary>
    public class SqlPersonRepository : IPersonRepository
    {
        // Columns read for every person. The role-specific columns are NULL for the other roles.
        // {0} is the source of the People rows (the ActivePeople view or the People table)
        // and {1} is where DeletedAt comes from (the view has no such column, so active reads use NULL).
        // LEFT JOIN keeps every person even though only one of the three role tables has a matching row.
        private const string SelectPeopleSql = @"
            SELECT p.PersonID, p.[Name], p.Telephone, p.Email, p.[Role], {1} AS DeletedAt,
                   pf.Fee, c.HourlyRate, c.EmploymentType, c.WeeklyHours, v.StallName
            FROM {0} p
            LEFT JOIN Performers pf ON pf.PersonID = p.PersonID
            LEFT JOIN Crew c ON c.PersonID = p.PersonID
            LEFT JOIN Vendors v ON v.PersonID = p.PersonID";

        // Active reads go through the ActivePeople view so they can never include deleted people.
        private static readonly string SelectActiveSql =
            string.Format(SelectPeopleSql, "ActivePeople", "CAST(NULL AS datetime2)");

        // The People table is read directly only when deleted people are wanted.
        private static readonly string SelectAnySql =
            string.Format(SelectPeopleSql, "People", "p.DeletedAt");

        // Connection string from DbConfig, passed in by Program.
        // A new SqlConnection is opened for each call and disposed straight after;
        // ADO.NET connection pooling reuses the real connection, so this stays fast.
        private readonly string _connectionString;

        /// <summary>Creates a repository that connects with the given connection string.</summary>
        public SqlPersonRepository(string connectionString)
        {
            _connectionString = connectionString;
        }

        /// <inheritdoc />
        public List<Person> GetAll()
        {
            // Reads every active person. Ordering by PersonID keeps the list stable,
            // so the grid always shows records in the order they were added.
            return Run(connection => LoadPeople(connection, null,
                SelectActiveSql + " ORDER BY p.PersonID"));
        }

        /// <inheritdoc />
        public List<Person> GetByRole(PersonRole role)
        {
            // Same query as GetAll with a WHERE on the role column.
            // The role is sent as the @Role parameter, never joined into the SQL text.
            return Run(connection => LoadPeople(connection, null,
                SelectActiveSql + " WHERE p.[Role] = @Role ORDER BY p.PersonID",
                new SqlParameter("@Role", role.ToString())));
        }

        /// <inheritdoc />
        public Person? GetById(int personId)
        {
            // Reads through the ActivePeople view, so a soft-deleted ID returns null
            // and the service treats it exactly like an ID that does not exist.
            return Run(connection => LoadPeople(connection, null,
                SelectActiveSql + " WHERE p.PersonID = @PersonID",
                new SqlParameter("@PersonID", personId)).FirstOrDefault());
        }

        /// <inheritdoc />
        public List<Person> GetDeleted()
        {
            // Deleted people are not in the view, so this reads the People table directly.
            // The newest deletions come first, which is what the user usually looks for.
            return Run(connection => LoadPeople(connection, null,
                SelectAnySql + " WHERE p.IsDeleted = 1 ORDER BY p.DeletedAt DESC"));
        }

        /// <inheritdoc />
        public Person? FindByEmail(string email)
        {
            // Searches the People table, not the view, on purpose: an email that belongs
            // to a deleted person must still count as taken. Surrounding spaces are trimmed.
            // The database collation is case-insensitive, so "A@x.com" matches "a@x.com".
            return Run(connection => LoadPeople(connection, null,
                SelectAnySql + " WHERE p.Email = @Email",
                new SqlParameter("@Email", email.Trim())).FirstOrDefault());
        }

        /// <inheritdoc />
        public List<Person> Search(string searchText)
        {
            // LIKE '%ann%' finds "ann" anywhere in the text, so "ann" matches "Joanna" and "anna@...".
            // The database collation is case-insensitive, so "ANN" finds the same rows.
            // Reading from ActivePeople (SelectActiveSql) keeps soft-deleted people out of the results.
            string pattern = "%" + EscapeLikeWildcards(searchText.Trim()) + "%";
            return Run(connection => LoadPeople(connection, null,
                SelectActiveSql + " WHERE p.[Name] LIKE @Pattern OR p.Email LIKE @Pattern ORDER BY p.PersonID",
                new SqlParameter("@Pattern", pattern)));
        }

        /// <summary>
        /// In a LIKE pattern, % _ and [ have special meanings. Wrapping them in [ ] makes SQL Server
        /// treat them as ordinary characters, so searching for "50%" looks for the text "50%".
        /// </summary>
        private static string EscapeLikeWildcards(string text)
        {
            // '[' must be replaced first, otherwise the brackets added below would be escaped again.
            return text.Replace("[", "[[]").Replace("%", "[%]").Replace("_", "[_]");
        }

        /// <inheritdoc />
        public List<string> GetGenres()
        {
            // Genre names for the drop-down lists on the add / edit form, in alphabetical order.
            // A simple reader loop is enough because only one column is read.
            return Run(connection =>
            {
                List<string> genres = new List<string>();
                // 'using' closes the reader as soon as it is no longer needed, even if an exception is thrown.
                using SqlDataReader reader = CreateCommand(connection, null,
                    "SELECT GenreName FROM Genres ORDER BY GenreName").ExecuteReader();
                // Read() moves to the next row and returns false after the last one.
                while (reader.Read())
                {
                    genres.Add(reader.GetString(0));
                }
                return genres;
            });
        }

        /// <inheritdoc />
        public int Add(Person person)
        {
            // Adding a person writes to two or three tables (People, the role table and a link table).
            // Running all of them in one transaction means a failure halfway leaves nothing half-saved.
            return RunInTransaction((connection, transaction) =>
            {
                // 1. Shared fields. OUTPUT returns the ID generated by IDENTITY.
                // IsDeleted is left to its DEFAULT 0, so every new record starts active.
                int newId = (int)CreateCommand(connection, transaction,
                    @"INSERT INTO People ([Name], Telephone, Email, [Role])
                      OUTPUT INSERTED.PersonID
                      VALUES (@Name, @Telephone, @Email, @Role)",
                    new SqlParameter("@Name", person.Name),
                    new SqlParameter("@Telephone", person.Telephone),
                    new SqlParameter("@Email", person.Email),
                    new SqlParameter("@Role", person.Role.ToString())).ExecuteScalar()!;
                // Copy the new ID back into the object so InsertRoleData can use it as the foreign key.
                person.SetPersonId(newId);

                // 2. Role-specific row and its link table rows.
                // Same transaction, so the role row is only kept if the People row is.
                InsertRoleData(connection, transaction, person);
                return newId;
            });
        }

        /// <inheritdoc />
        public void Update(Person person)
        {
            // "AND IsDeleted = 0" stops a deleted record from being changed by mistake.
            // Like Add, an update touches several tables, so it runs inside a transaction.
            RunInTransaction((connection, transaction) =>
            {
                CreateCommand(connection, transaction,
                    @"UPDATE People SET [Name] = @Name, Telephone = @Telephone, Email = @Email
                      WHERE PersonID = @PersonID AND IsDeleted = 0",
                    new SqlParameter("@Name", person.Name),
                    new SqlParameter("@Telephone", person.Telephone),
                    new SqlParameter("@Email", person.Email),
                    new SqlParameter("@PersonID", person.PersonId)).ExecuteNonQuery();

                // Simplest correct way to save role data: remove the old rows, then insert the new ones.
                // The role itself cannot change, so only this person's own role table is touched.
                DeleteRoleData(connection, transaction, person);
                InsertRoleData(connection, transaction, person);
                // RunInTransaction needs a return value; Update has nothing useful to return.
                return 0;
            });
        }

        /// <inheritdoc />
        public void SoftDelete(int personId)
        {
            // SYSDATETIME() takes the time from the database server, so every record uses the same clock.
            // "AND IsDeleted = 0" keeps the original deletion time if the method is called twice.
            // Only flags the row: no DELETE statement runs, so the record can be restored later.
            Run(connection => CreateCommand(connection, null,
                @"UPDATE People SET IsDeleted = 1, DeletedAt = SYSDATETIME()
                  WHERE PersonID = @PersonID AND IsDeleted = 0",
                new SqlParameter("@PersonID", personId)).ExecuteNonQuery());
        }

        /// <inheritdoc />
        public void Restore(int personId)
        {
            // Both columns are cleared together: the CK_People_DeletedAt constraint rejects
            // a row where IsDeleted and DeletedAt disagree.
            // "AND IsDeleted = 1" makes restoring an active record do nothing.
            Run(connection => CreateCommand(connection, null,
                @"UPDATE People SET IsDeleted = 0, DeletedAt = NULL
                  WHERE PersonID = @PersonID AND IsDeleted = 1",
                new SqlParameter("@PersonID", personId)).ExecuteNonQuery());
        }

        /// <summary>
        /// Runs the given SELECT and turns each row into the right Person subclass,
        /// then attaches genres and categories.
        /// </summary>
        private static List<Person> LoadPeople(SqlConnection connection, SqlTransaction? transaction,
            string sql, params SqlParameter[] parameters)
        {
            // Step 1: read the main rows. The reader is closed at the end of the using block
            // before the next queries run, because a connection allows only one open reader.
            List<Person> people = new List<Person>();
            using (SqlDataReader reader = CreateCommand(connection, transaction, sql, parameters).ExecuteReader())
            {
                // Each row is one person; ReadPerson picks the subclass from the Role column.
                while (reader.Read())
                {
                    people.Add(ReadPerson(reader));
                }
            }

            // Genres and categories are loaded separately and matched by PersonID.
            // Step 2: load all genre and category names with two queries, in alphabetical order.
            Dictionary<int, List<string>> genres = LoadNames(connection, transaction,
                @"SELECT pg.PersonID, g.GenreName FROM PerformerGenres pg
                  JOIN Genres g ON g.GenreID = pg.GenreID ORDER BY g.GenreName");
            Dictionary<int, List<string>> categories = LoadNames(connection, transaction,
                @"SELECT vc.PersonID, c.CategoryName FROM VendorCategories vc
                  JOIN Categories c ON c.CategoryID = vc.CategoryID ORDER BY c.CategoryName");

            // Step 3: attach the names. Two extra queries in total are cheaper than one query per person.
            // A person with no link rows (for example a crew member) simply keeps an empty list.
            foreach (Person person in people)
            {
                if (person is Performer performer && genres.TryGetValue(person.PersonId, out List<string>? genreNames))
                {
                    performer.SetGenres(genreNames);
                }
                else if (person is Vendor vendor && categories.TryGetValue(person.PersonId, out List<string>? categoryNames))
                {
                    vendor.SetCategories(categoryNames);
                }
            }
            // Every person now has their role data and, where relevant, their genres or categories.
            return people;
        }

        /// <summary>
        /// Builds one Person from the current row. Mapping a row to an object has to know the concrete
        /// type, so the role decides which subclass to create here.
        /// </summary>
        private static Person ReadPerson(SqlDataReader reader)
        {
            // Columns are read by name (GetOrdinal) rather than by position,
            // so the SELECT list can change order without breaking this method.
            string name = reader.GetString(reader.GetOrdinal("Name"));
            string telephone = reader.GetString(reader.GetOrdinal("Telephone"));
            string email = reader.GetString(reader.GetOrdinal("Email"));
            PersonRole role = Enum.Parse<PersonRole>(reader.GetString(reader.GetOrdinal("Role")));

            // Genres and categories start empty and are attached afterwards by LoadPeople.
            // The role column decides which constructor runs, so each row becomes the right subclass.
            Person person = role switch
            {
                PersonRole.Performer => new Performer(name, telephone, email,
                    reader.GetDecimal(reader.GetOrdinal("Fee")), new List<string>()),
                PersonRole.Crew => new Crew(name, telephone, email,
                    reader.GetDecimal(reader.GetOrdinal("HourlyRate")),
                    Enum.Parse<EmploymentType>(reader.GetString(reader.GetOrdinal("EmploymentType"))),
                    reader.GetInt32(reader.GetOrdinal("WeeklyHours"))),
                _ => new Vendor(name, telephone, email,
                    reader.GetString(reader.GetOrdinal("StallName")), new List<string>())
            };

            // The ID and the deletion state come from the database, not from user input,
            // so they are set after construction instead of being constructor arguments.
            person.SetPersonId(reader.GetInt32(reader.GetOrdinal("PersonID")));
            // Active reads return NULL here (the view has no DeletedAt column), so active people stay active.
            int deletedAtColumn = reader.GetOrdinal("DeletedAt");
            person.SetDeletionState(reader.IsDBNull(deletedAtColumn) ? null : reader.GetDateTime(deletedAtColumn));
            // Genres and categories are still empty at this point; LoadPeople fills them in.
            return person;
        }

        /// <summary>Reads (PersonID, name) pairs into a lookup of names per person.</summary>
        private static Dictionary<int, List<string>> LoadNames(SqlConnection connection, SqlTransaction? transaction, string sql)
        {
            // Key = PersonID, value = that person's names in the order the query returned them.
            Dictionary<int, List<string>> namesByPerson = new Dictionary<int, List<string>>();
            using (SqlDataReader reader = CreateCommand(connection, transaction, sql).ExecuteReader())
            {
                // Column 0 is the PersonID and column 1 is the genre or category name.
                while (reader.Read())
                {
                    int personId = reader.GetInt32(0);
                    // Rows arrive one name at a time; the first name for a person creates their list.
                    if (!namesByPerson.ContainsKey(personId))
                    {
                        namesByPerson[personId] = new List<string>();
                    }
                    namesByPerson[personId].Add(reader.GetString(1));
                }
            }
            // People with no names are simply missing from the dictionary.
            return namesByPerson;
        }

        /// <summary>Inserts the role table row, plus genre or category links, for a person who already has an ID.</summary>
        private static void InsertRoleData(SqlConnection connection, SqlTransaction transaction, Person person)
        {
            // Writing an object into tables has to know its concrete type, so a type switch
            // is acceptable here in the data layer. Display code relies on polymorphism instead.
            SqlParameter id = new SqlParameter("@PersonID", person.PersonId);
            switch (person)
            {
                // A performer needs a Performers row plus one PerformerGenres row per genre.
                case Performer performer:
                    CreateCommand(connection, transaction,
                        "INSERT INTO Performers (PersonID, Fee) VALUES (@PersonID, @Fee)",
                        id, new SqlParameter("@Fee", performer.Fee)).ExecuteNonQuery();
                    // One link row per genre. A genre name seen for the first time is added to Genres.
                    foreach (string genre in performer.Genres)
                    {
                        int genreId = GetOrCreateId(connection, transaction, "Genres", "GenreID", "GenreName", genre);
                        CreateCommand(connection, transaction,
                            "INSERT INTO PerformerGenres (PersonID, GenreID) VALUES (@PersonID, @GenreID)",
                            new SqlParameter("@PersonID", person.PersonId),
                            new SqlParameter("@GenreID", genreId)).ExecuteNonQuery();
                    }
                    break;

                // Crew has no link table: hourly rate, contract type and hours all fit in one row.
                case Crew crew:
                    CreateCommand(connection, transaction,
                        @"INSERT INTO Crew (PersonID, HourlyRate, EmploymentType, WeeklyHours)
                          VALUES (@PersonID, @HourlyRate, @EmploymentType, @WeeklyHours)",
                        id,
                        new SqlParameter("@HourlyRate", crew.HourlyRate),
                        new SqlParameter("@EmploymentType", crew.EmploymentType.ToString()),
                        new SqlParameter("@WeeklyHours", crew.WeeklyHours)).ExecuteNonQuery();
                    break;

                // A vendor needs a Vendors row plus one VendorCategories row per category.
                case Vendor vendor:
                    CreateCommand(connection, transaction,
                        "INSERT INTO Vendors (PersonID, StallName) VALUES (@PersonID, @StallName)",
                        id, new SqlParameter("@StallName", vendor.StallName)).ExecuteNonQuery();
                    // One link row per category; a new category name is created on the fly.
                    foreach (string category in vendor.Categories)
                    {
                        int categoryId = GetOrCreateId(connection, transaction, "Categories", "CategoryID", "CategoryName", category);
                        CreateCommand(connection, transaction,
                            "INSERT INTO VendorCategories (PersonID, CategoryID) VALUES (@PersonID, @CategoryID)",
                            new SqlParameter("@PersonID", person.PersonId),
                            new SqlParameter("@CategoryID", categoryId)).ExecuteNonQuery();
                    }
                    break;
            }
        }

        /// <summary>Removes the role table row and its link rows, so <see cref="InsertRoleData"/> can write fresh ones.</summary>
        private static void DeleteRoleData(SqlConnection connection, SqlTransaction transaction, Person person)
        {
            // Link rows first, because they reference the role table row.
            string[] statements = person.Role switch
            {
                PersonRole.Performer => new[]
                {
                    "DELETE FROM PerformerGenres WHERE PersonID = @PersonID",
                    "DELETE FROM Performers WHERE PersonID = @PersonID"
                },
                PersonRole.Crew => new[] { "DELETE FROM Crew WHERE PersonID = @PersonID" },
                _ => new[]
                {
                    "DELETE FROM VendorCategories WHERE PersonID = @PersonID",
                    "DELETE FROM Vendors WHERE PersonID = @PersonID"
                }
            };
            // Every statement runs in the caller's transaction, so if the insert that follows fails
            // the rollback puts the old role data back.
            foreach (string sql in statements)
            {
                CreateCommand(connection, transaction, sql, new SqlParameter("@PersonID", person.PersonId)).ExecuteNonQuery();
            }
        }

        /// <summary>
        /// Returns the ID of a genre or category by name, creating it first if it does not exist yet.
        /// Table and column names come from this class only, never from user input.
        /// </summary>
        private static int GetOrCreateId(SqlConnection connection, SqlTransaction transaction,
            string table, string idColumn, string nameColumn, string name)
        {
            // Look the name up first. The UNIQUE constraint on the name column guarantees
            // at most one match, so ExecuteScalar returns that ID or null.
            object? existingId = CreateCommand(connection, transaction,
                $"SELECT {idColumn} FROM {table} WHERE {nameColumn} = @Name",
                new SqlParameter("@Name", name)).ExecuteScalar();
            if (existingId != null)
            {
                return (int)existingId;
            }
            // Not found: insert the name and read its new ID back with OUTPUT INSERTED.
            return (int)CreateCommand(connection, transaction,
                $"INSERT INTO {table} ({nameColumn}) OUTPUT INSERTED.{idColumn} VALUES (@Name)",
                new SqlParameter("@Name", name)).ExecuteScalar()!;
        }

        /// <summary>Creates a command with its parameters, attached to the transaction if there is one.</summary>
        private static SqlCommand CreateCommand(SqlConnection connection, SqlTransaction? transaction,
            string sql, params SqlParameter[] parameters)
        {
            // A null transaction is allowed and simply means "no transaction".
            SqlCommand command = new SqlCommand(sql, connection, transaction);
            // Parameters travel separately from the SQL text, which is what prevents SQL injection.
            command.Parameters.AddRange(parameters);
            // The caller decides whether to run it with ExecuteReader, ExecuteScalar or ExecuteNonQuery.
            return command;
        }

        /// <summary>Opens a connection, runs the work and turns SQL errors into <see cref="DataAccessException"/>.</summary>
        private T Run<T>(Func<SqlConnection, T> work)
        {
            try
            {
                // 'using' closes the connection when the work is done, even if it fails.
                using SqlConnection connection = new SqlConnection(_connectionString);
                // Opening fails if SQL Server is not running; that SqlException is caught below.
                connection.Open();
                return work(connection);
            }
            // SqlException is wrapped so the layers above never depend on SQL Server types;
            // they only need to know about DataAccessException.
            catch (SqlException ex)
            {
                throw new DataAccessException("The database could not be reached or rejected the change. " + ex.Message, ex);
            }
        }

        /// <summary>
        /// Like <see cref="Run{T}"/>, but inside a transaction: either every statement is saved or none is.
        /// Used when one change writes to several tables.
        /// </summary>
        private T RunInTransaction<T>(Func<SqlConnection, SqlTransaction, T> work)
        {
            return Run(connection =>
            {
                // Every command created inside 'work' joins this transaction through CreateCommand.
                using SqlTransaction transaction = connection.BeginTransaction();
                try
                {
                    // Run all the statements of this unit of work.
                    T result = work(connection, transaction);
                    // Reached only when every statement succeeded: make all the changes permanent at once.
                    transaction.Commit();
                    return result;
                }
                catch
                {
                    // Undo every statement of this unit of work, then rethrow so Run can wrap the error.
                    transaction.Rollback();
                    // 'throw;' (not 'throw ex;') keeps the original stack trace for debugging.
                    throw;
                }
            });
        }
    }
}
