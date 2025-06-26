namespace WebBanHang_KhoaLuan.Areas.Admin.Repository.Iterator
{
    public interface IIterator<T>
    {
        bool HasNext();
        T Next();
    }

}
