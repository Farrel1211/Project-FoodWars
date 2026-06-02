using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace _2BUJANG_Project__UAS_OOP
{
    [Serializable]
    public class Time
    {
        private int hour;
        private int minute;
        private int second;

        public Time(int hour, int minute, int second)
        {
            this.Hour = hour;
            this.Minute = minute;
            this.Second = second;
        }

        public int Hour
        {
            get => hour;
            set
            {
                if (value >= 0 && value <= 23)
                {
                    hour = value;
                }
                else
                {
                    throw new Exception("Hour must be 0-23");
                }
            }
        }
        public int Minute
        {
            get => minute;
            set
            {
                if (value >= 0 && value <= 59)
                {
                    minute = value;
                }
                else
                {
                    throw new Exception("Minute must be 0-59");
                }
            }
        }
        public int Second
        {
            get => second;
            set
            {
                if (value >= 0 && value <= 59)
                {
                    second = value;
                }
                else
                {
                    throw new Exception("Second must be 0-59");
                }
            }
        }
        public string TampilData()
        {
            string data = this.Hour.ToString().PadLeft(2, '0') + ":" + this.Minute.ToString().PadLeft(2, '0') + ":" + this.Second.ToString().PadLeft(2, '0');
            return data;
        }
        public int ConvertToSecond()
        {
            int totalDetik = this.Hour * 3600 + this.Minute * 60 + this.Second;
            return totalDetik;
        }
        public void TambahDetik(int second)
        {
            int totalSecond = this.ConvertToSecond();
            int finalTotalSecond = totalSecond + second;
            if (finalTotalSecond < 0)
            {
                finalTotalSecond = 0;
            }
            this.Hour = finalTotalSecond / 3600;
            this.Minute = finalTotalSecond % 3600 / 60;
            this.Second = finalTotalSecond % 3600 % 60;
        }
    }
}