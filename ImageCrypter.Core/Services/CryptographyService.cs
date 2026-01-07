using ImageCrypter.Core.Interfaces;
using System.Security.Cryptography;
using System.Text;

namespace ImageCrypter.Core.Services
{
    public class CryptographyService : ICryptographyService
    {
        private readonly IRandomService _randomService;
        private readonly IBinaryHelperService _binaryHelperService;
        private readonly Encoding _stringEncoding = Encoding.UTF8;

        private const int _aesBlockByteSize = 128 / 8;
        private const int _passwordByteSize = 256 / 8;
        private const int _passwordSaltByteSize = 128 / 8;
        private const int _signatureByteSize = 256 / 8;
        private const int _passwordIterationCount = 100_000;

        private const int _minimumEncryptedMessageByteSize =
            _passwordSaltByteSize + // auth salt
            _passwordSaltByteSize + // key salt
            _aesBlockByteSize + // IV
            _aesBlockByteSize + // cipher text min length
            _signatureByteSize; // signature tag

        public CryptographyService(IRandomService randomService, IBinaryHelperService binaryHelperService)
        {
            _randomService = randomService;
            _binaryHelperService = binaryHelperService;
        }

        public byte[] Encrypt(byte[] bytesToEncrypt, string password)
        {
            if (bytesToEncrypt == null || bytesToEncrypt.Length == 0)
            {
                throw new ArgumentNullException(nameof(bytesToEncrypt));
            }
            if (string.IsNullOrEmpty(password))
            {
                throw new ArgumentNullException(nameof(password));
            }

            // encrypt
            var keySalt = _randomService.GenerateRandomBytes(_passwordSaltByteSize);
            var key = GetKey(password, keySalt);
            var iv = _randomService.GenerateRandomBytes(_aesBlockByteSize);

            byte[] cipherText;
            using (var aes = CreateAes())
            using (var encryptor = aes.CreateEncryptor(key, iv))
            {
                cipherText = encryptor
                    .TransformFinalBlock(bytesToEncrypt, 0, bytesToEncrypt.Length);
            }

            // sign
            var authKeySalt = _randomService.GenerateRandomBytes(_passwordSaltByteSize);
            var authKey = GetKey(password, authKeySalt);

            var result = _binaryHelperService.MergeByteArrays(
                additionalCapacity: _signatureByteSize,
                authKeySalt, keySalt, iv, cipherText);

            using (var hmac = new HMACSHA256(authKey))
            {
                var payloadToSignLength = result.Length - _signatureByteSize;
                var signatureTag = hmac.ComputeHash(result, 0, payloadToSignLength);
                signatureTag.CopyTo(result, payloadToSignLength);
            }

            return result;
        }

        public byte[] Encrypt(string textToEncrypt, string password)
        {
            if (string.IsNullOrEmpty(textToEncrypt))
            {
                throw new ArgumentNullException(nameof(textToEncrypt));
            }

            return Encrypt(_stringEncoding.GetBytes(textToEncrypt), password);
        }

        public string Decrypt(byte[] encryptedData, string password)
        {
            if (encryptedData == null)
            {
                throw new ArgumentNullException(nameof(encryptedData));
            }
            if (encryptedData == null || encryptedData.Length < _minimumEncryptedMessageByteSize)
            {
                throw new ArgumentException($"Invalid length of {nameof(encryptedData)}");
            }
            if (string.IsNullOrEmpty(password))
            {
                throw new ArgumentNullException(nameof(password));
            }

            var authKeySalt = encryptedData
                .AsSpan(0, _passwordSaltByteSize).ToArray();
            var keySalt = encryptedData
                .AsSpan(_passwordSaltByteSize, _passwordSaltByteSize).ToArray();
            var iv = encryptedData
                .AsSpan(2 * _passwordSaltByteSize, _aesBlockByteSize).ToArray();
            var signatureTag = encryptedData
                .AsSpan(encryptedData.Length - _signatureByteSize, _signatureByteSize).ToArray();

            var cipherTextIndex = authKeySalt.Length + keySalt.Length + iv.Length;
            var cipherTextLength =
                encryptedData.Length - cipherTextIndex - signatureTag.Length;

            var authKey = GetKey(password, authKeySalt);
            var key = GetKey(password, keySalt);

            // verify signature
            using (var hmac = new HMACSHA256(authKey))
            {
                var payloadToSignLength = encryptedData.Length - _signatureByteSize;
                var signatureTagExpected = hmac
                    .ComputeHash(encryptedData, 0, payloadToSignLength);

                // constant time checking to prevent timing attacks
                var signatureVerificationResult = 0;
                for (int i = 0; i < signatureTag.Length; i++)
                {
                    signatureVerificationResult |= signatureTag[i] ^ signatureTagExpected[i];
                }

                if (signatureVerificationResult != 0)
                {
                    throw new CryptographicException("Invalid signature");
                }
            }

            // decrypt
            using (var aes = CreateAes())
            {
                using (var encryptor = aes.CreateDecryptor(key, iv))
                {
                    var decryptedBytes = encryptor
                        .TransformFinalBlock(encryptedData, cipherTextIndex, cipherTextLength);
                    return _stringEncoding.GetString(decryptedBytes);
                }
            }
        }

        public string Decrypt(string encryptedString, string password)
        {
            return Decrypt(_binaryHelperService.ConvertStringToByteArray(encryptedString, _stringEncoding), password);
        }

        public byte[] GetKey(string password)
        {
            return GetKey(password, new byte[16]);
        }

        public byte[] GetKey(string password, byte[] passwordSalt)
        {
            var keyBytes = _stringEncoding.GetBytes(password);

            using (var derivator = new Rfc2898DeriveBytes(
                keyBytes, passwordSalt,
                _passwordIterationCount, HashAlgorithmName.SHA256))
            {
                return derivator.GetBytes(_passwordByteSize);
            }
        }

        private Aes CreateAes(bool generateKeyAndVector = false)
        {
            var aes = Aes.Create();
            aes.Mode = CipherMode.CBC;
            aes.Padding = PaddingMode.PKCS7;

            if (generateKeyAndVector)
            {
                aes.GenerateKey();
                aes.GenerateIV();
            }
            else
            {
                aes.Mode = CipherMode.CBC;
                aes.Padding = PaddingMode.PKCS7;
            }

            return aes;
        }

        private Aes CreateAes(byte[] key, byte[] iv)
        {
            var aes = Aes.Create();
            aes.Key = key;
            aes.IV = iv;

            aes.Mode = CipherMode.CBC;
            aes.Padding = PaddingMode.PKCS7;

            return aes;
        }

        private string GenerateRandomSalt(int saltLength)
        {
            var salt = string.Empty;

            for (var x = 0; x < saltLength; x++)
            {
                salt += (char)_randomService.Next(33, 125);
            }

            return salt;
        }
    }
}
