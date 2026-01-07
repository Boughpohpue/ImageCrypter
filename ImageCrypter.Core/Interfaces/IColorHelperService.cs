using ImageCrypter.Core.Models;
using System.Drawing;

namespace ImageCrypter.Core.Interfaces
{
    public interface IColorHelperService
    {
        Color EncodeNumberToColor(Color c, int number, int approx = 9);
        int DecodeNumberFromColor(Color c);
        Color GenerateRandomColor(int number);
        ColorChannelConfig GetChannelConfig(Color c, int number);
        ColorChannelConfig GetChannelConfig(int r, int g, int b, int number);
    }
}
