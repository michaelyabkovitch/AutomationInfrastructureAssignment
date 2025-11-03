using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Text.Json;
using System.Threading.Tasks;

namespace AutomationInfrastructureAssignment
{
    public class WikiApiActions
    {
        public class WikiSection
        {
            public int Index { get; set; }
            public string Title { get; set; }
        }

        private readonly string _lang;
        private readonly HttpClient _http;

        public WikiApiActions(string lang, string userAgent)
        {
            _lang = lang;
            _http = new HttpClient();
            _http.Timeout = TimeSpan.FromSeconds(30);
            _http.DefaultRequestHeaders.UserAgent.ParseAdd(userAgent);
        }

        private string BuildUrl(Dictionary<string, string> query)
        {
            List<string> parts = new List<string>();
            foreach (KeyValuePair<string, string> kv in query)
            {
                string key = Uri.EscapeDataString(kv.Key);
                string val = Uri.EscapeDataString(kv.Value);
                parts.Add(key + "=" + val);
            }
            return "https://" + _lang + ".wikipedia.org/w/api.php?" + string.Join("&", parts);
        }

        private async Task<JsonDocument> GetJsonAsync(string url)
        {
            HttpResponseMessage resp = await _http.GetAsync(url);
            resp.EnsureSuccessStatusCode();
            string json = await resp.Content.ReadAsStringAsync();
            return JsonDocument.Parse(json);
        }


        public async Task<List<WikiSection>> GetSectionsAsync(string pageTitle)
        {
            Dictionary<string, string> q = new Dictionary<string, string>
            {
                { "action", "parse" },
                { "page", pageTitle },
                { "prop", "sections" },
                { "format", "json" }
            };

            string url = BuildUrl(q);
            using (JsonDocument doc = await GetJsonAsync(url))
            {
                List<WikiSection> sections = new List<WikiSection>();

                if (doc.RootElement.TryGetProperty("parse", out JsonElement parse) &&
                    parse.TryGetProperty("sections", out JsonElement arr) &&
                    arr.ValueKind == JsonValueKind.Array)
                {
                    foreach (JsonElement s in arr.EnumerateArray())
                    {
                        string indexStr = s.GetProperty("index").GetString();
                        string line = s.GetProperty("line").GetString();

                        int index = -1;
                        if (int.TryParse(indexStr, out index))
                        {
                            WikiSection ws = new WikiSection { Index = index, Title = line ?? "" };
                            sections.Add(ws);
                        }
                    }
                }

                return sections;
            }
        }


        public int FindSectionIndexByTitle(List<WikiSection> sections, string wantedTitle)
        {
            foreach (WikiSection s in sections)
            {
                if (string.Equals(s.Title, wantedTitle, StringComparison.OrdinalIgnoreCase))
                {
                    return s.Index;
                }
            }
            foreach (WikiSection s in sections)
            {
                if (s.Title.IndexOf(wantedTitle, StringComparison.OrdinalIgnoreCase) >= 0)
                {
                    return s.Index;
                }
            }
            return -1;
        }


        public async Task<string> GetSectionHtmlAsync(string pageTitle, int sectionIndex)
        {
            Dictionary<string, string> q = new Dictionary<string, string>
            {
                { "action", "parse" },
                { "page", pageTitle },
                { "prop", "text" },
                { "section", sectionIndex.ToString() },
                { "format", "json" }
            };

            string url = BuildUrl(q);
            using (JsonDocument doc = await GetJsonAsync(url))
            {
                if (doc.RootElement.TryGetProperty("parse", out JsonElement parse) &&
                    parse.TryGetProperty("text", out JsonElement textObj) &&
                    textObj.TryGetProperty("*", out JsonElement html))
                {
                    return html.GetString() ?? "";
                }
            }
            return "";
        }
        
    }
}
