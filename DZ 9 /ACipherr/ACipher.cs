using Tumakov.ICipherr;

namespace Tumakov.ACipherr
{
    public class ACipher : ICipher
    {
        private readonly string alphabet = "АБВГДЕЁЖЗИЙКЛМНОПРСТУФХЦЧШЩЪЫЬЭЮЯабвгдежзийклмнопрстуфхцчшщъыьэюя";
        //метод для сдвига вперёд на одну позицию
        public string ShiftChar(char ch)
        {
            int idx = alphabet.IndexOf(ch); //наличие символа в алфавите
            if (idx != -1)
            {
                return alphabet[(idx + 1) % alphabet.Length].ToString();// Если новый индекс превышает размер алфавита,то происходит переход к началу списка
            }
            return ch.ToString(); // Оставляем символы неизменными
        }

        public string Encode(string text)
        {
            char[] encodedText = new char[text.Length];
            int index = 0;
            foreach (var ch in text)
            {
                encodedText[index++] = ShiftChar(ch)[0]; // Получаем первый элемент результата
            }
            return new string(encodedText);
        }

        public string Decode(string text)
        {
            char[] result = new char[text.Length];

            for (int i = 0; i < text.Length; i++)
            {
                char currentChar = text[i];
                int idx = alphabet.IndexOf(currentChar);

                if (idx != -1)
                {
                    //Обратное смещение символа на одну позицию назад
                    result[i] = idx > 0 ? alphabet[idx - 1] : alphabet[alphabet.Length - 1];
                }
                else
                {
                    //Оставляем неизменёнными символы, отсутствующие в алфавите
                    result[i] = currentChar;
                }
            }

            return new string(result);
        }
    }

}