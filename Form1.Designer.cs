namespace BBTexter2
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
            this.CodePageComboBox = new System.Windows.Forms.ComboBox();
            this.label3 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.panel1 = new System.Windows.Forms.Panel();
            this.splitContainer1 = new System.Windows.Forms.SplitContainer();
            this.splitContainer3 = new System.Windows.Forms.SplitContainer();
            this.EncodedByteNumber = new System.Windows.Forms.TextBox();
            this.label6 = new System.Windows.Forms.Label();
            this.LockDecoder = new System.Windows.Forms.CheckBox();
            this.EncodedBox = new System.Windows.Forms.PictureBox();
            this.TestEncodedHex = new System.Windows.Forms.Button();
            this.EncodedHex = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.DecodedByteNo = new System.Windows.Forms.TextBox();
            this.DecodedBox = new System.Windows.Forms.PictureBox();
            this.TestDecodedHex = new System.Windows.Forms.Button();
            this.DecodedHex = new System.Windows.Forms.TextBox();
            this.label8 = new System.Windows.Forms.Label();
            this.NumberOfChar = new System.Windows.Forms.TextBox();
            this.TextBox = new System.Windows.Forms.PictureBox();
            this.TestDecodedText = new System.Windows.Forms.Button();
            this.DecodedText = new System.Windows.Forms.TextBox();
            this.EditMode = new System.Windows.Forms.CheckBox();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer1)).BeginInit();
            this.splitContainer1.Panel1.SuspendLayout();
            this.splitContainer1.Panel2.SuspendLayout();
            this.splitContainer1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer3)).BeginInit();
            this.splitContainer3.Panel1.SuspendLayout();
            this.splitContainer3.Panel2.SuspendLayout();
            this.splitContainer3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.EncodedBox)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.DecodedBox)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.TextBox)).BeginInit();
            this.SuspendLayout();
            // 
            // CodePageComboBox
            // 
            this.CodePageComboBox.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.CodePageComboBox.DropDownHeight = 120;
            this.CodePageComboBox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.CodePageComboBox.FormattingEnabled = true;
            this.CodePageComboBox.IntegralHeight = false;
            this.CodePageComboBox.ItemHeight = 19;
            this.CodePageComboBox.Location = new System.Drawing.Point(92, 725);
            this.CodePageComboBox.Name = "CodePageComboBox";
            this.CodePageComboBox.Size = new System.Drawing.Size(281, 27);
            this.CodePageComboBox.TabIndex = 0;
            this.CodePageComboBox.SelectedIndexChanged += new System.EventHandler(this.CodePageComboBox_SelectedIndexChanged);
            // 
            // label3
            // 
            this.label3.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(12, 728);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(74, 19);
            this.label3.TabIndex = 5;
            this.label3.Text = "Codepage";
            // 
            // label2
            // 
            this.label2.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
            | System.Windows.Forms.AnchorStyles.Left)));
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(49, 2);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(36, 19);
            this.label2.TabIndex = 4;
            this.label2.Text = "Text";
            // 
            // label1
            // 
            this.label1.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
            | System.Windows.Forms.AnchorStyles.Left)));
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(23, 3);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(66, 38);
            this.label1.TabIndex = 3;
            this.label1.Text = "Decoded\r\nHex";
            this.label1.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // panel1
            // 
            this.panel1.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
            | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.panel1.Controls.Add(this.splitContainer1);
            this.panel1.Location = new System.Drawing.Point(1, 1);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(745, 724);
            this.panel1.TabIndex = 6;
            // 
            // splitContainer1
            // 
            this.splitContainer1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splitContainer1.Location = new System.Drawing.Point(0, 0);
            this.splitContainer1.Name = "splitContainer1";
            this.splitContainer1.Orientation = System.Windows.Forms.Orientation.Horizontal;
            // 
            // splitContainer1.Panel1
            // 
            this.splitContainer1.Panel1.Controls.Add(this.splitContainer3);
            // 
            // splitContainer1.Panel2
            // 
            this.splitContainer1.Panel2.Controls.Add(this.label8);
            this.splitContainer1.Panel2.Controls.Add(this.NumberOfChar);
            this.splitContainer1.Panel2.Controls.Add(this.TextBox);
            this.splitContainer1.Panel2.Controls.Add(this.TestDecodedText);
            this.splitContainer1.Panel2.Controls.Add(this.DecodedText);
            this.splitContainer1.Panel2.Controls.Add(this.label2);
            this.splitContainer1.Size = new System.Drawing.Size(745, 724);
            this.splitContainer1.SplitterDistance = 502;
            this.splitContainer1.TabIndex = 0;
            // 
            // splitContainer3
            // 
            this.splitContainer3.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splitContainer3.Location = new System.Drawing.Point(0, 0);
            this.splitContainer3.Name = "splitContainer3";
            this.splitContainer3.Orientation = System.Windows.Forms.Orientation.Horizontal;
            // 
            // splitContainer3.Panel1
            // 
            this.splitContainer3.Panel1.Controls.Add(this.EncodedByteNumber);
            this.splitContainer3.Panel1.Controls.Add(this.label6);
            this.splitContainer3.Panel1.Controls.Add(this.LockDecoder);
            this.splitContainer3.Panel1.Controls.Add(this.EncodedBox);
            this.splitContainer3.Panel1.Controls.Add(this.TestEncodedHex);
            this.splitContainer3.Panel1.Controls.Add(this.EncodedHex);
            this.splitContainer3.Panel1.Controls.Add(this.label4);
            // 
            // splitContainer3.Panel2
            // 
            this.splitContainer3.Panel2.Controls.Add(this.label7);
            this.splitContainer3.Panel2.Controls.Add(this.label5);
            this.splitContainer3.Panel2.Controls.Add(this.DecodedByteNo);
            this.splitContainer3.Panel2.Controls.Add(this.DecodedBox);
            this.splitContainer3.Panel2.Controls.Add(this.TestDecodedHex);
            this.splitContainer3.Panel2.Controls.Add(this.DecodedHex);
            this.splitContainer3.Panel2.Controls.Add(this.label1);
            this.splitContainer3.Size = new System.Drawing.Size(745, 502);
            this.splitContainer3.SplitterDistance = 254;
            this.splitContainer3.TabIndex = 0;
            // 
            // EncodedByteNumber
            // 
            this.EncodedByteNumber.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.EncodedByteNumber.Location = new System.Drawing.Point(7, 181);
            this.EncodedByteNumber.Name = "EncodedByteNumber";
            this.EncodedByteNumber.ReadOnly = true;
            this.EncodedByteNumber.Size = new System.Drawing.Size(78, 27);
            this.EncodedByteNumber.TabIndex = 16;
            // 
            // label6
            // 
            this.label6.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(7, 159);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(82, 19);
            this.label6.TabIndex = 15;
            this.label6.Text = "№ of Bytes";
            // 
            // LockDecoder
            // 
            this.LockDecoder.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.LockDecoder.AutoSize = true;
            this.LockDecoder.Location = new System.Drawing.Point(7, 209);
            this.LockDecoder.Name = "LockDecoder";
            this.LockDecoder.Size = new System.Drawing.Size(82, 42);
            this.LockDecoder.TabIndex = 14;
            this.LockDecoder.Text = "Lock\r\nDecoder";
            this.LockDecoder.UseVisualStyleBackColor = true;
            // 
            // EncodedBox
            // 
            this.EncodedBox.BackColor = System.Drawing.Color.Green;
            this.EncodedBox.Location = new System.Drawing.Point(27, 71);
            this.EncodedBox.Name = "EncodedBox";
            this.EncodedBox.Size = new System.Drawing.Size(8, 8);
            this.EncodedBox.TabIndex = 12;
            this.EncodedBox.TabStop = false;
            // 
            // TestEncodedHex
            // 
            this.TestEncodedHex.Enabled = false;
            this.TestEncodedHex.Location = new System.Drawing.Point(41, 49);
            this.TestEncodedHex.Name = "TestEncodedHex";
            this.TestEncodedHex.Size = new System.Drawing.Size(44, 30);
            this.TestEncodedHex.TabIndex = 6;
            this.TestEncodedHex.Text = "Test";
            this.TestEncodedHex.UseVisualStyleBackColor = true;
            this.TestEncodedHex.Click += new System.EventHandler(this.TestEncodedHex_Click);
            // 
            // EncodedHex
            // 
            this.EncodedHex.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
            | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.EncodedHex.Location = new System.Drawing.Point(91, 0);
            this.EncodedHex.MaxLength = 524287;
            this.EncodedHex.Multiline = true;
            this.EncodedHex.Name = "EncodedHex";
            this.EncodedHex.Size = new System.Drawing.Size(653, 251);
            this.EncodedHex.TabIndex = 11;
            this.EncodedHex.TextChanged += new System.EventHandler(this.EncodedHex_TextChanged);
            // 
            // label4
            // 
            this.label4.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
            | System.Windows.Forms.AnchorStyles.Left)));
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(21, 8);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(64, 38);
            this.label4.TabIndex = 10;
            this.label4.Text = "Encoded\r\nHex";
            this.label4.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // label7
            // 
            this.label7.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(7, 192);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(82, 19);
            this.label7.TabIndex = 15;
            this.label7.Text = "№ of Bytes";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(6, 192);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(82, 19);
            this.label5.TabIndex = 15;
            this.label5.Text = "№ of Bytes";
            // 
            // DecodedByteNo
            // 
            this.DecodedByteNo.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.DecodedByteNo.Location = new System.Drawing.Point(7, 214);
            this.DecodedByteNo.Name = "DecodedByteNo";
            this.DecodedByteNo.ReadOnly = true;
            this.DecodedByteNo.Size = new System.Drawing.Size(81, 27);
            this.DecodedByteNo.TabIndex = 14;
            // 
            // DecodedBox
            // 
            this.DecodedBox.BackColor = System.Drawing.Color.Green;
            this.DecodedBox.Location = new System.Drawing.Point(27, 65);
            this.DecodedBox.Name = "DecodedBox";
            this.DecodedBox.Size = new System.Drawing.Size(8, 8);
            this.DecodedBox.TabIndex = 13;
            this.DecodedBox.TabStop = false;
            // 
            // TestDecodedHex
            // 
            this.TestDecodedHex.Enabled = false;
            this.TestDecodedHex.Location = new System.Drawing.Point(41, 44);
            this.TestDecodedHex.Name = "TestDecodedHex";
            this.TestDecodedHex.Size = new System.Drawing.Size(44, 29);
            this.TestDecodedHex.TabIndex = 5;
            this.TestDecodedHex.Text = "Test";
            this.TestDecodedHex.UseVisualStyleBackColor = true;
            this.TestDecodedHex.Click += new System.EventHandler(this.TestDecodedHex_Click);
            // 
            // DecodedHex
            // 
            this.DecodedHex.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
            | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.DecodedHex.Location = new System.Drawing.Point(91, 3);
            this.DecodedHex.MaxLength = 524287;
            this.DecodedHex.Multiline = true;
            this.DecodedHex.Name = "DecodedHex";
            this.DecodedHex.Size = new System.Drawing.Size(653, 238);
            this.DecodedHex.TabIndex = 4;
            this.DecodedHex.TextChanged += new System.EventHandler(this.DecodedHex_TextChanged);
            // 
            // label8
            // 
            this.label8.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.label8.AutoSize = true;
            this.label8.Location = new System.Drawing.Point(6, 166);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(76, 19);
            this.label8.TabIndex = 15;
            this.label8.Text = "№ of Char";
            // 
            // NumberOfChar
            // 
            this.NumberOfChar.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.NumberOfChar.Location = new System.Drawing.Point(7, 188);
            this.NumberOfChar.Name = "NumberOfChar";
            this.NumberOfChar.ReadOnly = true;
            this.NumberOfChar.Size = new System.Drawing.Size(78, 27);
            this.NumberOfChar.TabIndex = 14;
            // 
            // TextBox
            // 
            this.TextBox.BackColor = System.Drawing.Color.Green;
            this.TextBox.Location = new System.Drawing.Point(27, 45);
            this.TextBox.Name = "TextBox";
            this.TextBox.Size = new System.Drawing.Size(8, 8);
            this.TextBox.TabIndex = 13;
            this.TextBox.TabStop = false;
            // 
            // TestDecodedText
            // 
            this.TestDecodedText.Enabled = false;
            this.TestDecodedText.Location = new System.Drawing.Point(41, 24);
            this.TestDecodedText.Name = "TestDecodedText";
            this.TestDecodedText.Size = new System.Drawing.Size(44, 29);
            this.TestDecodedText.TabIndex = 6;
            this.TestDecodedText.Text = "Test";
            this.TestDecodedText.UseVisualStyleBackColor = true;
            this.TestDecodedText.Click += new System.EventHandler(this.TestDecodedText_Click);
            // 
            // DecodedText
            // 
            this.DecodedText.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
            | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.DecodedText.Location = new System.Drawing.Point(91, 2);
            this.DecodedText.MaxLength = 524287;
            this.DecodedText.Multiline = true;
            this.DecodedText.Name = "DecodedText";
            this.DecodedText.Size = new System.Drawing.Size(654, 213);
            this.DecodedText.TabIndex = 7;
            this.DecodedText.TextChanged += new System.EventHandler(this.DecodedText_TextChanged);
            // 
            // EditMode
            // 
            this.EditMode.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.EditMode.AutoSize = true;
            this.EditMode.Location = new System.Drawing.Point(423, 727);
            this.EditMode.Name = "EditMode";
            this.EditMode.Size = new System.Drawing.Size(138, 23);
            this.EditMode.TabIndex = 12;
            this.EditMode.Text = "Enable EditMode";
            this.EditMode.UseVisualStyleBackColor = true;
            this.EditMode.CheckedChanged += new System.EventHandler(this.EditMode_CheckedChanged);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.ClientSize = new System.Drawing.Size(746, 756);
            this.Controls.Add(this.EditMode);
            this.Controls.Add(this.CodePageComboBox);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.panel1);
            this.Font = new System.Drawing.Font("Calibri", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Interactive BlackBerry Text Decoder";
            this.panel1.ResumeLayout(false);
            this.splitContainer1.Panel1.ResumeLayout(false);
            this.splitContainer1.Panel2.ResumeLayout(false);
            this.splitContainer1.Panel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer1)).EndInit();
            this.splitContainer1.ResumeLayout(false);
            this.splitContainer3.Panel1.ResumeLayout(false);
            this.splitContainer3.Panel1.PerformLayout();
            this.splitContainer3.Panel2.ResumeLayout(false);
            this.splitContainer3.Panel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer3)).EndInit();
            this.splitContainer3.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.EncodedBox)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.DecodedBox)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.TextBox)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.ComboBox CodePageComboBox;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.SplitContainer splitContainer1;
        private System.Windows.Forms.SplitContainer splitContainer3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.TextBox EncodedHex;
        private System.Windows.Forms.TextBox DecodedHex;
        private System.Windows.Forms.TextBox DecodedText;
        private System.Windows.Forms.Button TestDecodedHex;
        private System.Windows.Forms.Button TestDecodedText;
        private System.Windows.Forms.CheckBox EditMode;
        private System.Windows.Forms.Button TestEncodedHex;
        private System.Windows.Forms.PictureBox EncodedBox;
        private System.Windows.Forms.PictureBox DecodedBox;
        private System.Windows.Forms.PictureBox TextBox;
        private System.Windows.Forms.CheckBox LockDecoder;
        private System.Windows.Forms.TextBox DecodedByteNo;
        private System.Windows.Forms.TextBox EncodedByteNumber;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.TextBox NumberOfChar;


    }
}

