using System;
using System.Collections.Generic;
using System.Text;

namespace ark4_cezar.Console
{
    public class Cezar
    {
        private char EncryptChar(char c, int key)
        {
            key = key % 26;
            if (char.IsLetter(c))
            {
                char result = (char)(c + key);
                if (result > 'z')
                {
                    result = (char)(result - 26);
                }
                else if (result < 'a')
                {
                    result = (char)(result + 26);
                }
                return result;
            }
            return c;
        }
        public string Encrypt(string text, int key)
        {
            StringBuilder sb = new StringBuilder();
            foreach (char c in text)
            {
                sb.Append(EncryptChar(c, key));
            }
            return sb.ToString();
        }

    }
}
