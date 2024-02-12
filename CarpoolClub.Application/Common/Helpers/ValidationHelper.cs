namespace CarpoolClub.Application.Common.Helpers;
public static class ValidationHelper
{
    public static bool BeCharactersOnly(string value)
    {
        if (value.HasTrailingSpace()) return false;
        return value.IsLetterOrWhiteSpace();
    }
    public static bool BeLettersAndDigitsOnly(string value)
    {
        if (value.HasTrailingSpace())
            return false;
        if (!value.ContainsLetter())
            return false;
        return value.IsLetterOrDigit();
    }

    public static bool BeValidGuid(Guid value)
    {
        if (value == Guid.Empty) return false;
        return Guid.TryParse(value.ToString(), out var guid);
    }

    public static bool BeValidPhoneNumber(string value)
    {
        return Regex.IsMatch(value, @"^(?:\+\d{1,8}|\d{1,8})(?:-?\d+)*$");
    }

    public static bool BeValidEmailAddress(string value)
    {
        var emailPattern = @"^[\w!#$%&'*+\-/=?\^_`{|}~]+(\.[\w!#$%&'*+\-/=?\^_`{|}~]+)*" + "@" + @"((([\-\w]+\.)+[a-zA-Z]{2,4})|(([0-9]{1,3}\.){3}[0-9]{1,3}))\z";
        return Regex.IsMatch(value, emailPattern);
    }

    public static bool BeNullableValidGuid(Guid? value)
    {
        if (value == null) return true;
        if (value == Guid.Empty) return false;
        return Guid.TryParse(value.ToString(), out var guid);
    }

    public static bool TrailingSpace(string value)
    {
        return !value.HasTrailingSpace();
    }
}
