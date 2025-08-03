using System.Security.Cryptography;
using System.Text;

namespace WebBanHang_KhoaLuan.Service.Momo.Stategy
{
    public class Md5Signature : ISignatureStrategy
    {
        public string ComputeSignature(string message, string secretKey)
        {
            using (MD5 md5 = MD5.Create())
            {
                var hashBytes = md5.ComputeHash(Encoding.UTF8.GetBytes(secretKey + message));
                return BitConverter.ToString(hashBytes).Replace("-", "").ToLower();
            }
        }
    }

}
