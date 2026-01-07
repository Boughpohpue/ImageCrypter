using System.Drawing;

namespace ImageCrypter.Core.Interfaces
{
    public interface IImageEncodingService
    {
        byte[] EncodeTextToImage(string text, string password = "", byte[] imageData = null);
        byte[] EncodeTextToImage(string text, string password = "", int imageWidth = 0, int imageHeight = 0);
        string DecodeTextFromImage(byte[] imageData, string password = "");
        byte[] EncodeNumbersToImage(List<int> textNumbers, byte[] imageData);
        byte[] EncodeNumbersToRandomImage(List<int> textNumbers, Size imageSize);
        List<int> DecodeNumbersFromImage(byte[] imageData);
    }
}
