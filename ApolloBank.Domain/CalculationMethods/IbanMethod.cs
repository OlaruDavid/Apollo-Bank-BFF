namespace ApolloBank.Domain.CalculationMethods;

public static class IbanMethod
{
    public static string GenerateIban(int accountNumber)
    {
        const string countryCode = "RO";
        const string bankCode = "APOL";
        const string checksum = "00";

        string accountPart = accountNumber.ToString().PadLeft(16, '0');

        return $"{countryCode}{checksum}{bankCode}{accountPart}";
    }
}
