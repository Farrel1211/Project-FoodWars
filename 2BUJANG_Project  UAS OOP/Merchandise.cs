using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;

namespace _2BUJANG_Project__UAS_OOP
{
    public class Merchandise : Items
    {
        private string size;

        public Merchandise(string name, Image picture, int price, string size) : base(name, picture, price)
        {
            this.Size = size;
        }

        public string Size
        {
            get => size;
            set
            {
                if (value == "small" || value == "large")
                {
                    size = value;
                }
                else
                {
                    throw new Exception("Merchandise size must be small or large");
                }
            }
        }
        public override string Display()
        {
            string data = base.Display() + "\nSize : " + this.Size;
            return data;
        }
    }
}