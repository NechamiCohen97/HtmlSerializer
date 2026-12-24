using System.Text.Json;

namespace HtmlSerializer
{
    public class HtmlHelper
    {
        private static readonly HtmlHelper _instance = new HtmlHelper();
        public static HtmlHelper Instance => _instance;

        public string[] HtmlTags { get; set; }
        public string[] HtmlVoidTags { get; set; }

        private HtmlHelper()
        {
            string tagsJson = File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "HtmlTags.json"));
            HtmlTags = JsonSerializer.Deserialize<string[]>(tagsJson);

            string voidTagsJson = File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "HtmlVoidTags.json"));
            HtmlVoidTags = JsonSerializer.Deserialize<string[]>(voidTagsJson);
        }
    }
}
