namespace MyBookShelf.WebUI.Validation;

/// <summary>
/// Helpers for ISBN-10 and ISBN-13: normalizing user input and checking the check digit.
/// </summary>
public static class Isbn
{
    /// <summary>
    /// Removes hyphens and spaces and upper-cases the value, so "978-83-287-2294-1" becomes "9788328722941".
    /// </summary>
    public static string Normalize(string? value)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            return string.Empty;
        }

        return value.Replace("-", string.Empty).Replace(" ", string.Empty).Trim().ToUpperInvariant();
    }

    /// <summary>
    /// An empty value is valid: not every book has an ISBN.
    /// Any other value must be an ISBN-10 or ISBN-13 with a correct check digit.
    /// </summary>
    public static bool IsValid(string? value)
    {
        var isbn = Normalize(value);
        if (isbn.Length == 0)
        {
            return true;
        }

        return isbn.Length switch
        {
            10 => IsValidIsbn10(isbn),
            13 => IsValidIsbn13(isbn),
            _ => false
        };
    }

    private static bool IsValidIsbn10(string isbn)
    {
        var sum = 0;
        for (var i = 0; i < 10; i++)
        {
            var c = isbn[i];
            int digit;
            if (c == 'X' && i == 9)
            {
                digit = 10;
            }
            else if (c is >= '0' and <= '9')
            {
                digit = c - '0';
            }
            else
            {
                return false;
            }

            sum += digit * (10 - i);
        }

        return sum % 11 == 0;
    }

    private static bool IsValidIsbn13(string isbn)
    {
        var sum = 0;
        for (var i = 0; i < 13; i++)
        {
            var c = isbn[i];
            if (c is < '0' or > '9')
            {
                return false;
            }

            var digit = c - '0';
            sum += i % 2 == 0 ? digit : digit * 3;
        }

        return sum % 10 == 0;
    }
}
