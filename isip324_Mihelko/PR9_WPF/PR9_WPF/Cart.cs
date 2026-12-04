using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PR9_WPF
{
        public class CartItem
        {
            public Products Product { get; set; } // Используем ваш класс Products
            public int Quantity { get; set; }
        }

        public static class Cart
        {
            public static List<CartItem> CartItems { get; set; } = new List<CartItem>();
            public static decimal TotalPrice => CartItems.Sum(i => i.Product.Price * i.Quantity);
        }
    }
