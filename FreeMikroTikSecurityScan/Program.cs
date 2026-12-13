//-----------------------------------------------------------------------
// <copyright file="FreeMikroTikSecurityScan" company="MusaleM">
//     Author: Mustafa Shaheen 
//     Copyright (c) 2025 All rights reserved.
//               ::: EasyVouch :::
//       ::: MADE WITH LOVE FROM EGYPT :::
//        :::  m.shaheenx@gmail.com  :::
//          :::  002 01223084810  :::
// </copyright>
//-----------------------------------------------------------------------

using System;
using System.Windows.Forms;

namespace FreeMikroTikSecurityScan
{
    internal static class Program
    {
        /// <summary>The main entry point of the application.</summary>
        [STAThread]
        private static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new FreeMikroTikSecurityScan.Main());
        }
    }
}
