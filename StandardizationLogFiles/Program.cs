using System.Globalization;
using System.Text.RegularExpressions;

namespace StandardizationLogFiles
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string pathInputLogFile = "Files\\Input.log";
            string pathOutputLogFile = "Files\\Output.log";
            string pathProblemsFile = "Files\\problems.txt";

            using (StreamReader reader = new StreamReader(pathInputLogFile))
            using (StreamWriter writer = new StreamWriter(pathOutputLogFile))
            using (StreamWriter errorWriter = new StreamWriter(pathProblemsFile))
            {
                string line;
                while ((line = reader.ReadLine()) != null)
                {
                    Console.WriteLine($"Обрабатывается строка: {line}");
                    if (Analizing_ConvertingLogLine(line, out string outputText))
                    {
                        writer.WriteLine(outputText);
                    }
                    else
                    {
                        Console.WriteLine($"Запись в problems.txt: {line}");
                        errorWriter.WriteLine(line);
                    }
                }
            }
        }

        static bool Analizing_ConvertingLogLine(string text, out string outputLine)
        {
            outputLine = "";
            string formattedDate = "";
            Regex formatOne = new Regex(@"^(\d{2}\.\d{2}\.\d{4}) (\d{2}:\d{2}:\d{2}\.\d{3}) (INFORMATION) (.+)$");
            Regex formatTwo = new Regex(@"^(\d{4}-\d{2}-\d{2}) (\d{2}:\d{2}:\d{2}\.\d{4})\| (INFO|WARNING|ERROR|DEBUG)\|.*\|([^|]+)\| (.+)$");

            Match match1 = formatOne.Match(text);
            if (match1.Success)
            {
                string dateStr = match1.Groups[1].Value;
                string timeStr = match1.Groups[2].Value;
                string message = match1.Groups[4].Value;

                if (DateTime.TryParseExact(dateStr, "dd.MM.yyyy", null, DateTimeStyles.None, out DateTime date))
                {
                    formattedDate = date.ToString("dd-MM-yyyy");
                    string logLevel = "INFO";
                    string method = "DEFAULT";
                    outputLine = $"{formattedDate}\t{timeStr}\t{logLevel}\t{method}\t{message}";
                    return true;
                }
                else
                {
                    return false;
                }
            }

            Match match2 = formatTwo.Match(text);
            if (match2.Success)
            {
                string dateStr = match2.Groups[1].Value;
                string timeStr = match2.Groups[2].Value;
                string levelStr = match2.Groups[3].Value;
                string methodStr = match2.Groups[4].Value.Trim();
                string message = match2.Groups[5].Value;

                if (DateTime.TryParseExact(dateStr, "yyyy-MM-dd", null, DateTimeStyles.None, out DateTime date))
                {
                    formattedDate = date.ToString("dd-MM-yyyy");
                    string logLevelUpper = levelStr.ToUpper();
                    if (!new[] { "INFO", "WARNING", "ERROR", "DEBUG" }.Contains(logLevelUpper))
                        logLevelUpper = "INFO";

                    outputLine = $"{formattedDate}\t{timeStr}\t{logLevelUpper}\t{methodStr}\t{message}";
                    return true;
                }
                else
                {
                    return false;
                }
            }

            return false;
        }
    }
}
