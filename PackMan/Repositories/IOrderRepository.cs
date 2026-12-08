using PackMan.Models;

namespace PackMan.Repositories {
  public interface IOrderRepository {
    List<Order> GetAllOrders();
    Order? GetOrderById(int id);
    Order? GetOrderByIdWithElementsAndSettings(int id);
    bool AddOrder(Order order);
    void UpdateOrder(Order order);
    void DeleteOrder(int id);
  }
}
