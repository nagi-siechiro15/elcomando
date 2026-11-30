using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace eydvzegvfbh
{
    public partial class Form4 : Form
    {
        product_ctrl product_Ctrl = new product_ctrl();
        category_ctrl category_Ctrl = new category_ctrl();
        cllient_ctrl client_Ctrl = new cllient_ctrl();


        public Form4()
        {
            InitializeComponent();

        }

        private void Form4_Load(object sender, EventArgs e)
        {
            foreach (Control ctrl in panel1.Controls)
            {
                if (ctrl is UserControl)
                {
                    panel1.Controls.Remove(ctrl);
                    ctrl.Dispose();
                }
            }

            product_ctrl p = new product_ctrl();
            p.Dock = DockStyle.Fill;
            panel1.Controls.Add(p);



        }

        private void lostPanel1_Click(object sender, EventArgs e)
        {

        }


        private void button2_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            foreach (Control ctrl in panel1.Controls)
            {
                if (ctrl is UserControl)
                {
                    panel1.Controls.Remove(ctrl);
                    ctrl.Dispose();
                }
            }

            category_Ctrl = new category_ctrl();
            category_Ctrl.Dock = DockStyle.Fill;
            panel1.Controls.Add(category_Ctrl);
        }

        private void button1_Click(object sender, EventArgs e)
        {
            foreach (Control ctrl in panel1.Controls)
            {
                if (ctrl is UserControl)
                {
                    panel1.Controls.Remove(ctrl);
                    ctrl.Dispose();
                }
            }

            product_Ctrl = new product_ctrl();
            product_Ctrl.Dock = DockStyle.Fill;
            panel1.Controls.Add(product_Ctrl);

        }

        private void button4_Click(object sender, EventArgs e)
        {

            foreach (Control ctrl in panel1.Controls)
            {
                if (ctrl is UserControl)
                {
                    panel1.Controls.Remove(ctrl);
                    ctrl.Dispose();
                }
            }
            client_Ctrl = new cllient_ctrl();
            client_Ctrl.Dock = DockStyle.Fill;
            panel1.Controls.Add(client_Ctrl);

        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}


