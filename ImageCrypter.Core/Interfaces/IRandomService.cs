namespace ImageCrypter.Core.Interfaces
{
    public interface IRandomService
    {
        int Next(int min, int max);
        byte[] GenerateRandomBytes(int numberOfBytes);
    }
}
