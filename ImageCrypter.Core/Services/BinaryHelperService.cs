using ImageCrypter.Core.Interfaces;
using System.Text;

namespace ImageCrypter.Core.Services
{
    public class BinaryHelperService : IBinaryHelperService
    {
        private readonly Encoding _defaultEncoding = Encoding.UTF8;

        public BinaryHelperService()
        {
        }

        public byte[] ConvertStringToByteArray(string text, Encoding encoding)
        {
            if (string.IsNullOrEmpty(text))
            {
                throw new ArgumentNullException(nameof(text));
            }

            return encoding != null
                ? encoding.GetBytes(text)
                : _defaultEncoding.GetBytes(text);
        }

        public string ConvertByteArrayToString(byte[] bytes, Encoding encoding)
        {
            if (bytes == null)
            {
                throw new ArgumentNullException(nameof(bytes));
            }
            if (bytes.Length == 0)
            {
                throw new ArgumentException(nameof(bytes));
            }

            return encoding != null
                ? encoding.GetString(bytes)
                : _defaultEncoding.GetString(bytes);
        }

        public byte[] MergeByteArrays(int additionalCapacity = 0, params byte[][] arrays)
        {
            if (arrays == null)
            {
                throw new ArgumentNullException(nameof(arrays));
            }
            if (arrays.Length == 0)
            {
                throw new ArgumentException($"Argument {nameof(arrays)} has no elements!");
            }
            if (arrays.Any(a => a == null))
            {
                throw new ArgumentNullException($"Argument {nameof(arrays)} contains at least one null element!");
            }
            if (additionalCapacity < 0)
            {
                throw new ArgumentOutOfRangeException($"Argument {nameof(additionalCapacity)} must be a positive integer value!");
            }

            var merged = new byte[arrays.Sum(a => a.Length) + additionalCapacity];
            var mergeIndex = 0;
            for (int i = 0; i < arrays.GetLength(0); i++)
            {
                arrays[i].CopyTo(merged, mergeIndex);
                mergeIndex += arrays[i].Length;
            }

            return merged;
        }
    }
}
