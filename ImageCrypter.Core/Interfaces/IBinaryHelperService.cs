using System.Text;

namespace ImageCrypter.Core.Interfaces
{
    public interface IBinaryHelperService
    {
        byte[] ConvertStringToByteArray(string text, Encoding encoding);
        string ConvertByteArrayToString(byte[] bytes, Encoding encoding);
        byte[] MergeByteArrays(int additionalCapacity = 0, params byte[][] arrays);
    }
}
