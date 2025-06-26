namespace WebBanHang_KhoaLuan.Areas.Admin.Repository.Iterator
{
    public interface IAggregate<T>
    {
        IIterator<T> CreateIterator();
    }

}
