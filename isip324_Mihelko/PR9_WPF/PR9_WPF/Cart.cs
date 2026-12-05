using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PR9_WPF
{
        public class CartItem //модель элемента корзины
        {
            //товар + количество
            public Products Product { get; set; } 
            public int Quantity { get; set; }
        }

        public static class Cart //статический класс корзины
        {
            //список элементов корзины
            public static List<CartItem> CartItems { get; set; } = new List<CartItem>();
            //считает итоговую сумму товаров в корзине
            public static decimal TotalPrice => CartItems.Sum(i => i.Product.Price * i.Quantity);
        }
    }
