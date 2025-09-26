namespace EmployeesApi.Exceptions;

public class EmployeeDoesNotExistException : Exception
{
    private int id { get; set; }

    public EmployeeDoesNotExistException(int id) : base($"Book with id{id} doesn't exist")
    {
        this.id = id;
    }
}