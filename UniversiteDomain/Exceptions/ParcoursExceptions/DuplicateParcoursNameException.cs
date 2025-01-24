namespace UniversiteDomain.Exceptions.ParcoursExceptions;

[Serializable]
public class DuplicateParcoursNameException : Exception
{
    public DuplicateParcoursNameException() : base() { }
    public DuplicateParcoursNameException(string message) : base(message) { }
    public DuplicateParcoursNameException(string message, Exception inner) : base(message, inner) { }
}