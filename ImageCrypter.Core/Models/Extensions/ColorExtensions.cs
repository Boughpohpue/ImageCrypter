using System.Drawing;

namespace ImageCrypter.Core.Models.Extensions
{
    public static class ColorExtensions
    {
        public static ColorChannelConfig GetChannelConfig(this Color c)
        {
            try
            {
                return (ColorChannelConfig)c.A;
            }
            catch
            {
                return ColorChannelConfig.None;
            }
        }
    }
}
