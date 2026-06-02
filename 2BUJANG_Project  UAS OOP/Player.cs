using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;

namespace _2BUJANG_Project__UAS_OOP
{
    [Serializable]
    public class Player
    {
        private string name;
        private Image picture;
        private int income;
        private Time time;

        public Player(string name, Image picture, int income)
        {
            this.Name = name;
            this.Picture = picture;
            this.Income = income;
        }

        public Time Time
        {
            get { return time; }
            set { time = value; }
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
        public int Income
        {
            get => income;
            set
            {
                if (value >= 0)
                {
                    income = value;
                }
                else
                {
                    income = 0;
                }
            }
        }
        public virtual string Display()
        {
            string data = "Player : " + this.Name + "\nPrev Income : " + this.Income.ToString("N0") + "\nPrev Time : " + this.Time.TampilData();
            return data;
        }
        public void SetTime(Time time)
        {
            this.Time = time;
        }
    }
}