using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;

namespace _2BUJANG_Project__UAS_OOP
{
    public class Customer
    {
        private string name;
        private Image picture;
        private Items orderItems;

        public Customer(string name, Image picture)
        {
            this.Name = name;
            this.Picture = picture;
        }

        public string Name
        {
            get => name;
            set
            {
                if (value != "")
                {
                    name = value;
                }
                else
                {
                    throw new Exception("Name can't be empty");
                }
            }
        }
        public Image Picture { get => picture; set => picture = value; }
        public Items OrderItems { get => orderItems; set => orderItems = value; }

        public Items Items
        {
            get => default;
            set
            {
            }
        }

        public void SetOrderItems(Items orderItems)
        {
            this.OrderItems = orderItems;
        }
    }
}