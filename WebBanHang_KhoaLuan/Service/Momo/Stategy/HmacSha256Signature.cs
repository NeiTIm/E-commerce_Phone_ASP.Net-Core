using System.Security.Cryptography;
using System.Text;

namespace WebBanHang_KhoaLuan.Service.Momo.Stategy
{
    public class HmacSha256Signature : ISignatureStrategy
    {
        public string ComputeSignature(string message, string secretKey)
        {
            var keyBytes = Encoding.UTF8.GetBytes(secretKey);
            var messageBytes = Encoding.UTF8.GetBytes(message);
            byte[] hashBytes;

            using (var hmac = new HMACSHA256(keyBytes))
            {
                hashBytes = hmac.ComputeHash(messageBytes);
            }

            return BitConverter.ToString(hashBytes).Replace("-", "").ToLower();
        }
    }

}
