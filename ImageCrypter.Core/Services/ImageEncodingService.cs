using ImageCrypter.Core.Interfaces;
using ImageCrypter.Core.Models;
using ImageCrypter.Core.Models.Extensions;
using System.Drawing;

namespace ImageCrypter.Core.Services
{
    public class ImageEncodingService : IImageEncodingService
    {
        private readonly IRandomService _randomService;
        private readonly IColorHelperService _colorHelperService;
        private readonly ICryptographyService _cryptographyService;

        public ImageEncodingService(IRandomService randomService, IColorHelperService colorHelperService, ICryptographyService cryptographyService)
        {
            _randomService = randomService;
            _colorHelperService = colorHelperService;
            _cryptographyService = cryptographyService;
        }

        public byte[] EncodeTextToImage(string text, string password = "", byte[] imageData = null)
        {
            if (string.IsNullOrEmpty(text))
            {
                throw new ArgumentNullException(nameof(text));
            }

            var textNumbers = string.IsNullOrEmpty(password) 
                ? TextToNumbers(text)
                : TextToNumbers(text, password);

            return imageData == null 
                ? EncodeNumbersToRandomImage(textNumbers, new Size(0, 0))
                : EncodeNumbersToImage(textNumbers, imageData);
        }

        public byte[] EncodeTextToImage(string text, string password = "", int imageWidth = 0, int imageHeight = 0)
        {
            if (string.IsNullOrEmpty(text))
            {
                throw new ArgumentNullException(nameof(text));
            }

            var textNumbers = string.IsNullOrEmpty(password)
                ? TextToNumbers(text)
                : TextToNumbers(text, password);

            return EncodeNumbersToRandomImage(textNumbers, new Size(imageWidth, imageHeight));
        }

        public string DecodeTextFromImage(byte[] imageData, string password = "")
        {
            var textNumbers = DecodeNumbersFromImage(imageData);

            return string.IsNullOrEmpty(password)
                ? NumbersToText(textNumbers)
                : NumbersToText(textNumbers, password);
        }

        public byte[] EncodeNumbersToImage(List<int> textNumbers, byte[] imageData)
        {
            using (var ms = new MemoryStream(imageData))
            {
                using (var srcBmp = new Bitmap(ms))
                {
                    if (srcBmp.Width * srcBmp.Height < textNumbers.Count)
                    {
                        throw new ArgumentException($"Provided image is too small!");
                    }

                    using (var outBmp = new Bitmap(srcBmp.Width, srcBmp.Height, System.Drawing.Imaging.PixelFormat.Format32bppArgb))
                    {
                        var counter = 0;
                        for (var row = 0; row < srcBmp.Height; row++)
                        {
                            for (var col = 0; col < srcBmp.Width; col++)
                            {
                                if (counter >= textNumbers.Count)
                                {
                                    outBmp.SetPixel(col, row, srcBmp.GetPixel(col, row));
                                    continue;
                                }

                                var encoded = _colorHelperService.EncodeNumberToColor(srcBmp.GetPixel(col, row), textNumbers[counter]);
                                outBmp.SetPixel(col, row, encoded);

                                if (encoded.A < 255)
                                {
                                    counter++;
                                }
                            }
                        }

                        if (counter < textNumbers.Count)
                        {
                            throw new ImageEncodingServiceException($"Encoding text to image failed! Processed {counter}{textNumbers.Count}");
                        }

                        using (var outMs = new MemoryStream())
                        {
                            outBmp.Save(outMs, System.Drawing.Imaging.ImageFormat.Png);
                            return outMs.ToArray();
                        }
                    }
                }
            }
        }

        public byte[] EncodeNumbersToRandomImage(List<int> textNumbers, Size imageSize)
        {
            if (imageSize.Width == 0 && imageSize.Height == 0 
                || imageSize.Width * imageSize.Height < textNumbers.Count)
            {
                var junkGapSize = 5;
                imageSize = TextLengthToImageSize(textNumbers.Count, junkGapSize);
            }

            using (var outBmp = new Bitmap(imageSize.Width, imageSize.Height))
            {
                var counter = 0;
                for (var row = 0; row < imageSize.Height; row++)
                {
                    for (var col = 0; col < imageSize.Width; col++)
                    {
                        if (counter < textNumbers.Count)
                        {
                            var color = _colorHelperService.GenerateRandomColor(textNumbers[counter]);
                            outBmp.SetPixel(col, row, color);
                            counter++;
                        }
                        else
                        {
                            var textNumber = textNumbers[_randomService.Next(0, textNumbers.Count - 1)];
                            var junkColor = _colorHelperService.GenerateRandomColor(textNumbers[_randomService.Next(0, textNumbers.Count - 1)]);
                            junkColor = Color.FromArgb(ColorChannelConfig.None.GetAlphaValue(), junkColor.R, junkColor.G, junkColor.B);
                            outBmp.SetPixel(col, row, junkColor);
                        }
                    }
                }

                using (var ms = new MemoryStream())
                {
                    outBmp.Save(ms, System.Drawing.Imaging.ImageFormat.Png);
                    return ms.ToArray();
                }
            }
        }

        public List<int> DecodeNumbersFromImage(byte[] imageData)
        {
            using (var ms = new MemoryStream(imageData))
            {
                using (var bmp = new Bitmap(ms))
                {
                    var numbers = new List<int>();

                    for (var row = 0; row < bmp.Height; row++)
                    {
                        for (var col = 0; col < bmp.Width; col++)
                        {
                            var decoded = _colorHelperService.DecodeNumberFromColor(bmp.GetPixel(col, row));
                            if (decoded >= 0)
                            {
                                numbers.Add(decoded);
                            }
                        }
                    }

                    return numbers;
                }
            }
        }

        private Size TextLengthToImageSize(int length, int junkGapSize = 0)
        {
            return new Size(
                width: (int)Math.Ceiling(Math.Sqrt(length + (junkGapSize * length * 2))),
                height: (int)Math.Ceiling(Math.Sqrt(length + (junkGapSize * length))));
        }

        private List<int> TextToNumbers(string text, string password = "")
        {
            var list = new List<int>();

            if (!string.IsNullOrEmpty(password))
            {
                password = GetEncodedPassword(password);
            }

            var counter = 0;
            foreach (char c in text)
            {
                var item = string.IsNullOrEmpty(password) 
                    ? 512 - (int)c
                    : 512 - (int)c + (int)password[counter++];

                list.Add(item);

                if (!string.IsNullOrEmpty(password) && counter == password.Length)
                {
                    counter = 0;
                }
            }

            return list;
        }

        private string NumbersToText(List<int> numbers, string password = "")
        {
            var text = string.Empty;

            if (!string.IsNullOrEmpty(password))
            {
                password = GetEncodedPassword(password);
            }

            var counter = 0;
            foreach (int n in numbers)
            {
                text += string.IsNullOrEmpty(password)
                    ? (char)(Math.Abs(n - 512))
                    : (char)(Math.Abs(n - (int)password[counter++] - 512));

                if (!string.IsNullOrEmpty(password) && counter == password.Length)
                {
                    counter = 0;
                }
            }

            return text;
        }

        private string GetEncodedPassword(string password)
        {
            return Convert.ToBase64String(_cryptographyService.GetKey(password));
        }
    }
}
