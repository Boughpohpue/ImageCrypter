namespace ImageCrypter.Core.Models
{
    public class ImageEncodingServiceException : Exception
    {
        public ImageEncodingServiceException() : base()
        {
        }

        public ImageEncodingServiceException(string message) : base(message)
        {
        }

        public ImageEncodingServiceException(string message, Exception innerException) : base(message, innerException)
        {
        }
    }
}
