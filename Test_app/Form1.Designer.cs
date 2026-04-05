namespace Test_app
{
    partial class Form1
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
            this.components = new System.ComponentModel.Container();
            this.serialPort1 = new System.IO.Ports.SerialPort(this.components);
            this.button1 = new System.Windows.Forms.Button();
            this.textBox_console = new System.Windows.Forms.TextBox();
            this.buttonTrigFetch = new System.Windows.Forms.Button();
            this.textBox_result = new System.Windows.Forms.TextBox();
            this.button3 = new System.Windows.Forms.Button();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.buttonSpec = new System.Windows.Forms.Button();
            this.btn_ConnectPLC = new System.Windows.Forms.Button();
            this.textBox_N_12 = new System.Windows.Forms.TextBox();
            this.textBox_N_34 = new System.Windows.Forms.TextBox();
            this.textBox_N_35 = new System.Windows.Forms.TextBox();
            this.textBox_N_68 = new System.Windows.Forms.TextBox();
            this.textBox_N_78 = new System.Windows.Forms.TextBox();
            this.textBox_L_12 = new System.Windows.Forms.TextBox();
            this.textBox_Lk_12 = new System.Windows.Forms.TextBox();
            this.textBox_DCR_12 = new System.Windows.Forms.TextBox();
            this.textBox_DCR_34 = new System.Windows.Forms.TextBox();
            this.textBox_DCR_35 = new System.Windows.Forms.TextBox();
            this.textBox_DCR_68 = new System.Windows.Forms.TextBox();
            this.textBox_DCR_78 = new System.Windows.Forms.TextBox();
            this.textBox1 = new System.Windows.Forms.TextBox();
            this.textBox2 = new System.Windows.Forms.TextBox();
            this.textBox3 = new System.Windows.Forms.TextBox();
            this.textBox4 = new System.Windows.Forms.TextBox();
            this.textBox5 = new System.Windows.Forms.TextBox();
            this.textBox6 = new System.Windows.Forms.TextBox();
            this.textBox7 = new System.Windows.Forms.TextBox();
            this.textBox8 = new System.Windows.Forms.TextBox();
            this.textBox9 = new System.Windows.Forms.TextBox();
            this.textBox10 = new System.Windows.Forms.TextBox();
            this.textBox11 = new System.Windows.Forms.TextBox();
            this.textBox12 = new System.Windows.Forms.TextBox();
            this.tbPLCIP = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.btnStart = new System.Windows.Forms.Button();
            this.btnReset = new System.Windows.Forms.Button();
            this.label2 = new System.Windows.Forms.Label();
            this.tbID = new System.Windows.Forms.TextBox();
            this.button2 = new System.Windows.Forms.Button();
            this.label3 = new System.Windows.Forms.Label();
            this.lbStatus = new System.Windows.Forms.Label();
            this.lbPass = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // serialPort1
            // 
            this.serialPort1.PortName = "COM4";
            // 
            // button1
            // 
            this.button1.Location = new System.Drawing.Point(9, 197);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(135, 23);
            this.button1.TabIndex = 0;
            this.button1.Text = "Connect_Anrwei_2910";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // textBox_console
            // 
            this.textBox_console.Location = new System.Drawing.Point(160, 574);
            this.textBox_console.Multiline = true;
            this.textBox_console.Name = "textBox_console";
            this.textBox_console.Size = new System.Drawing.Size(612, 59);
            this.textBox_console.TabIndex = 2;
            // 
            // buttonTrigFetch
            // 
            this.buttonTrigFetch.Location = new System.Drawing.Point(9, 226);
            this.buttonTrigFetch.Name = "buttonTrigFetch";
            this.buttonTrigFetch.Size = new System.Drawing.Size(135, 23);
            this.buttonTrigFetch.TabIndex = 3;
            this.buttonTrigFetch.Text = "Trigger_Anrwei_2910";
            this.buttonTrigFetch.UseVisualStyleBackColor = true;
            this.buttonTrigFetch.Click += new System.EventHandler(this.buttonTrigFetch_Click_1);
            // 
            // textBox_result
            // 
            this.textBox_result.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textBox_result.Location = new System.Drawing.Point(160, 34);
            this.textBox_result.Multiline = true;
            this.textBox_result.Name = "textBox_result";
            this.textBox_result.ScrollBars = System.Windows.Forms.ScrollBars.Horizontal;
            this.textBox_result.Size = new System.Drawing.Size(471, 497);
            this.textBox_result.TabIndex = 4;
            // 
            // button3
            // 
            this.button3.Location = new System.Drawing.Point(9, 168);
            this.button3.Name = "button3";
            this.button3.Size = new System.Drawing.Size(135, 23);
            this.button3.TabIndex = 5;
            this.button3.Text = "Seach_Anrwei_2910";
            this.button3.UseVisualStyleBackColor = true;
            this.button3.Click += new System.EventHandler(this.button3_Click);
            // 
            // pictureBox1
            // 
            this.pictureBox1.Image = global::Test_app.Properties.Resources.Premo;
            this.pictureBox1.Location = new System.Drawing.Point(9, 9);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(145, 116);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox1.TabIndex = 6;
            this.pictureBox1.TabStop = false;
            // 
            // buttonSpec
            // 
            this.buttonSpec.Location = new System.Drawing.Point(9, 282);
            this.buttonSpec.Name = "buttonSpec";
            this.buttonSpec.Size = new System.Drawing.Size(135, 23);
            this.buttonSpec.TabIndex = 7;
            this.buttonSpec.Text = "Config";
            this.buttonSpec.UseVisualStyleBackColor = true;
            this.buttonSpec.Click += new System.EventHandler(this.buttonSpec_Click);
            // 
            // btn_ConnectPLC
            // 
            this.btn_ConnectPLC.Location = new System.Drawing.Point(9, 255);
            this.btn_ConnectPLC.Name = "btn_ConnectPLC";
            this.btn_ConnectPLC.Size = new System.Drawing.Size(135, 23);
            this.btn_ConnectPLC.TabIndex = 8;
            this.btn_ConnectPLC.Text = "Connect_PLC";
            this.btn_ConnectPLC.UseVisualStyleBackColor = true;
            this.btn_ConnectPLC.Click += new System.EventHandler(this.btn_ConnectPLC_Click);
            // 
            // textBox_N_12
            // 
            this.textBox_N_12.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textBox_N_12.Location = new System.Drawing.Point(717, 130);
            this.textBox_N_12.Multiline = true;
            this.textBox_N_12.Name = "textBox_N_12";
            this.textBox_N_12.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.textBox_N_12.Size = new System.Drawing.Size(74, 23);
            this.textBox_N_12.TabIndex = 10;
            this.textBox_N_12.Text = "...";
            this.textBox_N_12.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // textBox_N_34
            // 
            this.textBox_N_34.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textBox_N_34.Location = new System.Drawing.Point(717, 159);
            this.textBox_N_34.Multiline = true;
            this.textBox_N_34.Name = "textBox_N_34";
            this.textBox_N_34.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.textBox_N_34.Size = new System.Drawing.Size(74, 23);
            this.textBox_N_34.TabIndex = 11;
            this.textBox_N_34.Text = "...";
            this.textBox_N_34.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // textBox_N_35
            // 
            this.textBox_N_35.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textBox_N_35.Location = new System.Drawing.Point(717, 188);
            this.textBox_N_35.Multiline = true;
            this.textBox_N_35.Name = "textBox_N_35";
            this.textBox_N_35.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.textBox_N_35.Size = new System.Drawing.Size(74, 23);
            this.textBox_N_35.TabIndex = 12;
            this.textBox_N_35.Text = "...";
            this.textBox_N_35.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // textBox_N_68
            // 
            this.textBox_N_68.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textBox_N_68.Location = new System.Drawing.Point(717, 217);
            this.textBox_N_68.Multiline = true;
            this.textBox_N_68.Name = "textBox_N_68";
            this.textBox_N_68.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.textBox_N_68.Size = new System.Drawing.Size(74, 23);
            this.textBox_N_68.TabIndex = 13;
            this.textBox_N_68.Text = "...";
            this.textBox_N_68.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // textBox_N_78
            // 
            this.textBox_N_78.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textBox_N_78.Location = new System.Drawing.Point(717, 246);
            this.textBox_N_78.Multiline = true;
            this.textBox_N_78.Name = "textBox_N_78";
            this.textBox_N_78.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.textBox_N_78.Size = new System.Drawing.Size(74, 23);
            this.textBox_N_78.TabIndex = 14;
            this.textBox_N_78.Text = "...";
            this.textBox_N_78.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // textBox_L_12
            // 
            this.textBox_L_12.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textBox_L_12.Location = new System.Drawing.Point(717, 275);
            this.textBox_L_12.Multiline = true;
            this.textBox_L_12.Name = "textBox_L_12";
            this.textBox_L_12.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.textBox_L_12.Size = new System.Drawing.Size(74, 23);
            this.textBox_L_12.TabIndex = 15;
            this.textBox_L_12.Text = "...";
            this.textBox_L_12.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // textBox_Lk_12
            // 
            this.textBox_Lk_12.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textBox_Lk_12.Location = new System.Drawing.Point(717, 304);
            this.textBox_Lk_12.Multiline = true;
            this.textBox_Lk_12.Name = "textBox_Lk_12";
            this.textBox_Lk_12.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.textBox_Lk_12.Size = new System.Drawing.Size(74, 23);
            this.textBox_Lk_12.TabIndex = 16;
            this.textBox_Lk_12.Text = "...";
            this.textBox_Lk_12.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // textBox_DCR_12
            // 
            this.textBox_DCR_12.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textBox_DCR_12.Location = new System.Drawing.Point(717, 333);
            this.textBox_DCR_12.Multiline = true;
            this.textBox_DCR_12.Name = "textBox_DCR_12";
            this.textBox_DCR_12.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.textBox_DCR_12.Size = new System.Drawing.Size(74, 23);
            this.textBox_DCR_12.TabIndex = 18;
            this.textBox_DCR_12.Text = "...";
            this.textBox_DCR_12.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // textBox_DCR_34
            // 
            this.textBox_DCR_34.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textBox_DCR_34.Location = new System.Drawing.Point(717, 362);
            this.textBox_DCR_34.Multiline = true;
            this.textBox_DCR_34.Name = "textBox_DCR_34";
            this.textBox_DCR_34.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.textBox_DCR_34.Size = new System.Drawing.Size(74, 23);
            this.textBox_DCR_34.TabIndex = 19;
            this.textBox_DCR_34.Text = "...";
            this.textBox_DCR_34.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // textBox_DCR_35
            // 
            this.textBox_DCR_35.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textBox_DCR_35.Location = new System.Drawing.Point(717, 391);
            this.textBox_DCR_35.Multiline = true;
            this.textBox_DCR_35.Name = "textBox_DCR_35";
            this.textBox_DCR_35.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.textBox_DCR_35.Size = new System.Drawing.Size(74, 23);
            this.textBox_DCR_35.TabIndex = 20;
            this.textBox_DCR_35.Text = "...";
            this.textBox_DCR_35.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // textBox_DCR_68
            // 
            this.textBox_DCR_68.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textBox_DCR_68.Location = new System.Drawing.Point(717, 420);
            this.textBox_DCR_68.Multiline = true;
            this.textBox_DCR_68.Name = "textBox_DCR_68";
            this.textBox_DCR_68.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.textBox_DCR_68.Size = new System.Drawing.Size(74, 23);
            this.textBox_DCR_68.TabIndex = 21;
            this.textBox_DCR_68.Text = "...";
            this.textBox_DCR_68.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // textBox_DCR_78
            // 
            this.textBox_DCR_78.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textBox_DCR_78.Location = new System.Drawing.Point(717, 449);
            this.textBox_DCR_78.Multiline = true;
            this.textBox_DCR_78.Name = "textBox_DCR_78";
            this.textBox_DCR_78.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.textBox_DCR_78.Size = new System.Drawing.Size(74, 23);
            this.textBox_DCR_78.TabIndex = 22;
            this.textBox_DCR_78.Text = "...";
            this.textBox_DCR_78.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // textBox1
            // 
            this.textBox1.Enabled = false;
            this.textBox1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textBox1.Location = new System.Drawing.Point(637, 449);
            this.textBox1.Multiline = true;
            this.textBox1.Name = "textBox1";
            this.textBox1.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.textBox1.Size = new System.Drawing.Size(74, 23);
            this.textBox1.TabIndex = 34;
            this.textBox1.Text = "DCR 7-8";
            this.textBox1.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // textBox2
            // 
            this.textBox2.Enabled = false;
            this.textBox2.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textBox2.Location = new System.Drawing.Point(637, 420);
            this.textBox2.Multiline = true;
            this.textBox2.Name = "textBox2";
            this.textBox2.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.textBox2.Size = new System.Drawing.Size(74, 23);
            this.textBox2.TabIndex = 33;
            this.textBox2.Text = "DCR 6-8";
            this.textBox2.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // textBox3
            // 
            this.textBox3.Enabled = false;
            this.textBox3.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textBox3.Location = new System.Drawing.Point(637, 391);
            this.textBox3.Multiline = true;
            this.textBox3.Name = "textBox3";
            this.textBox3.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.textBox3.Size = new System.Drawing.Size(74, 23);
            this.textBox3.TabIndex = 32;
            this.textBox3.Text = "DCR 3-5";
            this.textBox3.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // textBox4
            // 
            this.textBox4.Enabled = false;
            this.textBox4.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textBox4.Location = new System.Drawing.Point(637, 362);
            this.textBox4.Multiline = true;
            this.textBox4.Name = "textBox4";
            this.textBox4.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.textBox4.Size = new System.Drawing.Size(74, 23);
            this.textBox4.TabIndex = 31;
            this.textBox4.Text = "DCR 3-4";
            this.textBox4.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // textBox5
            // 
            this.textBox5.Enabled = false;
            this.textBox5.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textBox5.Location = new System.Drawing.Point(637, 333);
            this.textBox5.Multiline = true;
            this.textBox5.Name = "textBox5";
            this.textBox5.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.textBox5.Size = new System.Drawing.Size(74, 23);
            this.textBox5.TabIndex = 30;
            this.textBox5.Text = "DCR 1-2";
            this.textBox5.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // textBox6
            // 
            this.textBox6.Enabled = false;
            this.textBox6.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textBox6.Location = new System.Drawing.Point(637, 304);
            this.textBox6.Multiline = true;
            this.textBox6.Name = "textBox6";
            this.textBox6.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.textBox6.Size = new System.Drawing.Size(74, 23);
            this.textBox6.TabIndex = 29;
            this.textBox6.Text = "Lk 1-2";
            this.textBox6.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // textBox7
            // 
            this.textBox7.Enabled = false;
            this.textBox7.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textBox7.Location = new System.Drawing.Point(637, 275);
            this.textBox7.Multiline = true;
            this.textBox7.Name = "textBox7";
            this.textBox7.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.textBox7.Size = new System.Drawing.Size(74, 23);
            this.textBox7.TabIndex = 28;
            this.textBox7.Text = "L 1-2";
            this.textBox7.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // textBox8
            // 
            this.textBox8.Enabled = false;
            this.textBox8.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textBox8.Location = new System.Drawing.Point(637, 246);
            this.textBox8.Multiline = true;
            this.textBox8.Name = "textBox8";
            this.textBox8.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.textBox8.Size = new System.Drawing.Size(74, 23);
            this.textBox8.TabIndex = 27;
            this.textBox8.Text = "N 7-8";
            this.textBox8.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // textBox9
            // 
            this.textBox9.Enabled = false;
            this.textBox9.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textBox9.Location = new System.Drawing.Point(637, 217);
            this.textBox9.Multiline = true;
            this.textBox9.Name = "textBox9";
            this.textBox9.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.textBox9.Size = new System.Drawing.Size(74, 23);
            this.textBox9.TabIndex = 26;
            this.textBox9.Text = "N 6-8";
            this.textBox9.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // textBox10
            // 
            this.textBox10.Enabled = false;
            this.textBox10.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textBox10.Location = new System.Drawing.Point(637, 188);
            this.textBox10.Multiline = true;
            this.textBox10.Name = "textBox10";
            this.textBox10.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.textBox10.Size = new System.Drawing.Size(74, 23);
            this.textBox10.TabIndex = 25;
            this.textBox10.Text = "N 3-5";
            this.textBox10.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // textBox11
            // 
            this.textBox11.Enabled = false;
            this.textBox11.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textBox11.Location = new System.Drawing.Point(637, 159);
            this.textBox11.Multiline = true;
            this.textBox11.Name = "textBox11";
            this.textBox11.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.textBox11.Size = new System.Drawing.Size(74, 23);
            this.textBox11.TabIndex = 24;
            this.textBox11.Text = "N 3-4";
            this.textBox11.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // textBox12
            // 
            this.textBox12.Enabled = false;
            this.textBox12.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textBox12.Location = new System.Drawing.Point(637, 130);
            this.textBox12.Multiline = true;
            this.textBox12.Name = "textBox12";
            this.textBox12.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.textBox12.Size = new System.Drawing.Size(74, 23);
            this.textBox12.TabIndex = 23;
            this.textBox12.Text = "N 1-2";
            this.textBox12.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // tbPLCIP
            // 
            this.tbPLCIP.Location = new System.Drawing.Point(51, 314);
            this.tbPLCIP.Name = "tbPLCIP";
            this.tbPLCIP.Size = new System.Drawing.Size(81, 20);
            this.tbPLCIP.TabIndex = 35;
            this.tbPLCIP.Text = "192.168.1.82";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(18, 317);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(27, 13);
            this.label1.TabIndex = 36;
            this.label1.Text = "PLC";
            // 
            // btnStart
            // 
            this.btnStart.Location = new System.Drawing.Point(9, 354);
            this.btnStart.Name = "btnStart";
            this.btnStart.Size = new System.Drawing.Size(135, 39);
            this.btnStart.TabIndex = 37;
            this.btnStart.Text = "Start";
            this.btnStart.UseVisualStyleBackColor = true;
            this.btnStart.Click += new System.EventHandler(this.btnStart_Click);
            // 
            // btnReset
            // 
            this.btnReset.Location = new System.Drawing.Point(9, 399);
            this.btnReset.Name = "btnReset";
            this.btnReset.Size = new System.Drawing.Size(135, 39);
            this.btnReset.TabIndex = 39;
            this.btnReset.Text = "Reset";
            this.btnReset.UseVisualStyleBackColor = true;
            this.btnReset.Click += new System.EventHandler(this.btnReset_Click);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(19, 490);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(18, 13);
            this.label2.TabIndex = 41;
            this.label2.Text = "ID";
            // 
            // tbID
            // 
            this.tbID.Location = new System.Drawing.Point(52, 487);
            this.tbID.Name = "tbID";
            this.tbID.Size = new System.Drawing.Size(81, 20);
            this.tbID.TabIndex = 40;
            this.tbID.Text = "192.168.1.82";
            // 
            // button2
            // 
            this.button2.Location = new System.Drawing.Point(9, 523);
            this.button2.Name = "button2";
            this.button2.Size = new System.Drawing.Size(135, 23);
            this.button2.TabIndex = 42;
            this.button2.Text = "Cylinder Down";
            this.button2.UseVisualStyleBackColor = true;
            this.button2.Click += new System.EventHandler(this.button2_Click_1);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(235, 11);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(43, 13);
            this.label3.TabIndex = 43;
            this.label3.Text = "Status :";
            // 
            // lbStatus
            // 
            this.lbStatus.AutoSize = true;
            this.lbStatus.Location = new System.Drawing.Point(284, 11);
            this.lbStatus.Name = "lbStatus";
            this.lbStatus.Size = new System.Drawing.Size(31, 13);
            this.lbStatus.TabIndex = 44;
            this.lbStatus.Text = "0000";
            // 
            // lbPass
            // 
            this.lbPass.AutoSize = true;
            this.lbPass.Font = new System.Drawing.Font("Microsoft Sans Serif", 26.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbPass.Location = new System.Drawing.Point(647, 46);
            this.lbPass.Name = "lbPass";
            this.lbPass.Size = new System.Drawing.Size(125, 39);
            this.lbPass.TabIndex = 45;
            this.lbPass.Text = "Status ";
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(789, 650);
            this.Controls.Add(this.lbPass);
            this.Controls.Add(this.lbStatus);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.button2);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.tbID);
            this.Controls.Add(this.btnReset);
            this.Controls.Add(this.btnStart);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.tbPLCIP);
            this.Controls.Add(this.textBox1);
            this.Controls.Add(this.textBox2);
            this.Controls.Add(this.textBox3);
            this.Controls.Add(this.textBox4);
            this.Controls.Add(this.textBox5);
            this.Controls.Add(this.textBox6);
            this.Controls.Add(this.textBox7);
            this.Controls.Add(this.textBox8);
            this.Controls.Add(this.textBox9);
            this.Controls.Add(this.textBox10);
            this.Controls.Add(this.textBox11);
            this.Controls.Add(this.textBox12);
            this.Controls.Add(this.textBox_DCR_78);
            this.Controls.Add(this.textBox_DCR_68);
            this.Controls.Add(this.textBox_DCR_35);
            this.Controls.Add(this.textBox_DCR_34);
            this.Controls.Add(this.textBox_DCR_12);
            this.Controls.Add(this.textBox_Lk_12);
            this.Controls.Add(this.textBox_L_12);
            this.Controls.Add(this.textBox_N_78);
            this.Controls.Add(this.textBox_N_68);
            this.Controls.Add(this.textBox_N_35);
            this.Controls.Add(this.textBox_N_34);
            this.Controls.Add(this.textBox_N_12);
            this.Controls.Add(this.btn_ConnectPLC);
            this.Controls.Add(this.buttonSpec);
            this.Controls.Add(this.pictureBox1);
            this.Controls.Add(this.button3);
            this.Controls.Add(this.textBox_result);
            this.Controls.Add(this.buttonTrigFetch);
            this.Controls.Add(this.textBox_console);
            this.Controls.Add(this.button1);
            this.Name = "Form1";
            this.Text = "X-15910-001_Final_Test";
            this.Load += new System.EventHandler(this.Form1_Load);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.IO.Ports.SerialPort serialPort1;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.TextBox textBox_console;
        private System.Windows.Forms.Button buttonTrigFetch;
        private System.Windows.Forms.TextBox textBox_result;
        private System.Windows.Forms.Button button3;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Button buttonSpec;
        private System.Windows.Forms.Button btn_ConnectPLC;
        private System.Windows.Forms.TextBox textBox_N_12;
        private System.Windows.Forms.TextBox textBox_N_34;
        private System.Windows.Forms.TextBox textBox_N_35;
        private System.Windows.Forms.TextBox textBox_N_68;
        private System.Windows.Forms.TextBox textBox_N_78;
        private System.Windows.Forms.TextBox textBox_L_12;
        private System.Windows.Forms.TextBox textBox_Lk_12;
        private System.Windows.Forms.TextBox textBox_DCR_12;
        private System.Windows.Forms.TextBox textBox_DCR_34;
        private System.Windows.Forms.TextBox textBox_DCR_35;
        private System.Windows.Forms.TextBox textBox_DCR_68;
        private System.Windows.Forms.TextBox textBox_DCR_78;
        private System.Windows.Forms.TextBox textBox1;
        private System.Windows.Forms.TextBox textBox2;
        private System.Windows.Forms.TextBox textBox3;
        private System.Windows.Forms.TextBox textBox4;
        private System.Windows.Forms.TextBox textBox5;
        private System.Windows.Forms.TextBox textBox6;
        private System.Windows.Forms.TextBox textBox7;
        private System.Windows.Forms.TextBox textBox8;
        private System.Windows.Forms.TextBox textBox9;
        private System.Windows.Forms.TextBox textBox10;
        private System.Windows.Forms.TextBox textBox11;
        private System.Windows.Forms.TextBox textBox12;
        private System.Windows.Forms.TextBox tbPLCIP;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button btnStart;
        private System.Windows.Forms.Button btnReset;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox tbID;
        private System.Windows.Forms.Button button2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label lbStatus;
        private System.Windows.Forms.Label lbPass;
    }
}

