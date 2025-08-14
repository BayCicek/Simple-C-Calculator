using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Hesap_makinesi
{
    public partial class Form1 : Form
    {
        double sonuc = 0;
        double sayi1=-1,sayi2=-1;
        char[] karakterler = { '+','-','X','/'};
        char kulkar;
        public Form1()
        {
            InitializeComponent();
        }

        private void button7_Click(object sender, EventArgs e)
        {
            if (textBox1.Text != string.Empty && sayi1 !=-1)
            {
                sayi2 = int.Parse(textBox1.Text);
                textBox1.Text= string.Empty;
               switch (kulkar) 
               {
                    case '+':
                        sonuc = sayi1 + sayi2;
                        islemlbl.Text = ".";
                        textBox1.Text = sonuc.ToString(); 
                        break;
                    case '-':
                        sonuc = sayi1 - sayi2;
                        islemlbl.Text = ".";
                        textBox1.Text = sonuc.ToString();
                        break;
                    case 'X':
                        sonuc = sayi1 * sayi2;
                        islemlbl.Text = ".";
                        textBox1.Text = sonuc.ToString();
                        break;
                    case '/':
                        sonuc = sayi1 / sayi2;
                        islemlbl.Text = ".";
                        textBox1.Text = sonuc.ToString();
                        break;
                }
            }
        }

        private void toplam_Click(object sender, EventArgs e)
        {
            if(textBox1.Text !=string.Empty)
            {
                islemlbl.Text = karakterler[0].ToString();
                kulkar = karakterler[0];
                    sayi1 = int.Parse(textBox1.Text);
                    textBox1.Text= string.Empty;
                    islemlbl.Text += sayi1.ToString();
            }
        }

        private void cıkarma_Click(object sender, EventArgs e)
        {
            if (textBox1.Text != string.Empty)
            {
                islemlbl.Text = karakterler[1].ToString();
                kulkar = karakterler[1];
                sayi1 = int.Parse(textBox1.Text);
                textBox1.Text = string.Empty;
                islemlbl.Text += sayi1.ToString();

            }
        }

        private void bir_Click(object sender, EventArgs e)
        {
            textBox1.Text += "1";
        }

        private void iki_Click(object sender, EventArgs e)
        {
            textBox1.Text += "2";
        }

        private void uc_Click(object sender, EventArgs e)
        {
            textBox1.Text += "3";
        }

        private void dort_Click(object sender, EventArgs e)
        {
            textBox1.Text += "4";
        }

        private void bes_Click(object sender, EventArgs e)
        {
            textBox1.Text += "5";
        }

        private void alti_Click(object sender, EventArgs e)
        {
            textBox1.Text += "6";
        }

        private void yedi_Click(object sender, EventArgs e)
        {
            textBox1.Text += "7";
        }

        private void sekiz_Click(object sender, EventArgs e)
        {
            textBox1.Text += "8";
        }

        private void dokuz_Click(object sender, EventArgs e)
        {
            textBox1.Text += "9";
        }

        private void carpma_Click(object sender, EventArgs e)
        {
            if (textBox1.Text != string.Empty)
            {
                islemlbl.Text = karakterler[2].ToString();
                kulkar = karakterler[2];
                sayi1 = int.Parse(textBox1.Text);
                textBox1.Text = string.Empty;
                islemlbl.Text += sayi1.ToString();

            }
        }

        private void bolme_Click(object sender, EventArgs e)
        {
            if (textBox1.Text != string.Empty)
            {
                islemlbl.Text = karakterler[3].ToString();
                kulkar = karakterler[3];
                sayi1 = int.Parse(textBox1.Text);
                textBox1.Text = string.Empty;
                islemlbl.Text += sayi1.ToString();
            }
        }

        private void ust_Click(object sender, EventArgs e)
        {
            textBox1.Text = string.Empty;
            islemlbl.Text = ".";
            sayi1 = -1;
            sayi2 = -1;
        }

        private void sıfır_Click(object sender, EventArgs e)
        {
            if (textBox1.Text != string.Empty)
                islemlbl.Text = ".";
            textBox1.Text += "0";
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            
        }
    }
}
