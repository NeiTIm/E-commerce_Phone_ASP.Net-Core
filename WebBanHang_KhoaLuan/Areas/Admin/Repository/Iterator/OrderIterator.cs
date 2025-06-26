using WebBanHang_KhoaLuan.Models;

namespace WebBanHang_KhoaLuan.Areas.Admin.Repository.Iterator
{
    public class OrderIterator : IIterator<OrderModel>
    {
        private readonly List<OrderModel> _orders;
        private int _position = 0;

        public OrderIterator(List<OrderModel> orders)
        {
            _orders = orders;
        }

        public bool HasNext()
        {
            return _position < _orders.Count;
        }

        public OrderModel Next()
        {
            return HasNext() ? _orders[_position++] : null;
        }
    }

}
