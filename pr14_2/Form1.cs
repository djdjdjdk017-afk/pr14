using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Collections;
using System.IO;

namespace pr14_2
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        Stack<char> stack = new Stack<char>();
        private void button1_Click(object sender, EventArgs e)
        {
            using (StreamWriter sw = File.CreateText("t1.txt"))
            {
                sw.WriteLine(textBox1.Text);
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            string st = "";
            using (StreamReader sr = File.OpenText("t1.txt"))
            {
                while (!sr.EndOfStream)
                {
                    st = sr.ReadLine();
                }
            }
            int i = 0;
            while (i != st.Count())
            {
                stack.Push(st[i]);
                i++;
            }
        }
    }
}
