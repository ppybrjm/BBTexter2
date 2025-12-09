using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Text.RegularExpressions;

namespace BBTexter2
{
    public partial class Form1 : Form
    {
        BBDecoder2.BBDecoder obDecoder = new BBDecoder2.BBDecoder();   
        public Form1()
        {
            InitializeComponent();
            List<string> PopularEncoding = new List<string> { "iso-8859-1", "Windows-1252", "utf-7", "utf-8", "utf-16", "UnicodeFFFE" };
            foreach (string stEncoding in PopularEncoding)
            {
                CodePageComboBox.Items.Add(stEncoding);
            }
            foreach (EncodingInfo oEncodingInfo in Encoding.GetEncodings())
            {
                Encoding oEncoding = oEncodingInfo.GetEncoding();
                if (PopularEncoding.Contains(oEncoding.WebName) == false)
                    CodePageComboBox.Items.Add(oEncoding.WebName);
            }
            Program.obDecoder.initialise();
            CodePageComboBox.SelectedIndex = CodePageComboBox.Items.IndexOf("iso-8859-1");
            NumberOfChar.Text = "0";
            EncodedByteNumber.Text = "0";
            DecodedByteNo.Text = "0";

        }
        private void EncodedHex_TextChanged(object sender, EventArgs e)
        {
            //This Statement allows Edit Mode
            if (((EditMode.Checked == true) && (EncodedHex.Tag == "BUTTONPRESS")) || (EditMode.Checked == false))
            {
                //This Statment allows for other field text Changes
                if ((DecodedHex.Tag != "USERCHANGE") && (DecodedHex.Tag != "BLANKING") && (DecodedText.Tag != "USERCHANGE") && (DecodedText.Tag != "BLANKING"))
                {
                    EncodedHex.Tag = "BLANKING";
                    if (LockDecoder.Checked == false)
                    {
                        DecodedHex.Text = "";
                        DecodedText.Text = "";
                    }
                    EncodedHex.ForeColor = Color.Black;
                    DecodedHex.ForeColor = Color.Black;
                    DecodedText.ForeColor = Color.Black;
                    EncodedHex.Tag = "USERCHANGE";
                    bool isHex = true;
                    string inCompHex = EncodedHex.Text;
                    if (Regex.IsMatch(inCompHex, @"^[a-fA-F0-9]+$") == false)
                    {
                        inCompHex = inCompHex.Replace("\n", ""); //remove newline
                        inCompHex = inCompHex.Replace("\r", ""); //Remove new line
                        inCompHex = inCompHex.Replace(" ", ""); //Remove spacing
                        inCompHex = inCompHex.Replace("\\x", ""); //Remove Byte REGEXs
                        inCompHex = inCompHex.Replace("\\X", ""); //Remove Byte REGEXs
                        inCompHex = inCompHex.Replace("\\u", ""); //Remove unicode headers
                        inCompHex = inCompHex.Replace("\\U", ""); //Remove unicode headers
                        inCompHex = inCompHex.Replace("	", ""); //Remove tabs
                        if (Regex.IsMatch(inCompHex, @"^[a-fA-F0-9]+$") == false)
                        {
                            isHex = false;
                        }
                    }

                    if ((isHex == true) && (inCompHex.Length % 2 == 0) && (inCompHex.Length > 0))
                    {
                        while ((inCompHex.Length > 0) && (inCompHex.Substring(inCompHex.Length - 2, 2) == "00"))
                        { //Removing Trailing Zeros Byte
                            inCompHex = inCompHex.Remove(inCompHex.Length - 2, 2);
                        }
                        if (inCompHex.Length == 0)
                        {
                            EncodedHex.ForeColor = Color.Red;
                        }
                        else if (LockDecoder.Checked == false)
                        {
                            EncodedHex.ForeColor = Color.Black;
                            if (inCompHex[inCompHex.Length - 1] == '5')
                            {
                                CodePageComboBox.Tag = "JUSTCHANGE";
                                CodePageComboBox.SelectedIndex = CodePageComboBox.Items.IndexOf("utf-16");
                                CodePageComboBox.Tag = "";
                            }
                            else
                            {
                                CodePageComboBox.Tag = "JUSTCHANGE";
                                CodePageComboBox.SelectedIndex = CodePageComboBox.Items.IndexOf("iso-8859-1");
                                CodePageComboBox.Tag = "";
                            }
                            string DeCompHexStr = "";
                            bool DecodingWorks = Program.obDecoder.decodeHextoHex(inCompHex, out DeCompHexStr);
                            if (DecodingWorks == true) DecodedHex.Text = DeCompHexStr;
                            else
                            {
                                EncodedHex.ForeColor = Color.Red;
                            }
                        }
                    }
                    else
                    {
                        EncodedHex.ForeColor = Color.Red;
                    }

                    EncodedHex.Tag = "";
                    if (EncodedHex.Text.Length == EncodedHex.MaxLength) EncodedBox.BackColor = Color.Red;
                    else EncodedBox.BackColor = Color.Green;
                }
            }
            if (EncodedHex.Text.Length % 2 == 0) EncodedByteNumber.Text = Convert.ToString(EncodedHex.Text.Length / 2, 16);
        }
        private void DecodedHex_TextChanged(object sender, EventArgs e)
        {
            //This Statement allows Edit Mode
            if (((EditMode.Checked == true) && (DecodedHex.Tag == "BUTTONPRESS")) || (EditMode.Checked == false))
            {
                bool isHex = true;
                string inHex = DecodedHex.Text;
                //This ensures it doesnt end up in endless loop.
                if ((DecodedText.Tag != "USERCHANGE") && (DecodedText.Tag != "BLANKING") && (EncodedHex.Tag != "USERCHANGE") && (EncodedHex.Tag != "BLANKING"))
                {
                    DecodedHex.Tag = "BLANKING";
                    DecodedText.Text = "";
                    if (LockDecoder.Checked == false) EncodedHex.Text = "";
                    EncodedHex.ForeColor = Color.Black;
                    DecodedHex.ForeColor = Color.Black;
                    DecodedText.ForeColor = Color.Black;
                    DecodedHex.Tag = "USERCHANGE";
                    string OutText;
                    if (Regex.IsMatch(inHex, @"^[a-fA-F0-9]+$") == false)
                    {
                        inHex = inHex.Replace("\n", ""); //remove newline
                        inHex = inHex.Replace("\r", ""); //Remove new line
                        inHex = inHex.Replace(" ", ""); //Remove spacing
                        inHex = inHex.Replace("\\x", ""); //Remove Byte REGEXs
                        inHex = inHex.Replace("\\X", ""); //Remove Byte REGEXs
                        inHex = inHex.Replace("\\u", ""); //Remove unicode headers
                        inHex = inHex.Replace("\\U", ""); //Remove unicode headers
                        inHex = inHex.Replace("	", ""); //Remove tabs
                        if (Regex.IsMatch(inHex, @"^[a-fA-F0-9]+$") == false)
                        {
                            isHex = false;
                            DecodedHex.ForeColor = Color.Red;
                        }
                    }
                    if (isHex == true)
                    {
                        if (inHex.Length % 2 == 1) { DecodedHex.ForeColor = Color.Red; isHex = false; }
                        else
                        {
                               OutText = Program.obDecoder.HexToText(inHex);
                            //Extra Step, changing nul characters (which break the textbox) into zero width space
                               OutText = OutText.Replace((char)0, (char)8203);// 8203 = 200B  
                               DecodedText.Text = OutText;
                        }
                    }
                }
                //Encode (if needed)
                if ((LockDecoder.Checked == false) && (isHex == true) && (inHex != "") && ((DecodedText.Tag == "USERCHANGE") || (DecodedHex.Tag == "USERCHANGE")))
                {
                    string CompHexStr = "";
                    DecodedHex.ForeColor = Color.Black;
                    DecodedText.ForeColor = Color.Black;
                    bool EncodingWorks = Program.obDecoder.EncodeHexString(inHex, out CompHexStr);
                    if (EncodingWorks == true) EncodedHex.Text = CompHexStr;
                    else
                    {
                        DecodedHex.ForeColor = Color.Red;
                        DecodedText.ForeColor = Color.Red;
                    }
                }
                //IF come from Encoded, Text Transform
                else if (EncodedHex.Tag == "USERCHANGE")
                {
                    string OutText = Program.obDecoder.HexToText(inHex);
                    //Extra Step, changing nul characters (which break the textbox) into zero width space
                    OutText = OutText.Replace((char)0, (char)8203);// 8203 = 200B  (char)0, (char)8203
                    DecodedText.Text = OutText;
                }
                DecodedHex.Tag = "";
                if (DecodedHex.Text.Length == DecodedHex.MaxLength) DecodedBox.BackColor = Color.Red;
                else DecodedBox.BackColor = Color.Green;
            }
            if (DecodedHex.Text.Length % 2 == 0) DecodedByteNo.Text = Convert.ToString(DecodedHex.Text.Length / 2, 16);
        }
        private void DecodedText_TextChanged(object sender, EventArgs e)
        {
            //This Statement allows Edit Mode
            if (((EditMode.Checked == true) && (DecodedText.Tag == "BUTTONPRESS")) || (EditMode.Checked == false))
            {
                if ((DecodedHex.Tag != "USERCHANGE") && (DecodedHex.Tag != "BLANKING") && (EncodedHex.Tag != "USERCHANGE") && (EncodedHex.Tag != "BLANKING"))
                {
                    DecodedText.Tag = "BLANKING";
                    DecodedHex.ForeColor = Color.Black;
                    DecodedText.ForeColor = Color.Black;
                    EncodedHex.ForeColor = Color.Black;
                    DecodedHex.Text = "";
                    if (LockDecoder.Checked == false) EncodedHex.Text = "";
                    DecodedText.Tag = "USERCHANGE";
                    string inText = DecodedText.Text, OutHex;
                    OutHex = Program.obDecoder.TextToHex(inText);
                    DecodedHex.Text = OutHex;
                    DecodedText.Tag = "";
                }
                if (DecodedText.Text.Length == DecodedText.MaxLength) TextBox.BackColor = Color.Red;
                else TextBox.BackColor = Color.Green;
            }
            NumberOfChar.Text = Convert.ToString(DecodedText.Text.Length, 16);
        }
        private void CodePageComboBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            Program.obDecoder.setEncoding(CodePageComboBox.Text);   
            if (CodePageComboBox.Tag == "")
            {
                DecodedHex_TextChanged(this, new EventArgs());
            }
        }


        private void EditMode_CheckedChanged(object sender, EventArgs e)
        {
            if (EditMode.Checked == true)
            {
                TestEncodedHex.Enabled = true;
                TestDecodedHex.Enabled = true;
                TestDecodedText.Enabled = true;
            }
            else
            {
                TestEncodedHex.Enabled = false;
                TestDecodedHex.Enabled = false;
                TestDecodedText.Enabled = false;
            }
        }

        private void TestEncodedHex_Click(object sender, EventArgs e)
        {
            EncodedHex.Tag = "BUTTONPRESS";
            EncodedHex_TextChanged(this, new EventArgs());
        }

        private void TestDecodedHex_Click(object sender, EventArgs e)
        {
            DecodedHex.Tag = "BUTTONPRESS";
            DecodedHex_TextChanged(this, new EventArgs());
        }

        private void TestDecodedText_Click(object sender, EventArgs e)
        {
            DecodedText.Tag = "BUTTONPRESS";
            DecodedText_TextChanged(this, new EventArgs());
        }

    }
}
