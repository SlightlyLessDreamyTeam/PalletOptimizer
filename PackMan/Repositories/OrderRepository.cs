using Microsoft.EntityFrameworkCore;
using PackMan.Data;
using PackMan.Models;

namespace PackMan.Repositories {
  public class OrderRepository : IOrderRepository {

    private readonly PackManDbContext _context;

    public OrderRepository(PackManDbContext context) {
      _context = context;
    }

    public List<Order> GetAllOrders() {
      return _context.Orders.ToList();
    }

    public Order? GetOrderById(int id) {
      return _context.Orders.FirstOrDefault(o => o.TransportOrderId == id);
    }

    public Order? GetOrderByIdWithElementsAndSettings(int id) {
      return _context.Orders
        .Include(o => o.Elements)
        .Include(o =>o.Settings)
        .FirstOrDefault(o => o.TransportOrderId == id);
    }
    public bool AddOrder(Order order) {
      try {
        _context.Orders.Add(order);
        _context.SaveChanges();

        return true;
      }
      catch (Exception)
      {
        return false;
      }

    }

    public void UpdateOrder(Order order) {
      _context.Orders.Update(order);
      _context.SaveChanges();
    }

    public void DeleteOrder(int id) {
      var order = GetOrderById(id);
      if (order != null) {
        _context.Orders.Remove(order);
        _context.SaveChanges();
      }
    }


  }
}
