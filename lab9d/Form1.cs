using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace lab9d
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

     
        public class ColorCase
        {
            public string ColorHex { get; set; }     // сам колір у форматі HEX
            public string ColorName { get; set; }    // назва кольору (Red, Green…)

            ColorCase[] colors;                     // масив кольорів (private)
            public int Length;                      // кількість елементів масиву
            public int ErrorKod;                    // код завершення операції

            // 0 — все добре
            // 1 — поганий індекс
            // 2 — неправильний формат HEX-кольору

            public ColorCase(int size, string colorHex, string colorName)
            {
                colors = new ColorCase[size];
                Length = size;

                ColorHex = colorHex;
                ColorName = colorName;
            }
         

            bool OkHex(string hex)
            {
                if (string.IsNullOrEmpty(hex)) return false;
                if (!hex.StartsWith("#")) return false;
                if (hex.Length != 7) return false;

                for (int i = 1; i < 7; i++)
                {
                    char c = hex[i];
                    bool ok =
                        (c >= '0' && c <= '9') ||
                        (c >= 'A' && c <= 'F') ||
                        (c >= 'a' && c <= 'f');

                    if (!ok) return false;
                }

                return true;
            }

        
            bool OkIndex(int i)
            {
                return i >= 0 && i < Length;
            }

            public ColorCase this[int index]
            {
                get
                {
                    if (!OkIndex(index))
                    {
                        ErrorKod = 1;  // неправильний індекс
                        return null;
                    }

                    ErrorKod = 0;
                    return colors[index];
                }

                set
                {
                    if (!OkIndex(index))
                    {
                        ErrorKod = 1;
                        return;
                    }

                    if (!OkHex(value.ColorHex))
                    {
                        ErrorKod = 2;  // некоректний HEX
                        return;
                    }

                    colors[index] = value;
                    ErrorKod = 0;
                }
            }

  
            public override string ToString()
            {
                return $"Колір {ColorName}  HEX = {ColorHex}";
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            // Створюємо головний контейнер-кольорову бібліотеку
            ColorCase MyColors = new ColorCase(5, "#FF0000", "Red");

            // Створюємо додаткові кольори
            ColorCase c1 = new ColorCase(1, "#00FF00", "Green");
            ColorCase c2 = new ColorCase(1, "#0000FF", "Blue");
            ColorCase c3 = new ColorCase(1, "red", "WrongFormat");
            ColorCase c4 = new ColorCase(1, "#FFFF00", "Yellow");
            ColorCase c5 = new ColorCase(1, "#GGGGGG", "InvalidHEX");
            ColorCase c6 = new ColorCase(1, "#FFFFFF", "White");

            string msg = "";


            MyColors[0] = c1;
            msg += MyColors.ErrorKod == 0 ?
                "1) Додано Green\n" :
                "1) Помилка додавання Green\n";

            MyColors[1] = c2;
            msg += MyColors.ErrorKod == 0 ?
                "2) Додано Blue\n" :
                "2) Помилка додавання Blue\n";

            MyColors[2] = c3;
            msg += MyColors.ErrorKod == 0 ?
                "3) Додано red\n" :
                "3) Помилка (не HEX)\n";

            MyColors[3] = c4;
            msg += MyColors.ErrorKod == 0 ?
                "4) Додано Yellow\n" :
                "4) Помилка\n";

            MyColors[4] = c5;
            msg += MyColors.ErrorKod == 0 ?
                "5) Додано InvalidHEX\n" :
                "5) Помилка (не HEX)\n";

            MyColors[5] = c6;
            msg += MyColors.ErrorKod == 0 ?
                "6) Додано White\n" :
                "6) Помилка (індекс)\n";

            label1.Text = msg;

         
            string list = "Збережені кольори:\n";

            for (int i = 0; i < MyColors.Length; i++)
            {
                if (MyColors[i] != null)
                    list += MyColors[i].ToString() + "\n";
            }

            label2.Text = list;
        }
        private void Form1_Load(object sender, EventArgs e)
        {
            // Можеш залишити пустим
        }
    }

}