using FestivalOperationSystem.Models;
using FestivalOperationSystem.Repositories;
using FestivalOperationSystem.Services;

namespace FestivalOperationSystem.Controllers
{
    /// <summary>
    /// Controller in MVC. Each public method handles one user action from a form:
    /// it builds Model objects from the form's input, calls the service,
    /// and turns any error into an <see cref="OperationResult"/> with a readable message.
    /// It contains no SQL and no Windows Forms code, so the forms stay thin.
    /// </summary>
    public class PersonController
    {
        // The controller only knows the service interface; it never talks to the repository directly.
        private readonly IPersonService _service;

        /// <summary>Creates the controller on top of the business layer.</summary>
        public PersonController(IPersonService service)
        {
            _service = service;
        }

        /// <summary>Active people for the main list; role = null means all roles.</summary>
        public OperationResult<List<Person>> GetPeople(PersonRole? role)
        {
            // Forms never catch exceptions: Run turns every expected error into a failed result.
            return Run(() => _service.GetPeople(role));
        }

        /// <summary>
        /// The list for the main window: the chosen role (null = all roles) and, when the search box
        /// is not empty, only people whose name or email contains the search text.
        /// </summary>
        public OperationResult<List<Person>> FindPeople(PersonRole? role, string searchText)
        {
            // One method for both cases keeps the form simple: it always calls FindPeople.
            return Run(() => _service.SearchPeople(searchText, role));
        }

        /// <summary>Totals and counts for the cost report window.</summary>
        public OperationResult<CostReport> GetCostReport()
        {
            return Run(() => _service.GetCostReport());
        }

        /// <summary>
        /// Saves the list the user is looking at (same role filter and search text) to a CSV file.
        /// The form only chooses the file path; building and writing the file happens below the View.
        /// </summary>
        public OperationResult ExportToCsv(string filePath, PersonRole? role, string searchText)
        {
            return Run(() =>
            {
                List<Person> people = _service.SearchPeople(searchText, role);
                CsvExporter.WriteFile(filePath, people);
                return $"{people.Count} record(s) exported to {Path.GetFileName(filePath)}.";
            });
        }

        /// <summary>Looks up an active person, used before editing or deleting by PersonID.</summary>
        public OperationResult<Person> GetPerson(int personId)
        {
            // Used by Delete so the confirmation question can show the person's name and role.
            return Run(() => _service.GetPerson(personId));
        }

        /// <summary>
        /// Looks up an active person and returns their values as a <see cref="PersonInput"/>,
        /// ready to fill the edit form. Doing the conversion here keeps type checks out of the form.
        /// </summary>
        public OperationResult<PersonInput> GetPersonInput(int personId)
        {
            // The edit form needs plain values, not a Person object, so the conversion happens here.
            return Run(() => ToInput(_service.GetPerson(personId)));
        }

        /// <summary>Adds a new person from the form input and returns the new ID.</summary>
        public OperationResult<int> AddPerson(PersonInput input)
        {
            // BuildPerson runs inside Run, so an invalid value (ArgumentException) is reported, not thrown.
            // On success the message is replaced with one that tells the user the new PersonID.
            OperationResult<int> result = Run(() => _service.AddPerson(BuildPerson(input)));
            return result.Success
                ? OperationResult<int>.Ok(result.Value, $"Record added with PersonID {result.Value}.")
                : result;
        }

        /// <summary>Saves changes to an existing person from the form input.</summary>
        public OperationResult UpdatePerson(int personId, PersonInput input)
        {
            return Run(() =>
            {
                // The ID is not part of PersonInput, so it is set on the new object before saving.
                Person person = BuildPerson(input);
                person.SetPersonId(personId);
                // The service rejects a changed role, a taken email or a wrong number of genres or categories.
                _service.UpdatePerson(person);
                // The returned text becomes the success message shown by the form.
                return $"Record #{personId} updated.";
            });
        }

        /// <summary>Soft deletes a person (the record moves to the deleted records list).</summary>
        public OperationResult DeletePerson(int personId)
        {
            return Run(() =>
            {
                // Soft delete: the row stays in the database with IsDeleted = 1 and can be restored.
                _service.DeletePerson(personId);
                return $"Record #{personId} deleted. It can be restored from View > Deleted records.";
            });
        }

        /// <summary>Soft-deleted people for the deleted records window.</summary>
        public OperationResult<List<Person>> GetDeletedPeople()
        {
            // Deleted people come from the People table, because the ActivePeople view hides them.
            return Run(() => _service.GetDeletedPeople());
        }

        /// <summary>Brings a soft-deleted person back to the main list.</summary>
        public OperationResult RestorePerson(int personId)
        {
            return Run(() =>
            {
                // The service checks that the record really is in the deleted list.
                _service.RestorePerson(personId);
                return $"Record #{personId} restored.";
            });
        }

        /// <summary>Genre names for the drop-down lists on the add / edit form.</summary>
        public OperationResult<List<string>> GetGenres()
        {
            // If the genres cannot be loaded, the form shows the message and the lists stay empty.
            return Run(() => _service.GetGenres());
        }

        /// <summary>
        /// Checks an email as soon as the user leaves the Email box, so a duplicate is reported early.
        /// Pass excludePersonId = 0 when adding, or the person's own ID when editing.
        /// </summary>
        public OperationResult CheckEmail(string email, int excludePersonId)
        {
            return Run(() =>
            {
                // An empty message on success lets the form simply clear the error icon.
                _service.CheckEmailAvailable(email, excludePersonId);
                return string.Empty;
            });
        }

        /// <summary>
        /// Creates the right Person subclass from the form input.
        /// The constructors and properties check every value (encapsulation),
        /// so invalid input becomes an ArgumentException here.
        /// </summary>
        private static Person BuildPerson(PersonInput input)
        {
            // Building objects from raw input has to choose a subclass, so a switch on the role is used here.
            // Display code elsewhere relies on polymorphism (GetRoleDetails) instead of switches.
            return input.Role switch
            {
                PersonRole.Performer => new Performer(input.Name, input.Telephone, input.Email,
                    input.Fee, input.Genres),
                PersonRole.Crew => new Crew(input.Name, input.Telephone, input.Email,
                    input.HourlyRate, input.EmploymentType, input.WeeklyHours),
                _ => new Vendor(input.Name, input.Telephone, input.Email,
                    input.StallName, input.Categories)
            };
        }

        /// <summary>The reverse of <see cref="BuildPerson"/>: copies a person's values into a PersonInput.</summary>
        private static PersonInput ToInput(Person person)
        {
            // Shared fields first; the switch below copies the role-specific ones.
            PersonInput input = new PersonInput
            {
                Role = person.Role,
                Name = person.Name,
                Telephone = person.Telephone,
                Email = person.Email
            };
            // Only the fields of the person's own role are copied; the others keep their default values.
            switch (person)
            {
                case Performer performer:
                    input.Fee = performer.Fee;
                    input.Genres = performer.Genres.ToList();
                    break;
                case Crew crew:
                    input.HourlyRate = crew.HourlyRate;
                    input.EmploymentType = crew.EmploymentType;
                    input.WeeklyHours = crew.WeeklyHours;
                    break;
                case Vendor vendor:
                    input.StallName = vendor.StallName;
                    input.Categories = vendor.Categories.ToList();
                    break;
            }
            // The edit form receives this object and fills its boxes from it.
            return input;
        }

        /// <summary>
        /// Runs an action and converts the expected exceptions into a failed result,
        /// so the forms only ever deal with <see cref="OperationResult"/>.
        /// </summary>
        private static OperationResult<T> Run<T>(Func<T> action)
        {
            try
            {
                // Any other exception type would be a programming error; it is left to the global handler in Program.
                T value = action();
                // When the action returns a message (string), use it as the success message.
                return OperationResult<T>.Ok(value, value as string ?? string.Empty);
            }
            catch (ArgumentException ex)        // invalid value rejected by a Model class
            {
                return OperationResult<T>.Fail(ex.Message);
            }
            catch (BusinessRuleException ex)    // business rule broken, e.g. duplicate email
            {
                return OperationResult<T>.Fail(ex.Message);
            }
            catch (NotFoundException ex)        // PersonID does not exist or is in the wrong state
            {
                return OperationResult<T>.Fail(ex.Message);
            }
            catch (DataAccessException ex)      // database unreachable or command rejected
            {
                return OperationResult<T>.Fail(ex.Message);
            }
            catch (IOException ex)              // CSV file could not be written, e.g. it is open in Excel
            {
                return OperationResult<T>.Fail("The file could not be saved. " + ex.Message);
            }
            catch (UnauthorizedAccessException ex) // no permission to write to the chosen folder
            {
                return OperationResult<T>.Fail("The file could not be saved. " + ex.Message);
            }
        }
    }
}
