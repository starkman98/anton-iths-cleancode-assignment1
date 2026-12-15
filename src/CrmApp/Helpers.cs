using CrmApp.Models;
using System.ComponentModel.DataAnnotations;

namespace CrmApp;

public static class Helpers
{
    public static bool IsValidEmail(string email)
    {
        if (string.IsNullOrWhiteSpace(email))
            return false;

        var validator = new EmailAddressAttribute();

        return validator.IsValid(email);
    }
}
