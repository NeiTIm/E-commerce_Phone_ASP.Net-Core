namespace WebBanHang_KhoaLuan.Service.Momo.Stategy
{
    public interface ISignatureStrategy
    {
        string ComputeSignature(string message, string secretKey);
    }

}
