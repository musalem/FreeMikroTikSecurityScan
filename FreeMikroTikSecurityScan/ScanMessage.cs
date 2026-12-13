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

namespace FreeMikroTikSecurityScan
{
    /// <summary>Severity levels of the messages produced by the scan; used to colour the results.</summary>
    public enum MessageLevel
    {
        Info,
        Success,
        Warning,
        Danger
    }

    /// <summary>A single scan message (text + severity level).</summary>
    public class ScanMessage
    {
        public string Text { get; set; }
        public MessageLevel Level { get; set; }

        public ScanMessage(string text, MessageLevel level)
        {
            Text = text;
            Level = level;
        }
    }
}
