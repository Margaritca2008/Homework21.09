using System.Text;

namespace ArchiverApp;

public static class Archiver
{


    /// <summary>
    /// Должна сжимать строку методом RLE.
    /// Текущая реализация не удовлетворяет всем тестам
    /// Также требуется использовать метод WriteRun для записи в outputLine и заменить тип string на StringBuilder.
    /// Пример: "aaabb" → "3a2b"
    /// Пример: "aabccc"   → "2ab3c"
    /// </summary>

    public static string CompressString(string inputLine)
    {
        char? lastC = null;
        int curCnt = 0;
        StringBuilder outputLine = new StringBuilder("");
        foreach (char c in inputLine)
        {
            if (lastC == null)
            {
                lastC = c;
                curCnt = 1;
                continue;
            }
            if (c != lastC)
            {
                if (Char.IsDigit((char)lastC) && lastC != '\\')
                {
                    WriteRun(outputLine, (char)lastC, curCnt);
                }
                else
                {
                    WriteRun(outputLine, (char)lastC, curCnt);
                }
                curCnt = 1;
                lastC = c;
                continue;
            }
            curCnt += 1;
        }

        if (Char.IsDigit((char)lastC) && lastC != '\\')
        {
            WriteRun(outputLine, (char)lastC, curCnt);
        }
        else
        {
            WriteRun(outputLine, (char)lastC, curCnt);
        }

        return outputLine.ToString();
    }

    /// <summary>
    /// Заглушка: должна разжимать строку, сжатую методом RLE.
    /// Пример: "3a2b" → "aaabb"
    /// Пример: "2ab3c"   → "aabccc"
    /// Важно: при экранирова
    /// </summary>
    public static string DecompressString(string compressed)
    {
        var output = new StringBuilder();
        var number = new StringBuilder();
        bool flag = false;
        foreach (char c in compressed)
        {
            if (flag)
            {
                int count = number.Length > 0 ? int.Parse(number.ToString()) : 1;
                output.Append(new string(c, count));
                number.Clear();
                flag = false;
            }
            else if (c == '\\')
            {
                flag = true;
            }
            else if (char.IsDigit(c))
            {
                number.Append(c);
            }
            else
            {
                int count = number.Length > 0 ? int.Parse(number.ToString()) : 1;
                output.Append(new string(c, count));
                number.Clear();
            }
        }
        return output.ToString();
    }

    /// <summary>
    /// Заглушка: должна записывать (count, symbol) в выходной буфер.
    /// Пример: count=3, symbol='a' → "3a"
    /// Пример: count=1, symbol='b' → "b"
    /// </summary>
    public static void WriteRun(StringBuilder output, char symbol, int count)
    {
        if (count == 0) return;
        if (count > 1)
        {
            output.Append(count);
        }
        if (char.IsDigit(symbol) || symbol == '\\')
        {
            output.Append('\\');
        }
        output.Append(symbol);
    }
    
}
