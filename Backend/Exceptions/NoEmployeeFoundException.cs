namespace EmployeesApi.Exceptions;

    public class NoEmployeeFoundException : Exception
    {
        public NoEmployeeFoundException() : base("No employees found")
        {
        }
    }
