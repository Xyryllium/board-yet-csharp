namespace BoardYet.Domain.Column.Exceptions;

public class ColumnNotCreatedException: Exception
{
    public ColumnNotCreatedException()
        : base("Column not created") {}

    public static ColumnNotCreatedException()
        => new();
}