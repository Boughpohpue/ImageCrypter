namespace ImageCrypter.Core.Models.Extensions
{
    public static class ColorChannelConfigExtensions
    {
        public static int GetAlphaValue(this ColorChannelConfig config)
        {
            return (int)config;
        }
    }
}
