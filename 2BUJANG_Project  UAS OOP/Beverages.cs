using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;

namespace _2BUJANG_Project__UAS_OOP
{
    public class Beverages : Items
    {
        private string type;

        public Beverages(string name, Image picture, int price, string type) : base(name, picture, price)
        {
            this.Type = type;
        }

        public string Type
        {
            get => type;
            set
            {
                if (value == "ice" || value == "hot")
                {
                    type = value;
                }
                else
                {
                    throw new Exception("Beverage type must be ice or hot");
                }
            }
        }
        public override string Display()
        {
            string data = base.Display() + "\nType : " + this.Type;
            return data;
        }
    }
}