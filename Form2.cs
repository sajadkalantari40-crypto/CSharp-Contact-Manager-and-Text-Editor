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
    public partial class Form2 : Form
    {
        string document = "";
        public Form2()
        {
            InitializeComponent();
        }

        private void saveAsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (saveFileDialog1.ShowDialog() == DialogResult.OK)
            {
                document= saveFileDialog1.FileName;
                File.WriteAllText(document,textBox1.Text);
            }
        }

        private void openToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if(openFileDialog1.ShowDialog()==DialogResult.OK)
            {
                document = openFileDialog1.FileName;
                textBox1.Text=File.ReadAllText(document);
            }
        }

        private void newToolStripMenuItem_Click(object sender, EventArgs e)
        {
            textBox1.Clear();
            string document = "";

        }

        private void saveToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if(document=="")
            {
                if (saveFileDialog1.ShowDialog() == DialogResult.OK)
                {
                    document = saveFileDialog1.FileName;
                    File.WriteAllText(document, textBox1.Text);
                }
                else
                {
                    File.WriteAllText(document, textBox1.Text);
                }
            }
        }
    }
}
