namespace Exam_blocker
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            timer1 = new System.Windows.Forms.Timer(components);
            button1 = new Button();
            tabControl1 = new TabControl();
            tabPage1 = new TabPage();
            tabPage2 = new TabPage();
            label1 = new Label();
            button2 = new Button();
            passopener = new OpenFileDialog();
            button3 = new Button();
            button4 = new Button();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            recorrer = new Button();
            listBox1 = new ListBox();
            label5 = new Label();
            openFileDialog1 = new OpenFileDialog();
            nansys = new NumericUpDown();
            label6 = new Label();
            button5 = new Button();
            tabControl1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)nansys).BeginInit();
            SuspendLayout();
            // 
            // timer1
            // 
            timer1.Interval = 1000;
            timer1.Tick += timer1_Tick;
            // 
            // button1
            // 
            button1.Location = new Point(160, 59);
            button1.Name = "button1";
            button1.Size = new Size(172, 42);
            button1.TabIndex = 1;
            button1.Text = "Start";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // tabControl1
            // 
            tabControl1.Controls.Add(tabPage1);
            tabControl1.Controls.Add(tabPage2);
            tabControl1.Location = new Point(712, 126);
            tabControl1.Name = "tabControl1";
            tabControl1.SelectedIndex = 0;
            tabControl1.Size = new Size(8, 8);
            tabControl1.TabIndex = 2;
            // 
            // tabPage1
            // 
            tabPage1.Location = new Point(4, 29);
            tabPage1.Name = "tabPage1";
            tabPage1.Padding = new Padding(3);
            tabPage1.Size = new Size(0, 0);
            tabPage1.TabIndex = 0;
            tabPage1.Text = "tabPage1";
            tabPage1.UseVisualStyleBackColor = true;
            // 
            // tabPage2
            // 
            tabPage2.Location = new Point(4, 29);
            tabPage2.Name = "tabPage2";
            tabPage2.Padding = new Padding(3);
            tabPage2.Size = new Size(0, 0);
            tabPage2.TabIndex = 1;
            tabPage2.Text = "tabPage2";
            tabPage2.UseVisualStyleBackColor = true;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 16.2F, FontStyle.Regular, GraphicsUnit.Point);
            label1.Location = new Point(188, 9);
            label1.Name = "label1";
            label1.Size = new Size(119, 38);
            label1.TabIndex = 3;
            label1.Text = "00:00:00";
            // 
            // button2
            // 
            button2.BackgroundImage = Properties.Resources.sw;
            button2.BackgroundImageLayout = ImageLayout.Zoom;
            button2.Location = new Point(4, 138);
            button2.Name = "button2";
            button2.Size = new Size(172, 42);
            button2.TabIndex = 4;
            button2.UseVisualStyleBackColor = true;
            button2.Click += button2_Click;
            // 
            // passopener
            // 
            passopener.FileName = "pass";
            // 
            // button3
            // 
            button3.BackgroundImage = Properties.Resources.ansys;
            button3.BackgroundImageLayout = ImageLayout.Zoom;
            button3.Location = new Point(182, 138);
            button3.Name = "button3";
            button3.Size = new Size(145, 42);
            button3.TabIndex = 5;
            button3.UseVisualStyleBackColor = true;
            button3.Click += button3_Click;
            // 
            // button4
            // 
            button4.BackgroundImage = Properties.Resources.ansys;
            button4.BackgroundImageLayout = ImageLayout.Zoom;
            button4.Location = new Point(342, 138);
            button4.Name = "button4";
            button4.Size = new Size(145, 42);
            button4.TabIndex = 6;
            button4.UseVisualStyleBackColor = true;
            button4.Click += button4_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(40, 114);
            label2.Name = "label2";
            label2.Size = new Size(81, 20);
            label2.TabIndex = 7;
            label2.Text = "Solidworks";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(188, 114);
            label3.Name = "label3";
            label3.Size = new Size(125, 20);
            label3.TabIndex = 8;
            label3.Text = "Ansys Mechanical";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(351, 115);
            label4.Name = "label4";
            label4.Size = new Size(124, 20);
            label4.TabIndex = 9;
            label4.Text = "Ansys Workbench";
            // 
            // recorrer
            // 
            recorrer.Location = new Point(4, 9);
            recorrer.Name = "recorrer";
            recorrer.Size = new Size(34, 23);
            recorrer.TabIndex = 10;
            recorrer.Text = "v";
            recorrer.UseVisualStyleBackColor = true;
            recorrer.Visible = false;
            recorrer.Click += button5_Click;
            // 
            // listBox1
            // 
            listBox1.FormattingEnabled = true;
            listBox1.ItemHeight = 20;
            listBox1.Location = new Point(12, 237);
            listBox1.Name = "listBox1";
            listBox1.Size = new Size(204, 204);
            listBox1.TabIndex = 11;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(71, 214);
            label5.Name = "label5";
            label5.Size = new Size(60, 20);
            label5.TabIndex = 12;
            label5.Text = "Devices";
            // 
            // openFileDialog1
            // 
            openFileDialog1.FileName = "openFileDialog1";
            // 
            // nansys
            // 
            nansys.Location = new Point(249, 237);
            nansys.Maximum = new decimal(new int[] { 1000, 0, 0, 0 });
            nansys.Name = "nansys";
            nansys.Size = new Size(150, 27);
            nansys.TabIndex = 13;
            nansys.Value = new decimal(new int[] { 231, 0, 0, 0 });
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(249, 214);
            label6.Name = "label6";
            label6.Size = new Size(97, 20);
            label6.TabIndex = 14;
            label6.Text = "Ansys version";
            // 
            // button5
            // 
            button5.BackgroundImage = Properties.Resources.ansys;
            button5.BackgroundImageLayout = ImageLayout.Zoom;
            button5.Location = new Point(254, 303);
            button5.Name = "button5";
            button5.Size = new Size(145, 42);
            button5.TabIndex = 15;
            button5.UseVisualStyleBackColor = true;
            button5.Click += button5_Click_1;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(517, 453);
            Controls.Add(button5);
            Controls.Add(label6);
            Controls.Add(nansys);
            Controls.Add(label5);
            Controls.Add(listBox1);
            Controls.Add(recorrer);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(button4);
            Controls.Add(button3);
            Controls.Add(button2);
            Controls.Add(label1);
            Controls.Add(tabControl1);
            Controls.Add(button1);
            FormBorderStyle = FormBorderStyle.FixedToolWindow;
            Name = "Form1";
            Text = "Exam-blocker";
            TopMost = true;
            FormClosing += Form1_FormClosing;
            Load += Form1_Load;
            MouseEnter += Form1_MouseEnter;
            MouseLeave += Form1_MouseLeave;
            tabControl1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)nansys).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Timer timer1;
        private Button button1;
        private TabControl tabControl1;
        private TabPage tabPage1;
        private TabPage tabPage2;
        private Label label1;
        private Button button2;
        private OpenFileDialog passopener;
        private Button button3;
        private Button button4;
        private Label label2;
        private Label label3;
        private Label label4;
        private Button recorrer;
        private ListBox listBox1;
        private Label label5;
        private OpenFileDialog openFileDialog1;
        private NumericUpDown nansys;
        private Label label6;
        private Button button5;
    }
}