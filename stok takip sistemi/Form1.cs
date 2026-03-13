using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace stok_takip_sistemi
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        int stok = 50;
        private void button1_Click(object sender, EventArgs e)
        {
            int a=0;
            try
            {
                a = Convert.ToInt32(textBox1.Text);
            }
            catch (Exception aa) { MessageBox.Show(aa.ToString()); }
            bool başarilimi=true;
            try
            {
                if (a > stok)
                {
                    başarilimi = false;
                    throw new Exception("yetersiz stok!");
                }
                else if (a <= 0)
                {
                    başarilimi = false;
                    throw new Exception("geçersiz adet!");
                }
            }catch(Exception bb)
            {
                MessageBox.Show(bb.ToString());
            }
            if (başarilimi == true)
            {
                stok=stok - a;
                label3.Text= stok.ToString();
            }
        }
    }
}
