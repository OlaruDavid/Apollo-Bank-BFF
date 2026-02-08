namespace Apollo.Application.Contracts.Infrastructure;

public interface IAesEncryptionService
{
    string Encrypt(string value);
    string Decrypt(string value);
}
