using WebBanHang_KhoaLuan.Models;

namespace WebBanHang_KhoaLuan.Areas.Admin.Repository.Iterator
{
    public class OrderCollection : IAggregate<OrderModel>
    {
        private readonly List<OrderModel> _orders = new();

        public void AddOrder(OrderModel order)
        {
            _orders.Add(order);
        }

        public IIterator<OrderModel> CreateIterator()
        {
            return new OrderIterator(_orders);
        }
    }

}
