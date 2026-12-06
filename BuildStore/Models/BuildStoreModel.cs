using System;
using System.Collections.Generic;

namespace BuildStore.Models
{
    public partial class Role
    {
        public int RoleId { get; set; }
        public string RoleName { get; set; }
        public virtual ICollection<UserRow> Users { get; set; } = new HashSet<UserRow>();
    }

    public partial class Category
    {
        public int CategoryId { get; set; }
        public string CategoryName { get; set; }
        public virtual ICollection<ProductRow> Products { get; set; } = new HashSet<ProductRow>();
    }

    public partial class Manufacturer
    {
        public int ManufacturerId { get; set; }
        public string ManufacturerName { get; set; }
        public virtual ICollection<ProductRow> Products { get; set; } = new HashSet<ProductRow>();
    }

    public partial class Supplier
    {
        public int SupplierId { get; set; }
        public string SupplierName { get; set; }
        public virtual ICollection<ProductRow> Products { get; set; } = new HashSet<ProductRow>();
    }

    public partial class Unit
    {
        public int UnitId { get; set; }
        public string UnitName { get; set; }
        public virtual ICollection<ProductRow> Products { get; set; } = new HashSet<ProductRow>();
    }

    public partial class OrderStatus
    {
        public int OrderStatusId { get; set; }
        public string StatusName { get; set; }
        public virtual ICollection<OrderRow> Orders { get; set; } = new HashSet<OrderRow>();
    }

    public partial class PickupPoint
    {
        public int PickupPointId { get; set; }
        public string Address { get; set; }
        public virtual ICollection<OrderRow> Orders { get; set; } = new HashSet<OrderRow>();
    }

    public partial class UserRow
    {
        public int UserId { get; set; }
        public int RoleId { get; set; }
        public string LastName { get; set; }
        public string FirstName { get; set; }
        public string MiddleName { get; set; }
        public string Login { get; set; }
        public string Password { get; set; }
        public virtual Role Role { get; set; }
        public virtual ICollection<OrderRow> Orders { get; set; } = new HashSet<OrderRow>();
    }

    public partial class ProductRow
    {
        public int ProductId { get; set; }
        public string Article { get; set; }
        public string ProductName { get; set; }
        public int UnitId { get; set; }
        public decimal Price { get; set; }
        public int SupplierId { get; set; }
        public int ManufacturerId { get; set; }
        public int CategoryId { get; set; }
        public decimal Discount { get; set; }
        public int StockQuantity { get; set; }
        public string Description { get; set; }
        public string PhotoPath { get; set; }
        public virtual Unit Unit { get; set; }
        public virtual Supplier Supplier { get; set; }
        public virtual Manufacturer Manufacturer { get; set; }
        public virtual Category Category { get; set; }
        public virtual ICollection<OrderItemRow> OrderItems { get; set; } = new HashSet<OrderItemRow>();
    }

    public partial class OrderRow
    {
        public int OrderId { get; set; }
        public DateTime OrderDate { get; set; }
        public DateTime DeliveryDate { get; set; }
        public int PickupPointId { get; set; }
        public int UserId { get; set; }
        public int PickupCode { get; set; }
        public int OrderStatusId { get; set; }
        public virtual PickupPoint PickupPoint { get; set; }
        public virtual UserRow User { get; set; }
        public virtual OrderStatus OrderStatus { get; set; }
        public virtual ICollection<OrderItemRow> OrderItems { get; set; } = new HashSet<OrderItemRow>();
    }

    public partial class OrderItemRow
    {
        public int OrderId { get; set; }
        public int ProductId { get; set; }
        public int Quantity { get; set; }
        public virtual OrderRow Order { get; set; }
        public virtual ProductRow Product { get; set; }
    }
}
