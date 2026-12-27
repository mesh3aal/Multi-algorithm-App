namespace MultiAlgorithmApplication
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
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            KeyTextBox = new TextBox();
            Decrypt = new Button();
            Encrypt = new Button();
            label4 = new Label();
            CaesarRD = new RadioButton();
            PlayfairRD = new RadioButton();
            UnicodeRD = new RadioButton();
            PlainTextBox = new TextBox();
            ChiperBox = new TextBox();
            CaesarShift = new RadioButton();
            panel1 = new Panel();
            RSA_Alg = new RadioButton();
            Vigenere = new RadioButton();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point);
            label1.Location = new Point(224, 25);
            label1.Margin = new Padding(4, 0, 4, 0);
            label1.Name = "label1";
            label1.Size = new Size(99, 28);
            label1.TabIndex = 0;
            label1.Text = "PlainText";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point);
            label2.Location = new Point(224, 301);
            label2.Margin = new Padding(4, 0, 4, 0);
            label2.Name = "label2";
            label2.Size = new Size(113, 28);
            label2.TabIndex = 3;
            label2.Text = "CipherText";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point);
            label3.Location = new Point(260, 588);
            label3.Margin = new Padding(4, 0, 4, 0);
            label3.Name = "label3";
            label3.Size = new Size(47, 28);
            label3.TabIndex = 5;
            label3.Text = "Key";
            // 
            // KeyTextBox
            // 
            KeyTextBox.Location = new Point(76, 619);
            KeyTextBox.Name = "KeyTextBox";
            KeyTextBox.Size = new Size(393, 34);
            KeyTextBox.TabIndex = 6;
            KeyTextBox.KeyPress += textBox3_KeyPress;
            // 
            // Decrypt
            // 
            Decrypt.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point);
            Decrypt.Location = new Point(134, 683);
            Decrypt.Name = "Decrypt";
            Decrypt.Size = new Size(103, 40);
            Decrypt.TabIndex = 8;
            Decrypt.Text = "Decrypt";
            Decrypt.UseVisualStyleBackColor = true;
            Decrypt.Click += Decrypt_Click;
            // 
            // Encrypt
            // 
            Encrypt.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point);
            Encrypt.Location = new Point(275, 683);
            Encrypt.Name = "Encrypt";
            Encrypt.Size = new Size(103, 40);
            Encrypt.TabIndex = 9;
            Encrypt.Text = "Encrypt";
            Encrypt.UseVisualStyleBackColor = true;
            Encrypt.Click += Encrypt_Click;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 16.2F, FontStyle.Bold, GraphicsUnit.Point);
            label4.Location = new Point(789, 15);
            label4.Margin = new Padding(4, 0, 4, 0);
            label4.Name = "label4";
            label4.Size = new Size(152, 38);
            label4.TabIndex = 10;
            label4.Text = "Algorithm";
            // 
            // CaesarRD
            // 
            CaesarRD.AutoSize = true;
            CaesarRD.Location = new Point(18, 18);
            CaesarRD.Name = "CaesarRD";
            CaesarRD.Size = new Size(90, 32);
            CaesarRD.TabIndex = 11;
            CaesarRD.TabStop = true;
            CaesarRD.Text = "Caesar";
            CaesarRD.UseVisualStyleBackColor = true;
            CaesarRD.CheckedChanged += radioButton1_CheckedChanged;
            // 
            // PlayfairRD
            // 
            PlayfairRD.AutoSize = true;
            PlayfairRD.Location = new Point(270, 18);
            PlayfairRD.Name = "PlayfairRD";
            PlayfairRD.Size = new Size(97, 32);
            PlayfairRD.TabIndex = 12;
            PlayfairRD.TabStop = true;
            PlayfairRD.Text = "Playfair";
            PlayfairRD.UseVisualStyleBackColor = true;
            PlayfairRD.CheckedChanged += radioButton2_CheckedChanged;
            // 
            // UnicodeRD
            // 
            UnicodeRD.AutoSize = true;
            UnicodeRD.Location = new Point(510, 18);
            UnicodeRD.Name = "UnicodeRD";
            UnicodeRD.Size = new Size(106, 32);
            UnicodeRD.TabIndex = 13;
            UnicodeRD.TabStop = true;
            UnicodeRD.Text = "Unicode";
            UnicodeRD.UseVisualStyleBackColor = true;
            UnicodeRD.CheckedChanged += radioButton3_CheckedChanged;
            // 
            // PlainTextBox
            // 
            PlainTextBox.Location = new Point(76, 56);
            PlainTextBox.Multiline = true;
            PlainTextBox.Name = "PlainTextBox";
            PlainTextBox.Size = new Size(417, 233);
            PlainTextBox.TabIndex = 14;
            // 
            // ChiperBox
            // 
            ChiperBox.Location = new Point(76, 338);
            ChiperBox.Multiline = true;
            ChiperBox.Name = "ChiperBox";
            ChiperBox.Size = new Size(417, 229);
            ChiperBox.TabIndex = 15;
            // 
            // CaesarShift
            // 
            CaesarShift.AutoSize = true;
            CaesarShift.Location = new Point(18, 79);
            CaesarShift.Name = "CaesarShift";
            CaesarShift.Size = new Size(130, 32);
            CaesarShift.TabIndex = 16;
            CaesarShift.TabStop = true;
            CaesarShift.Text = "CaesarShift";
            CaesarShift.UseVisualStyleBackColor = true;
            CaesarShift.CheckedChanged += CaesarShift_CheckedChanged;
            // 
            // panel1
            // 
            panel1.BorderStyle = BorderStyle.FixedSingle;
            panel1.Controls.Add(RSA_Alg);
            panel1.Controls.Add(Vigenere);
            panel1.Controls.Add(CaesarRD);
            panel1.Controls.Add(CaesarShift);
            panel1.Controls.Add(PlayfairRD);
            panel1.Controls.Add(UnicodeRD);
            panel1.Location = new Point(518, 59);
            panel1.Name = "panel1";
            panel1.Size = new Size(641, 594);
            panel1.TabIndex = 17;
            // 
            // RSA_Alg
            // 
            RSA_Alg.AutoSize = true;
            RSA_Alg.Location = new Point(510, 79);
            RSA_Alg.Name = "RSA_Alg";
            RSA_Alg.Size = new Size(69, 32);
            RSA_Alg.TabIndex = 18;
            RSA_Alg.TabStop = true;
            RSA_Alg.Text = "RSA";
            RSA_Alg.UseVisualStyleBackColor = true;
            RSA_Alg.CheckedChanged += RSA_Alg_CheckedChanged;
            // 
            // Vigenere
            // 
            Vigenere.AutoSize = true;
            Vigenere.Location = new Point(270, 79);
            Vigenere.Name = "Vigenere";
            Vigenere.Size = new Size(110, 32);
            Vigenere.TabIndex = 17;
            Vigenere.TabStop = true;
            Vigenere.Text = "Vigenère";
            Vigenere.UseVisualStyleBackColor = true;
            Vigenere.CheckedChanged += Vigenere_CheckedChanged;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(11F, 28F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Gainsboro;
            ClientSize = new Size(1192, 741);
            Controls.Add(panel1);
            Controls.Add(ChiperBox);
            Controls.Add(PlainTextBox);
            Controls.Add(label4);
            Controls.Add(Encrypt);
            Controls.Add(Decrypt);
            Controls.Add(KeyTextBox);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point);
            Margin = new Padding(4);
            Name = "Form1";
            Text = "Form1";
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private RichTextBox richTextBox1;
        private RichTextBox richTextBox2;
        private Label label2;
        private Label label3;
        private TextBox KeyTextBox;
        private Button Decrypt;
        private Button Encrypt;
        private Label label4;
        private RadioButton CaesarRD;
        private RadioButton PlayfairRD;
        private RadioButton UnicodeRD;
        private TextBox PlainTextBox;
        private TextBox ChiperBox;
        private RadioButton CaesarShift;
        private Panel panel1;
        private RadioButton Vigenere;
        private RadioButton RSA_Alg;
    }
}
