namespace eydvzegvfbh
{
    partial class Form4
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form4));
            button2 = new ReaLTaiizor.Controls.Button();
            button1 = new ReaLTaiizor.Controls.Button();
            button3 = new ReaLTaiizor.Controls.Button();
            button4 = new ReaLTaiizor.Controls.Button();
            lostPanel1 = new ReaLTaiizor.Controls.LostPanel();
            panel1 = new Panel();
            lostPanel1.SuspendLayout();
            SuspendLayout();
            // 
            // button2
            // 
            button2.BackColor = Color.Transparent;
            button2.BorderColor = Color.FromArgb(32, 34, 37);
            button2.EnteredBorderColor = Color.FromArgb(165, 37, 37);
            button2.EnteredColor = Color.FromArgb(32, 34, 37);
            resources.ApplyResources(button2, "button2");
            button2.Image = null;
            button2.ImageAlign = ContentAlignment.MiddleLeft;
            button2.InactiveColor = Color.FromArgb(32, 34, 37);
            button2.Name = "button2";
            button2.PressedBorderColor = Color.FromArgb(165, 37, 37);
            button2.PressedColor = Color.FromArgb(165, 37, 37);
            button2.TextAlignment = StringAlignment.Center;
            button2.Click += button2_Click;
            // 
            // button1
            // 
            button1.BackColor = Color.Transparent;
            button1.BorderColor = Color.FromArgb(32, 34, 37);
            button1.EnteredBorderColor = Color.FromArgb(165, 37, 37);
            button1.EnteredColor = Color.FromArgb(32, 34, 37);
            resources.ApplyResources(button1, "button1");
            button1.Image = null;
            button1.ImageAlign = ContentAlignment.MiddleLeft;
            button1.InactiveColor = Color.FromArgb(32, 34, 37);
            button1.Name = "button1";
            button1.PressedBorderColor = Color.FromArgb(165, 37, 37);
            button1.PressedColor = Color.FromArgb(165, 37, 37);
            button1.TextAlignment = StringAlignment.Center;
            button1.Click += button1_Click;
            // 
            // button3
            // 
            button3.BackColor = Color.Transparent;
            button3.BorderColor = Color.FromArgb(32, 34, 37);
            button3.EnteredBorderColor = Color.FromArgb(165, 37, 37);
            button3.EnteredColor = Color.FromArgb(32, 34, 37);
            resources.ApplyResources(button3, "button3");
            button3.Image = null;
            button3.ImageAlign = ContentAlignment.MiddleLeft;
            button3.InactiveColor = Color.FromArgb(32, 34, 37);
            button3.Name = "button3";
            button3.PressedBorderColor = Color.FromArgb(165, 37, 37);
            button3.PressedColor = Color.FromArgb(165, 37, 37);
            button3.TextAlignment = StringAlignment.Center;
            button3.Click += button3_Click;
            // 
            // button4
            // 
            button4.BackColor = Color.Transparent;
            button4.BorderColor = Color.FromArgb(32, 34, 37);
            button4.EnteredBorderColor = Color.FromArgb(165, 37, 37);
            button4.EnteredColor = Color.FromArgb(32, 34, 37);
            resources.ApplyResources(button4, "button4");
            button4.Image = null;
            button4.ImageAlign = ContentAlignment.MiddleLeft;
            button4.InactiveColor = Color.FromArgb(32, 34, 37);
            button4.Name = "button4";
            button4.PressedBorderColor = Color.FromArgb(165, 37, 37);
            button4.PressedColor = Color.FromArgb(165, 37, 37);
            button4.TextAlignment = StringAlignment.Center;
            button4.Click += button4_Click;
            // 
            // lostPanel1
            // 
            lostPanel1.BackColor = Color.FromArgb(63, 63, 70);
            lostPanel1.Controls.Add(button3);
            lostPanel1.Controls.Add(button2);
            lostPanel1.Controls.Add(button1);
            lostPanel1.Controls.Add(button4);
            resources.ApplyResources(lostPanel1, "lostPanel1");
            lostPanel1.ForeColor = Color.White;
            lostPanel1.Name = "lostPanel1";
            lostPanel1.ShowText = true;
            lostPanel1.Click += lostPanel1_Click;
            // 
            // panel1
            // 
            resources.ApplyResources(panel1, "panel1");
            panel1.Name = "panel1";
            panel1.Paint += panel1_Paint;
            // 
            // Form4
            // 
            resources.ApplyResources(this, "$this");
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(panel1);
            Controls.Add(lostPanel1);
            FormBorderStyle = FormBorderStyle.None;
            Name = "Form4";
            TransparencyKey = Color.Fuchsia;
            Load += Form4_Load;
            lostPanel1.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion
        private ReaLTaiizor.Controls.Button button2;
        private ReaLTaiizor.Controls.Button button1;
        private ReaLTaiizor.Controls.Button button3;
        private ReaLTaiizor.Controls.Button button4;
        private ReaLTaiizor.Controls.LostPanel lostPanel1;
        private Panel panel1;
    }
}