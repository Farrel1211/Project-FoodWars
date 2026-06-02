using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;

namespace _2BUJANG_Project__UAS_OOP
{
    public class Items
    {
        #region Fields
        private string name;
        private Image picture;
        private int price;
        #endregion
        #region Constructors
        public Items(string name, Image picture, int price)
        {
            this.Name = name;
            this.Picture = picture;
            this.Price = price;
        }
        #endregion
        #region Properties
        public string Name { get => name; set => name = value; }
        public Image Picture { get => picture; set => picture = value; }
        public int Price { get => price; set => price = value; }
        #endregion
        #region Methods
        public virtual string Display()
        {
            string data = this.Name + "\n" + this.Price;
            return data;
        }
        #endregion
    }
}