namespace CS_Scientific_Calculator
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
            btnBS = new Button();
            txtResult = new TextBox();
            btnClearEntry = new Button();
            btnClear = new Button();
            btnPM = new Button();
            btnAdd = new Button();
            btn9 = new Button();
            btn8 = new Button();
            btn7 = new Button();
            btnMult = new Button();
            btn3 = new Button();
            btn2 = new Button();
            btn1 = new Button();
            btnSub = new Button();
            btn6 = new Button();
            btn5 = new Button();
            btn4 = new Button();
            btnDiv = new Button();
            btnEquals = new Button();
            btnDot = new Button();
            btn0 = new Button();
            menuStrip2 = new MenuStrip();
            fileToolStripMenuItem1 = new ToolStripMenuItem();
            standardToolStripMenuItem1 = new ToolStripMenuItem();
            scientifcToolStripMenuItem = new ToolStripMenuItem();
            exitToolStripMenuItem1 = new ToolStripMenuItem();
            btnPi = new Button();
            btnLog = new Button();
            btnx2 = new Button();
            btnSqrt = new Button();
            btnx3 = new Button();
            btnDec = new Button();
            btnSin = new Button();
            btnSinh = new Button();
            btn1x = new Button();
            btnBin = new Button();
            btnCos = new Button();
            btnCosh = new Button();
            btnlnx = new Button();
            btnHex = new Button();
            btnTan = new Button();
            btnTanh = new Button();
            btnPer = new Button();
            btnOct = new Button();
            btnMod = new Button();
            btnExp = new Button();
            menuStrip2.SuspendLayout();
            SuspendLayout();
            // 
            // btnBS
            // 
            btnBS.BackColor = Color.FromArgb(58, 58, 60);
            btnBS.Font = new Font("Wingdings", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 2);
            btnBS.ForeColor = SystemColors.ControlLightLight;
            btnBS.Location = new Point(25, 94);
            btnBS.Name = "btnBS";
            btnBS.Size = new Size(80, 74);
            btnBS.TabIndex = 0;
            btnBS.Text = " ";
            btnBS.TextAlign = ContentAlignment.MiddleLeft;
            btnBS.UseVisualStyleBackColor = false;
            btnBS.Click += btnBS_Click;
            // 
            // txtResult
            // 
            txtResult.BackColor = Color.FromArgb(0, 64, 64);
            txtResult.Font = new Font("Microsoft Sans Serif", 15.75F, FontStyle.Bold);
            txtResult.ForeColor = SystemColors.ControlLightLight;
            txtResult.Location = new Point(25, 37);
            txtResult.Multiline = true;
            txtResult.Name = "txtResult";
            txtResult.Size = new Size(816, 37);
            txtResult.TabIndex = 1;
            txtResult.TextAlign = HorizontalAlignment.Right;
            // 
            // btnClearEntry
            // 
            btnClearEntry.BackColor = Color.FromArgb(58, 58, 60);
            btnClearEntry.Font = new Font("Microsoft Sans Serif", 15.75F, FontStyle.Bold);
            btnClearEntry.ForeColor = SystemColors.ControlLightLight;
            btnClearEntry.Location = new Point(125, 94);
            btnClearEntry.Name = "btnClearEntry";
            btnClearEntry.Size = new Size(80, 74);
            btnClearEntry.TabIndex = 2;
            btnClearEntry.Text = "CE";
            btnClearEntry.UseVisualStyleBackColor = false;
            btnClearEntry.Click += btnClearEntry_Click;
            // 
            // btnClear
            // 
            btnClear.BackColor = Color.FromArgb(58, 58, 60);
            btnClear.Font = new Font("Microsoft Sans Serif", 15.75F, FontStyle.Bold);
            btnClear.ForeColor = SystemColors.ControlLightLight;
            btnClear.Location = new Point(222, 94);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(80, 74);
            btnClear.TabIndex = 3;
            btnClear.Text = "C";
            btnClear.UseVisualStyleBackColor = false;
            btnClear.Click += btnClear_Click;
            // 
            // btnPM
            // 
            btnPM.BackColor = Color.SteelBlue;
            btnPM.Font = new Font("Microsoft Sans Serif", 15.75F, FontStyle.Bold);
            btnPM.ForeColor = Color.Aqua;
            btnPM.Location = new Point(321, 94);
            btnPM.Name = "btnPM";
            btnPM.Size = new Size(80, 74);
            btnPM.TabIndex = 4;
            btnPM.Text = " ±";
            btnPM.UseVisualStyleBackColor = false;
            btnPM.Click += btnPM_Click;
            // 
            // btnAdd
            // 
            btnAdd.BackColor = Color.FromArgb(58, 58, 60);
            btnAdd.Font = new Font("Microsoft Sans Serif", 15.75F, FontStyle.Bold);
            btnAdd.ForeColor = Color.Aqua;
            btnAdd.Location = new Point(321, 185);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(80, 74);
            btnAdd.TabIndex = 8;
            btnAdd.Text = "+";
            btnAdd.UseVisualStyleBackColor = false;
            btnAdd.Click += NumberOper;
            // 
            // btn9
            // 
            btn9.BackColor = Color.FromArgb(44, 44, 46);
            btn9.Font = new Font("Microsoft Sans Serif", 15.75F, FontStyle.Bold);
            btn9.ForeColor = Color.White;
            btn9.Location = new Point(222, 185);
            btn9.Name = "btn9";
            btn9.Size = new Size(80, 74);
            btn9.TabIndex = 7;
            btn9.Text = " 9";
            btn9.UseVisualStyleBackColor = false;
            btn9.Click += EnterNumbers;
            // 
            // btn8
            // 
            btn8.BackColor = Color.FromArgb(44, 44, 46);
            btn8.Font = new Font("Microsoft Sans Serif", 15.75F, FontStyle.Bold);
            btn8.ForeColor = Color.White;
            btn8.Location = new Point(125, 185);
            btn8.Name = "btn8";
            btn8.Size = new Size(80, 74);
            btn8.TabIndex = 6;
            btn8.Text = "8";
            btn8.UseVisualStyleBackColor = false;
            btn8.Click += EnterNumbers;
            // 
            // btn7
            // 
            btn7.BackColor = Color.FromArgb(44, 44, 46);
            btn7.Font = new Font("Microsoft Sans Serif", 15.75F, FontStyle.Bold);
            btn7.ForeColor = Color.White;
            btn7.Location = new Point(25, 185);
            btn7.Name = "btn7";
            btn7.Size = new Size(80, 74);
            btn7.TabIndex = 5;
            btn7.Text = " 7";
            btn7.UseVisualStyleBackColor = false;
            btn7.Click += EnterNumbers;
            // 
            // btnMult
            // 
            btnMult.BackColor = Color.FromArgb(58, 58, 60);
            btnMult.Font = new Font("Microsoft Sans Serif", 15.75F, FontStyle.Bold);
            btnMult.ForeColor = Color.Aqua;
            btnMult.Location = new Point(321, 369);
            btnMult.Name = "btnMult";
            btnMult.Size = new Size(80, 74);
            btnMult.TabIndex = 16;
            btnMult.Text = "*";
            btnMult.UseVisualStyleBackColor = false;
            btnMult.Click += NumberOper;
            // 
            // btn3
            // 
            btn3.BackColor = Color.FromArgb(44, 44, 46);
            btn3.Font = new Font("Microsoft Sans Serif", 15.75F, FontStyle.Bold);
            btn3.ForeColor = Color.White;
            btn3.Location = new Point(222, 369);
            btn3.Name = "btn3";
            btn3.Size = new Size(80, 74);
            btn3.TabIndex = 15;
            btn3.Text = "3";
            btn3.UseVisualStyleBackColor = false;
            btn3.Click += EnterNumbers;
            // 
            // btn2
            // 
            btn2.BackColor = Color.FromArgb(44, 44, 46);
            btn2.Font = new Font("Microsoft Sans Serif", 15.75F, FontStyle.Bold);
            btn2.ForeColor = Color.White;
            btn2.Location = new Point(125, 369);
            btn2.Name = "btn2";
            btn2.Size = new Size(80, 74);
            btn2.TabIndex = 14;
            btn2.Text = "2";
            btn2.UseVisualStyleBackColor = false;
            btn2.Click += EnterNumbers;
            // 
            // btn1
            // 
            btn1.BackColor = Color.FromArgb(44, 44, 46);
            btn1.Font = new Font("Microsoft Sans Serif", 15.75F, FontStyle.Bold);
            btn1.ForeColor = Color.White;
            btn1.Location = new Point(25, 369);
            btn1.Name = "btn1";
            btn1.Size = new Size(80, 74);
            btn1.TabIndex = 13;
            btn1.Text = "1";
            btn1.UseVisualStyleBackColor = false;
            btn1.Click += EnterNumbers;
            // 
            // btnSub
            // 
            btnSub.BackColor = Color.FromArgb(58, 58, 60);
            btnSub.Font = new Font("Microsoft Sans Serif", 15.75F, FontStyle.Bold);
            btnSub.ForeColor = Color.Aqua;
            btnSub.Location = new Point(321, 278);
            btnSub.Name = "btnSub";
            btnSub.Size = new Size(80, 74);
            btnSub.TabIndex = 12;
            btnSub.Text = "-";
            btnSub.UseVisualStyleBackColor = false;
            btnSub.Click += NumberOper;
            // 
            // btn6
            // 
            btn6.BackColor = Color.FromArgb(44, 44, 46);
            btn6.Font = new Font("Microsoft Sans Serif", 15.75F, FontStyle.Bold);
            btn6.ForeColor = Color.White;
            btn6.Location = new Point(222, 278);
            btn6.Name = "btn6";
            btn6.Size = new Size(80, 74);
            btn6.TabIndex = 11;
            btn6.Text = "6";
            btn6.UseVisualStyleBackColor = false;
            btn6.Click += EnterNumbers;
            // 
            // btn5
            // 
            btn5.BackColor = Color.FromArgb(44, 44, 46);
            btn5.Font = new Font("Microsoft Sans Serif", 15.75F, FontStyle.Bold);
            btn5.ForeColor = Color.White;
            btn5.Location = new Point(125, 278);
            btn5.Name = "btn5";
            btn5.Size = new Size(80, 74);
            btn5.TabIndex = 10;
            btn5.Text = "5";
            btn5.UseVisualStyleBackColor = false;
            btn5.Click += EnterNumbers;
            // 
            // btn4
            // 
            btn4.BackColor = Color.FromArgb(44, 44, 46);
            btn4.Font = new Font("Microsoft Sans Serif", 15.75F, FontStyle.Bold);
            btn4.ForeColor = Color.White;
            btn4.Location = new Point(25, 278);
            btn4.Name = "btn4";
            btn4.Size = new Size(80, 74);
            btn4.TabIndex = 9;
            btn4.Text = "4";
            btn4.UseVisualStyleBackColor = false;
            btn4.Click += EnterNumbers;
            // 
            // btnDiv
            // 
            btnDiv.BackColor = Color.FromArgb(58, 58, 60);
            btnDiv.Font = new Font("Microsoft Sans Serif", 15.75F, FontStyle.Bold);
            btnDiv.ForeColor = Color.Aqua;
            btnDiv.Location = new Point(321, 461);
            btnDiv.Name = "btnDiv";
            btnDiv.Size = new Size(80, 74);
            btnDiv.TabIndex = 20;
            btnDiv.Text = "/";
            btnDiv.UseVisualStyleBackColor = false;
            btnDiv.Click += NumberOper;
            // 
            // btnEquals
            // 
            btnEquals.BackColor = Color.Sienna;
            btnEquals.Font = new Font("Microsoft Sans Serif", 15.75F, FontStyle.Bold);
            btnEquals.ForeColor = SystemColors.HighlightText;
            btnEquals.Location = new Point(222, 461);
            btnEquals.Name = "btnEquals";
            btnEquals.Size = new Size(80, 74);
            btnEquals.TabIndex = 19;
            btnEquals.Text = "=";
            btnEquals.UseVisualStyleBackColor = false;
            btnEquals.Click += btnEquals_Click;
            // 
            // btnDot
            // 
            btnDot.BackColor = Color.FromArgb(44, 44, 46);
            btnDot.Font = new Font("Microsoft Sans Serif", 15.75F, FontStyle.Bold);
            btnDot.ForeColor = Color.White;
            btnDot.Location = new Point(125, 461);
            btnDot.Name = "btnDot";
            btnDot.Size = new Size(80, 74);
            btnDot.TabIndex = 18;
            btnDot.Text = ".";
            btnDot.UseVisualStyleBackColor = false;
            btnDot.Click += EnterNumbers;
            // 
            // btn0
            // 
            btn0.BackColor = Color.FromArgb(44, 44, 46);
            btn0.Font = new Font("Microsoft Sans Serif", 15.75F, FontStyle.Bold);
            btn0.ForeColor = Color.White;
            btn0.Location = new Point(25, 461);
            btn0.Name = "btn0";
            btn0.Size = new Size(80, 74);
            btn0.TabIndex = 17;
            btn0.Text = "0";
            btn0.UseVisualStyleBackColor = false;
            btn0.Click += EnterNumbers;
            // 
            // menuStrip2
            // 
            menuStrip2.BackColor = Color.FromArgb(28, 28, 30);
            menuStrip2.Items.AddRange(new ToolStripItem[] { fileToolStripMenuItem1 });
            menuStrip2.Location = new Point(0, 0);
            menuStrip2.Name = "menuStrip2";
            menuStrip2.Size = new Size(871, 24);
            menuStrip2.TabIndex = 22;
            menuStrip2.Text = "menuStrip2";
            // 
            // fileToolStripMenuItem1
            // 
            fileToolStripMenuItem1.BackColor = Color.FromArgb(28, 28, 30);
            fileToolStripMenuItem1.DropDownItems.AddRange(new ToolStripItem[] { standardToolStripMenuItem1, scientifcToolStripMenuItem, exitToolStripMenuItem1 });
            fileToolStripMenuItem1.ForeColor = Color.White;
            fileToolStripMenuItem1.Name = "fileToolStripMenuItem1";
            fileToolStripMenuItem1.Size = new Size(37, 20);
            fileToolStripMenuItem1.Text = "File";
            // 
            // standardToolStripMenuItem1
            // 
            standardToolStripMenuItem1.Name = "standardToolStripMenuItem1";
            standardToolStripMenuItem1.Size = new Size(121, 22);
            standardToolStripMenuItem1.Text = "Standard";
            standardToolStripMenuItem1.Click += standardToolStripMenuItem1_Click;
            // 
            // scientifcToolStripMenuItem
            // 
            scientifcToolStripMenuItem.Name = "scientifcToolStripMenuItem";
            scientifcToolStripMenuItem.Size = new Size(121, 22);
            scientifcToolStripMenuItem.Text = "Scientifc";
            scientifcToolStripMenuItem.Click += scientifcToolStripMenuItem_Click;
            // 
            // exitToolStripMenuItem1
            // 
            exitToolStripMenuItem1.Name = "exitToolStripMenuItem1";
            exitToolStripMenuItem1.Size = new Size(121, 22);
            exitToolStripMenuItem1.Text = "Exit";
            exitToolStripMenuItem1.Click += exitToolStripMenuItem1_Click;
            // 
            // btnPi
            // 
            btnPi.BackColor = Color.FromArgb(44, 44, 46);
            btnPi.Font = new Font("Centaur", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnPi.ForeColor = Color.White;
            btnPi.Location = new Point(464, 94);
            btnPi.Name = "btnPi";
            btnPi.Size = new Size(80, 74);
            btnPi.TabIndex = 23;
            btnPi.Text = "π";
            btnPi.UseVisualStyleBackColor = false;
            btnPi.Click += btnPi_Click;
            // 
            // btnLog
            // 
            btnLog.BackColor = Color.FromArgb(44, 44, 46);
            btnLog.Font = new Font("Microsoft Sans Serif", 15.75F, FontStyle.Bold);
            btnLog.ForeColor = Color.White;
            btnLog.Location = new Point(561, 94);
            btnLog.Name = "btnLog";
            btnLog.Size = new Size(80, 74);
            btnLog.TabIndex = 24;
            btnLog.Text = "Log";
            btnLog.UseVisualStyleBackColor = false;
            btnLog.Click += btnLog_Click;
            // 
            // btnx2
            // 
            btnx2.BackColor = Color.FromArgb(44, 44, 46);
            btnx2.Font = new Font("Microsoft Sans Serif", 15.75F, FontStyle.Bold);
            btnx2.ForeColor = Color.White;
            btnx2.Location = new Point(761, 94);
            btnx2.Name = "btnx2";
            btnx2.Size = new Size(80, 74);
            btnx2.TabIndex = 26;
            btnx2.Text = "x²";
            btnx2.UseVisualStyleBackColor = false;
            btnx2.Click += btnx2_Click;
            // 
            // btnSqrt
            // 
            btnSqrt.BackColor = Color.FromArgb(44, 44, 46);
            btnSqrt.Font = new Font("Microsoft Sans Serif", 15.75F, FontStyle.Bold);
            btnSqrt.ForeColor = Color.White;
            btnSqrt.Location = new Point(664, 94);
            btnSqrt.Name = "btnSqrt";
            btnSqrt.Size = new Size(80, 74);
            btnSqrt.TabIndex = 25;
            btnSqrt.Text = "Sqrt";
            btnSqrt.UseVisualStyleBackColor = false;
            btnSqrt.Click += btnSqrt_Click;
            // 
            // btnx3
            // 
            btnx3.BackColor = Color.FromArgb(44, 44, 46);
            btnx3.Font = new Font("Microsoft Sans Serif", 15.75F, FontStyle.Bold);
            btnx3.ForeColor = Color.White;
            btnx3.Location = new Point(761, 185);
            btnx3.Name = "btnx3";
            btnx3.Size = new Size(80, 74);
            btnx3.TabIndex = 30;
            btnx3.Text = "x³";
            btnx3.UseVisualStyleBackColor = false;
            btnx3.Click += btnx3_Click;
            // 
            // btnDec
            // 
            btnDec.BackColor = Color.FromArgb(44, 44, 46);
            btnDec.Font = new Font("Microsoft Sans Serif", 15.75F, FontStyle.Bold);
            btnDec.ForeColor = Color.White;
            btnDec.Location = new Point(664, 185);
            btnDec.Name = "btnDec";
            btnDec.Size = new Size(80, 74);
            btnDec.TabIndex = 29;
            btnDec.Text = "Dec";
            btnDec.UseVisualStyleBackColor = false;
            btnDec.Click += btnDec_Click;
            // 
            // btnSin
            // 
            btnSin.BackColor = Color.FromArgb(44, 44, 46);
            btnSin.Font = new Font("Microsoft Sans Serif", 15.75F, FontStyle.Bold);
            btnSin.ForeColor = Color.White;
            btnSin.Location = new Point(561, 185);
            btnSin.Name = "btnSin";
            btnSin.Size = new Size(80, 74);
            btnSin.TabIndex = 28;
            btnSin.Text = "Sin";
            btnSin.UseVisualStyleBackColor = false;
            btnSin.Click += btnSin_Click;
            // 
            // btnSinh
            // 
            btnSinh.BackColor = Color.FromArgb(44, 44, 46);
            btnSinh.Font = new Font("Microsoft Sans Serif", 15.75F, FontStyle.Bold);
            btnSinh.ForeColor = Color.White;
            btnSinh.Location = new Point(464, 185);
            btnSinh.Name = "btnSinh";
            btnSinh.Size = new Size(80, 74);
            btnSinh.TabIndex = 27;
            btnSinh.Text = "Sinh";
            btnSinh.UseVisualStyleBackColor = false;
            btnSinh.Click += btnSinh_Click;
            // 
            // btn1x
            // 
            btn1x.BackColor = Color.FromArgb(44, 44, 46);
            btn1x.Font = new Font("Microsoft Sans Serif", 15.75F, FontStyle.Bold);
            btn1x.ForeColor = Color.White;
            btn1x.Location = new Point(761, 278);
            btn1x.Name = "btn1x";
            btn1x.Size = new Size(80, 74);
            btn1x.TabIndex = 34;
            btn1x.Text = " 1/x";
            btn1x.UseVisualStyleBackColor = false;
            btn1x.Click += btn1x_Click;
            // 
            // btnBin
            // 
            btnBin.BackColor = Color.FromArgb(44, 44, 46);
            btnBin.Font = new Font("Microsoft Sans Serif", 15.75F, FontStyle.Bold);
            btnBin.ForeColor = Color.White;
            btnBin.Location = new Point(664, 278);
            btnBin.Name = "btnBin";
            btnBin.Size = new Size(80, 74);
            btnBin.TabIndex = 33;
            btnBin.Text = "Bin";
            btnBin.UseVisualStyleBackColor = false;
            btnBin.Click += btnBin_Click;
            // 
            // btnCos
            // 
            btnCos.BackColor = Color.FromArgb(44, 44, 46);
            btnCos.Font = new Font("Microsoft Sans Serif", 15.75F, FontStyle.Bold);
            btnCos.ForeColor = Color.White;
            btnCos.Location = new Point(561, 278);
            btnCos.Name = "btnCos";
            btnCos.Size = new Size(80, 74);
            btnCos.TabIndex = 32;
            btnCos.Text = " Cos";
            btnCos.UseVisualStyleBackColor = false;
            btnCos.Click += btnCos_Click;
            // 
            // btnCosh
            // 
            btnCosh.BackColor = Color.FromArgb(44, 44, 46);
            btnCosh.Font = new Font("Microsoft Sans Serif", 15.75F, FontStyle.Bold);
            btnCosh.ForeColor = Color.White;
            btnCosh.Location = new Point(464, 278);
            btnCosh.Name = "btnCosh";
            btnCosh.Size = new Size(80, 74);
            btnCosh.TabIndex = 31;
            btnCosh.Text = "Cosh";
            btnCosh.UseVisualStyleBackColor = false;
            btnCosh.Click += btnCosh_Click;
            // 
            // btnlnx
            // 
            btnlnx.BackColor = Color.FromArgb(44, 44, 46);
            btnlnx.Font = new Font("Microsoft Sans Serif", 15.75F, FontStyle.Bold);
            btnlnx.ForeColor = Color.White;
            btnlnx.Location = new Point(761, 369);
            btnlnx.Name = "btnlnx";
            btnlnx.Size = new Size(80, 74);
            btnlnx.TabIndex = 38;
            btnlnx.Text = " In x";
            btnlnx.UseVisualStyleBackColor = false;
            btnlnx.Click += btnlnx_Click;
            // 
            // btnHex
            // 
            btnHex.BackColor = Color.FromArgb(44, 44, 46);
            btnHex.Font = new Font("Microsoft Sans Serif", 15.75F, FontStyle.Bold);
            btnHex.ForeColor = Color.White;
            btnHex.Location = new Point(664, 369);
            btnHex.Name = "btnHex";
            btnHex.Size = new Size(80, 74);
            btnHex.TabIndex = 37;
            btnHex.Text = "Hex";
            btnHex.UseVisualStyleBackColor = false;
            btnHex.Click += btnHex_Click;
            // 
            // btnTan
            // 
            btnTan.BackColor = Color.FromArgb(44, 44, 46);
            btnTan.Font = new Font("Microsoft Sans Serif", 15.75F, FontStyle.Bold);
            btnTan.ForeColor = Color.White;
            btnTan.Location = new Point(561, 369);
            btnTan.Name = "btnTan";
            btnTan.Size = new Size(80, 74);
            btnTan.TabIndex = 36;
            btnTan.Text = "Tan";
            btnTan.UseVisualStyleBackColor = false;
            btnTan.Click += btnTan_Click;
            // 
            // btnTanh
            // 
            btnTanh.BackColor = Color.FromArgb(44, 44, 46);
            btnTanh.Font = new Font("Microsoft Sans Serif", 15.75F, FontStyle.Bold);
            btnTanh.ForeColor = Color.White;
            btnTanh.Location = new Point(464, 369);
            btnTanh.Name = "btnTanh";
            btnTanh.Size = new Size(80, 74);
            btnTanh.TabIndex = 35;
            btnTanh.Text = "Tanh";
            btnTanh.UseVisualStyleBackColor = false;
            btnTanh.Click += btnTanh_Click;
            // 
            // btnPer
            // 
            btnPer.BackColor = Color.FromArgb(44, 44, 46);
            btnPer.Font = new Font("Microsoft Sans Serif", 15.75F, FontStyle.Bold);
            btnPer.ForeColor = Color.White;
            btnPer.Location = new Point(761, 461);
            btnPer.Name = "btnPer";
            btnPer.Size = new Size(80, 74);
            btnPer.TabIndex = 42;
            btnPer.Text = "%";
            btnPer.UseVisualStyleBackColor = false;
            btnPer.Click += btnPer_Click;
            // 
            // btnOct
            // 
            btnOct.BackColor = Color.FromArgb(44, 44, 46);
            btnOct.Font = new Font("Microsoft Sans Serif", 15.75F, FontStyle.Bold);
            btnOct.ForeColor = Color.White;
            btnOct.Location = new Point(664, 461);
            btnOct.Name = "btnOct";
            btnOct.Size = new Size(80, 74);
            btnOct.TabIndex = 41;
            btnOct.Text = "Oct";
            btnOct.UseVisualStyleBackColor = false;
            btnOct.Click += btnOct_Click;
            // 
            // btnMod
            // 
            btnMod.BackColor = Color.FromArgb(44, 44, 46);
            btnMod.Font = new Font("Microsoft Sans Serif", 15.75F, FontStyle.Bold);
            btnMod.ForeColor = Color.White;
            btnMod.Location = new Point(561, 461);
            btnMod.Name = "btnMod";
            btnMod.Size = new Size(80, 74);
            btnMod.TabIndex = 40;
            btnMod.Text = "Mod";
            btnMod.UseVisualStyleBackColor = false;
            btnMod.AutoSizeChanged += NumberOper;
            // 
            // btnExp
            // 
            btnExp.BackColor = Color.FromArgb(44, 44, 46);
            btnExp.Font = new Font("Microsoft Sans Serif", 15.75F, FontStyle.Bold);
            btnExp.ForeColor = Color.White;
            btnExp.Location = new Point(464, 461);
            btnExp.Name = "btnExp";
            btnExp.Size = new Size(80, 74);
            btnExp.TabIndex = 39;
            btnExp.Text = "Exp";
            btnExp.UseVisualStyleBackColor = false;
            btnExp.AutoSizeChanged += NumberOper;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(18, 18, 18);
            ClientSize = new Size(871, 550);
            Controls.Add(btnPer);
            Controls.Add(btnOct);
            Controls.Add(btnMod);
            Controls.Add(btnExp);
            Controls.Add(btnlnx);
            Controls.Add(btnHex);
            Controls.Add(btnTan);
            Controls.Add(btnTanh);
            Controls.Add(btn1x);
            Controls.Add(btnBin);
            Controls.Add(btnCos);
            Controls.Add(btnCosh);
            Controls.Add(btnx3);
            Controls.Add(btnDec);
            Controls.Add(btnSin);
            Controls.Add(btnSinh);
            Controls.Add(btnx2);
            Controls.Add(btnSqrt);
            Controls.Add(btnLog);
            Controls.Add(btnPi);
            Controls.Add(btnDiv);
            Controls.Add(btnEquals);
            Controls.Add(btnDot);
            Controls.Add(btn0);
            Controls.Add(btnMult);
            Controls.Add(btn3);
            Controls.Add(btn2);
            Controls.Add(btn1);
            Controls.Add(btnSub);
            Controls.Add(btn6);
            Controls.Add(btn5);
            Controls.Add(btn4);
            Controls.Add(btnAdd);
            Controls.Add(btn9);
            Controls.Add(btn8);
            Controls.Add(btn7);
            Controls.Add(btnPM);
            Controls.Add(btnClear);
            Controls.Add(btnClearEntry);
            Controls.Add(txtResult);
            Controls.Add(btnBS);
            Controls.Add(menuStrip2);
            ForeColor = Color.White;
            Name = "Form1";
            Text = "Calculator.NET";
            Load += Form1_Load;
            menuStrip2.ResumeLayout(false);
            menuStrip2.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnBS;
        private TextBox txtResult;
        private Button btnClearEntry;
        private Button btnClear;
        private Button btnPM;
        private Button btnAdd;
        private Button btn9;
        private Button btn8;
        private Button btn7;
        private Button btnMult;
        private Button btn3;
        private Button btn2;
        private Button btn1;
        private Button btnSub;
        private Button btn6;
        private Button btn5;
        private Button btn4;
        private Button btnDiv;
        private Button btnEquals;
        private Button btnDot;
        private Button btn0;
        private MenuStrip menuStrip2;
        private Button btnPi;
        private Button btnLog;
        private Button btnx2;
        private Button btnSqrt;
        private Button btnx3;
        private Button btnDec;
        private Button btnSin;
        private Button btnSinh;
        private Button btn1x;
        private Button btnBin;
        private Button btnCos;
        private Button btnCosh;
        private Button btnlnx;
        private Button btnHex;
        private Button btnTan;
        private Button btnTanh;
        private Button btnPer;
        private Button btnOct;
        private Button btnMod;
        private Button btnExp;
        private ToolStripMenuItem fileToolStripMenuItem1;
        private ToolStripMenuItem standardToolStripMenuItem1;
        private ToolStripMenuItem scientifcToolStripMenuItem;
        private ToolStripMenuItem exitToolStripMenuItem1;
    }
}
