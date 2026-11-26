using Tumakov.ICipherr;

namespace Tumakov.BCipherr
{
    public class BCipher : ICipher
    {
        private readonly string alphabet = "АБВГДЕЁЖЗИЙКЛМНОПРСТУФХЦЧШЩЪЫЬЭЮЯабвгдежзийклмнопрстуфхцчшщъыьэюя";
        private readonly string reversedAlphabet;

        //метод для перевернутый алфавит
        public BCipher()
        {
            reversedAlphabet = new string(alphabet.Reverse().ToArray());
        }
        //метод метод заменяет символ на соответствующий ему символ из перевернутого алфавита
        public string ReplaceChar(char ch)
        {
            int idx = alphabet.IndexOf(ch);
            if (idx != -1)
            {
                return reversedAlphabet[idx].ToString();
            }
            return ch.ToString();
        }
        //Метод ищет позицию текущего символа в алфавите и возвращает символ из перевёрнутого алфавита
        public string Encode(string text)
        {
            char[] encodedChars = new char[text.Length];
            for (int i = 0; i < text.Length; i++)
            {
                encodedChars[i] = ReplaceChar(text[i])[0]; // Получаем символ после замены
            }
            return new string(encodedChars);
        }

        public string Decode(string text)
        {
            return new string(text.Select(ch => alphabet.Contains(ch) ? alphabet[reversedAlphabet.IndexOf(ch)] : ch).ToArray());
        }
    }
}