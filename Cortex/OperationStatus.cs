namespace FileManagerApp.Models
{
    public enum OperationStatus
    {
        Success,
        AlreadyExists,
        NotFound,
        InvalidPath,
        AccessDenied,
        DirectoryNotEmpty,
        Cancelled,
        IOError,
        UnexpectedError
    }
}