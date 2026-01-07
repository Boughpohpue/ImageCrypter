namespace ImageCrypter.Core.Interfaces
{
    public interface ICryptographyService
    {
        byte[] Encrypt(byte[] toEncrypt, string password);
        byte[] Encrypt(string toEncrypt, string password);
        string Decrypt(byte[] encryptedData, string password);
        string Decrypt(string encryptedString, string password);

        byte[] GetKey(string password);
    }
}
