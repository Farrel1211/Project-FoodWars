using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;

namespace _2BUJANG_Project__UAS_OOP
{
    public class Food : Items
    {
        private double discount;

        public Food(string name, Image picture, int price, double discount) : base(name, picture, price)
        {
            this.Discount = discount;
        }

        public double Discount
        {
            get => discount;
            set
            {
                if (value >= 0)
                {
                    discount = value;
                }
                else
                {
                    discount = 0.0;
                }
            }
        }
        public override string Display()
        {
            string data = base.Display() + "\nDiscount : " + this.Discount * 100 + "%\n";
            return data;
        }
    }
}