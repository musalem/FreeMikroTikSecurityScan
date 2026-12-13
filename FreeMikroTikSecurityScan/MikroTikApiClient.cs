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
using System.Collections.Generic;
using System.IO;
using System.Net.Security;
using System.Net.Sockets;
using System.Security.Cryptography;
using System.Text;

namespace FreeMikroTikSecurityScan
{
    /// <summary>
    /// Minimal client for the official MikroTik RouterOS API protocol (port 8728, or 8729 for API-SSL).
    /// This class performs read-only (Print) operations only; it never modifies or deletes router settings.
    /// </summary>
    public class MikroTikApiClient
    {
        private TcpClient client;
        private Stream stream;

        /// <summary>
        /// Opens a TCP connection to the router on the given host and port.
        /// When useSsl is true the connection is wrapped in a real SSL/TLS layer (required for API-SSL, port 8729).
        /// The router certificate is accepted automatically even if self-signed (very common on MikroTik devices),
        /// because this is a LAN scanning tool, not a browser; SSL is used here for encryption only.
        /// </summary>
        public void Connect(string host, int port, bool useSsl = false)
        {
            client = new TcpClient();
            client.ReceiveTimeout = 8000;
            client.SendTimeout = 8000;
            client.Connect(host, port);

            if (useSsl)
            {
                var secureStream = new SslStream(client.GetStream(), false,
                    (sender, certificate, chain, errors) => true);
                secureStream.AuthenticateAsClient(host);
                stream = secureStream;
            }
            else
            {
                stream = client.GetStream();
            }
        }

        /// <summary>Closes the connection safely.</summary>
        public void Disconnect()
        {
            try
            {
                if (stream != null) stream.Close();
            }
            catch
            {
                // ignore any error while closing
            }
            try
            {
                if (client != null) client.Close();
            }
            catch
            {
                // ignore any error while closing
            }
        }

        #region MikroTik API protocol encoding / decoding

        /// <summary>Encodes a word length according to the official MikroTik API specification.</summary>
        private byte[] EncodeLength(int length)
        {
            if (length < 0x80)
            {
                return new byte[] { (byte)length };
            }
            else if (length < 0x4000)
            {
                int l = length | 0x8000;
                return new byte[] { (byte)((l >> 8) & 0xFF), (byte)(l & 0xFF) };
            }
            else if (length < 0x200000)
            {
                int l = length | 0xC00000;
                return new byte[] { (byte)((l >> 16) & 0xFF), (byte)((l >> 8) & 0xFF), (byte)(l & 0xFF) };
            }
            else
            {
                throw new NotSupportedException("النص المرسل طويل جداً بالنسبة لهذه الأداة.");
            }
        }

        /// <summary>Reads a single byte from the network, making sure the connection was not closed.</summary>
        private int ReadByteChecked()
        {
            int b = stream.ReadByte();
            if (b == -1)
            {
                throw new IOException("تم إغلاق الاتصال من طرف الراوتر بشكل غير متوقع أثناء القراءة.");
            }
            return b;
        }

        /// <summary>Decodes the length of a word coming from the router.</summary>
        private int DecodeLength()
        {
            int c = ReadByteChecked();
            if ((c & 0x80) == 0)
            {
                return c;
            }
            else if ((c & 0xC0) == 0x80)
            {
                c = c & 0x3F;
                return (c << 8) | ReadByteChecked();
            }
            else if ((c & 0xE0) == 0xC0)
            {
                c = c & 0x1F;
                c = (c << 8) | ReadByteChecked();
                return (c << 8) | ReadByteChecked();
            }
            else if ((c & 0xF0) == 0xE0)
            {
                c = c & 0xF;
                c = (c << 8) | ReadByteChecked();
                c = (c << 8) | ReadByteChecked();
                return (c << 8) | ReadByteChecked();
            }
            else
            {
                throw new NotSupportedException("طول غير مدعوم في استجابة الراوتر (رسالة كبيرة جداً).");
            }
        }

        private void WriteWord(string word)
        {
            byte[] bytes = Encoding.UTF8.GetBytes(word);
            byte[] lenBytes = EncodeLength(bytes.Length);
            stream.Write(lenBytes, 0, lenBytes.Length);
            stream.Write(bytes, 0, bytes.Length);
        }

        /// <summary>Sends a complete "sentence" to the router (command + parameters), always ending with an empty word (terminator).</summary>
        private void WriteSentence(params string[] words)
        {
            foreach (string w in words)
            {
                WriteWord(w);
            }
            stream.WriteByte(0); // end of sentence
            stream.Flush();
        }

        /// <summary>Reads a complete "sentence" from the router reply (list of words up to the empty word).</summary>
        private List<string> ReadSentence()
        {
            var words = new List<string>();
            while (true)
            {
                int len = DecodeLength();
                if (len == 0) break;

                byte[] buffer = new byte[len];
                int readTotal = 0;
                while (readTotal < len)
                {
                    int n = stream.Read(buffer, readTotal, len - readTotal);
                    if (n == 0) throw new IOException("انقطع الاتصال أثناء استقبال البيانات من الراوتر.");
                    readTotal += n;
                }
                words.Add(Encoding.UTF8.GetString(buffer));
            }
            return words;
        }

        private byte[] HexStringToBytes(string hex)
        {
            byte[] result = new byte[hex.Length / 2];
            for (int i = 0; i < result.Length; i++)
            {
                result[i] = Convert.ToByte(hex.Substring(i * 2, 2), 16);
            }
            return result;
        }

        private string BytesToHexString(byte[] data)
        {
            var sb = new StringBuilder();
            foreach (byte b in data)
            {
                sb.Append(b.ToString("x2"));
            }
            return sb.ToString();
        }

        #endregion

        #region Login

        /// <summary>
        /// Logs in to the router. Tries the modern method first (RouterOS 6.43 and newer);
        /// if that fails it falls back to the old challenge/response method.
        /// </summary>
        public bool Login(string username, string password)
        {
            WriteSentence("/login", "=name=" + username, "=password=" + password);
            List<string> resp = ReadSentence();

            if (resp.Count > 0 && resp[0] == "!done")
            {
                return true;
            }
            else if (resp.Count > 0 && resp[0] == "!trap")
            {
                return LoginLegacy(username, password);
            }
            return false;
        }

        /// <summary>Old login method used by RouterOS versions older than 6.43.</summary>
        private bool LoginLegacy(string username, string password)
        {
            WriteSentence("/login");
            List<string> resp = ReadSentence();

            string challengeHex = "";
            foreach (string w in resp)
            {
                if (w.StartsWith("=ret=", StringComparison.Ordinal)) challengeHex = w.Substring(5);
            }
            if (challengeHex == "") return false;

            byte[] challengeBytes = HexStringToBytes(challengeHex);
            byte[] passBytes = Encoding.UTF8.GetBytes(password);

            // layout: 0x00 + password + challenge
            byte[] combined = new byte[1 + passBytes.Length + challengeBytes.Length];
            combined[0] = 0;
            Array.Copy(passBytes, 0, combined, 1, passBytes.Length);
            Array.Copy(challengeBytes, 0, combined, 1 + passBytes.Length, challengeBytes.Length);

            using (MD5 md5 = MD5.Create())
            {
                byte[] hash = md5.ComputeHash(combined);
                string hashHex = BytesToHexString(hash);
                WriteSentence("/login", "=name=" + username, "=response=00" + hashHex);
            }

            List<string> resp2 = ReadSentence();
            return resp2.Count > 0 && resp2[0] == "!done";
        }

        #endregion

        #region Queries (read-only)

        /// <summary>
        /// Executes a "Print" command on the router and returns the results as a list of dictionaries
        /// (one item = one record). Intended for read-only (Print) commands only; never used for modifications.
        /// </summary>
        public List<Dictionary<string, string>> Query(string command, params string[] extraParams)
        {
            var allWords = new List<string> { command };
            if (extraParams != null) allWords.AddRange(extraParams);
            WriteSentence(allWords.ToArray());

            var results = new List<Dictionary<string, string>>();

            while (true)
            {
                List<string> sentence = ReadSentence();
                if (sentence.Count == 0) break;

                switch (sentence[0])
                {
                    case "!re":
                        var currentItem = new Dictionary<string, string>();
                        for (int i = 1; i < sentence.Count; i++)
                        {
                            string w = sentence[i];
                            if (w.StartsWith("=", StringComparison.Ordinal))
                            {
                                int eqPos = w.IndexOf('=', 1);
                                if (eqPos > 0)
                                {
                                    string key = w.Substring(1, eqPos - 1);
                                    string value = w.Substring(eqPos + 1);
                                    currentItem[key] = value;
                                }
                            }
                        }
                        results.Add(currentItem);
                        break;

                    case "!done":
                        return results;

                    case "!trap":
                        throw new Exception("رفض الراوتر تنفيذ الأمر: " + string.Join(" | ", sentence));
                }
            }

            return results;
        }

        #endregion
    }
}
