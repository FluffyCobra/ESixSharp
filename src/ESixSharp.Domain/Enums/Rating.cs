namespace ESixSharp.Domain.Enums;

public enum Rating
{
    Safe,
    Questionable,
    Explicit
}

public static class RatingExtensions
{
    public static string ToApiValue(this Rating rating) => rating switch
    {
        Rating.Safe => "s",
        Rating.Questionable => "q",
        Rating.Explicit => "e",
        _ => throw new ArgumentOutOfRangeException(nameof(rating))
    };

    public static Rating FromApiValue(string value) => value switch
    {
        "s" => Rating.Safe,
        "q" => Rating.Questionable,
        "e" => Rating.Explicit,
        _ => throw new ArgumentOutOfRangeException(nameof(value))
    };
}
