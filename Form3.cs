using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO;

namespace podman_5
{
    public partial class Form3 : Form
    {
        public Form3()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string data = string.Format("{0}\t{1}\t{2}\t{3}", textBox1.Text, textBox2.Text, textBox3.Text, textBox4.Text);
            listBox1.Items.Add(data);
            File.AppendAllText("listphone",data);
            try
            {
                File.AppendAllText("listphone",data);
            }
            catch
            {
                MessageBox.Show("lotfan dobare talash kon","eror");
            }
            textBox1.Clear();
            textBox2.Clear();
            textBox3.Clear();
            textBox4.Clear();
            
        }

        private void Form3_Load(object sender, EventArgs e)
        {
            if (File.Exists("connectlist.txt"))
                listBox1.Items.AddRange(File.ReadAllLines("connectlist.txt"));
            else
                MessageBox.Show("eror", "eror",MessageBoxButtons.OK,MessageBoxIcon.Warning);
        }
    }
}
