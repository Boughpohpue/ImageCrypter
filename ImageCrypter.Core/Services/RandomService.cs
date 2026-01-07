using ImageCrypter.Core.Interfaces;
using System.Security.Cryptography;

namespace ImageCrypter.Core.Services
{
    public class RandomService : IRandomService
    {
        private readonly Random _random;
        private readonly RandomNumberGenerator _randomNumberGenerator;

        public RandomService()
        {
            _random = new Random();
            _randomNumberGenerator = RandomNumberGenerator.Create();
        }

        public int Next(int min, int max)
        {
            if (min > max)
            {
                throw new ArgumentException($"{nameof(min)} ({min}) cannot be greater than {nameof(max)} ({max})!");
            }

            if (min == max)
            {
                return min;
            }

            return _random.Next(min, max);
        }

        public byte[] GenerateRandomBytes(int numberOfBytes)
        {
            if (numberOfBytes <= 0)
            {
                throw new ArgumentOutOfRangeException($"Argument {nameof(numberOfBytes)} must be a positive, non zero integer value!");
            }

            var randomBytes = new byte[numberOfBytes];
            _randomNumberGenerator.GetBytes(randomBytes);
            return randomBytes;
        }
    }
}
