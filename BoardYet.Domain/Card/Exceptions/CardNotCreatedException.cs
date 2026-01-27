namespace BoardYet.Domain.Card.Exceptions;

public class CardNotCreatedException: Exception
{
    public CardNotCreatedException()
        : base("Card not created") {}

    public static CardNotCreatedException()
        => new();
}