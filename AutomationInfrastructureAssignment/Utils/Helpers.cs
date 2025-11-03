
using System.Collections.Generic;
using System.Text;
using System.Text.RegularExpressions;


namespace AutomationInfrastructureAssignment
{
    public class Helpers
    {
        /// <summary>
        /// this functiuon count unique words (i.e Shows only once)
        /// </summary>
        /// <param name="str"></param>
        /// <returns int = count ></returns>
        public static int CountUniqueWords(string str)
        {
            int count = 0;
            string[] WordsString = str.Split(' ');

            List<string> Uniquewords = new List<string>();


            foreach (string word in WordsString)
            {
                if (!Uniquewords.Contains(word))
                {
                    Uniquewords.Add(word);
                    count ++;
                }

            }

            return count;



        }
        public static string CleanUiText(string str)
        {
            if (string.IsNullOrEmpty(str))
                return "";

            str = System.Net.WebUtility.HtmlDecode(str);
            str = Regex.Replace(str, @"\[[^\]]*\]", " ");
            str = Regex.Replace(str, @"<[^>]+>", " ");
            str = str.ToLowerInvariant();
            str = Regex.Replace(str, @"[^a-z]+", " ");
            str = Regex.Replace(str, @"\s+", " ").Trim();

            return str;
        }
        public static string CleanHtml(string html)
        {
            if (string.IsNullOrEmpty(html))
            {
                return "";
            }


            var mainMatch = Regex.Match(
                html,
                @"<p\b[^>]*>.*?</p>\s*<ul\b[^>]*>.*?</ul>",
                RegexOptions.Singleline | RegexOptions.IgnoreCase
            );


            string relevantHtml = mainMatch.Success ? mainMatch.Value : html;


            var matches = Regex.Matches(
                relevantHtml,
                @"<(p|li)\b[^>]*>(.*?)</\1>",
                RegexOptions.Singleline | RegexOptions.IgnoreCase
            );

            var sb = new StringBuilder();

            foreach (Match m in matches)
            {

                string inner = m.Groups[2].Value;
                string text = inner;

                text = Regex.Replace(
                    text,
                    @"<sup.*?>.*?</sup>",
                    " ",
                    RegexOptions.Singleline | RegexOptions.IgnoreCase
                );


                text = Regex.Replace(
                    text,
                    @"<[^>]+>",
                    " ",
                    RegexOptions.Singleline | RegexOptions.IgnoreCase
                );


                text = System.Net.WebUtility.HtmlDecode(text);

                text = Regex.Replace(
                    text,
                    @"\[[^\]]*\]",
                    " "
                );

                text = Regex.Replace(
                    text,
                    @"[^A-Za-z]+",
                    " "
                );

                text = Regex.Replace(text, @"\s+", " ").Trim();

                if (text.Length > 0)
                {
                    if (sb.Length > 0)
                        sb.Append(' ');
                    sb.Append(text);
                }
            }

            return sb.ToString();
        }

    }
}
