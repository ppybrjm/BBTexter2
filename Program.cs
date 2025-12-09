using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;

namespace BBTexter2
{
    static class Program
    {
        static public BBDecoder2.BBDecoder obDecoder = new BBDecoder2.BBDecoder();   
        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new Form1());
        }
    }

}
