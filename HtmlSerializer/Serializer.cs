using System.Text.RegularExpressions;

namespace HtmlSerializer
{
    public class Serializer
    {
        public async Task<string> Load(string url)
        {
            HttpClient client = new HttpClient();
            var response = await client.GetAsync(url);
            var html = await response.Content.ReadAsStringAsync();
            return html;
        }

        public HtmlElement Serialize(string html)
        {
            // פירוק לפי תגיות: התגיות נשמרות בתוצאה, והטקסט שביניהן נשאר כחלק נפרד
            var parts = Regex.Split(html, "(<[^>]*>)")
                .Select(part => Regex.Replace(part, @"\s+", " ").Trim())
                .Where(part => part.Length > 0);

            // אוביקט השורש, ומשתנה שמחזיק את האלמנט הנוכחי בכל איטרציה
            HtmlElement root = new HtmlElement();
            HtmlElement current = root;

            foreach (var part in parts)
            {
                if (!part.StartsWith("<"))
                {
                    current.InnerHtml = part;
                    continue;
                }

                string tag = part.Substring(1, part.Length - 2).Trim();
                string firstWord = tag.Split(' ')[0];

                if (firstWord == "/html")
                    break;

                if (firstWord.StartsWith("/"))
                {
                    if (current.Parent != null)
                        current = current.Parent;
                    continue;
                }

                string tagName = firstWord.TrimEnd('/');
                if (!HtmlHelper.Instance.HtmlTags.Contains(tagName))
                {
                    current.InnerHtml = part;
                    continue;
                }

                var element = CreateElement(tagName, tag.Substring(firstWord.Length));
                element.Parent = current;
                current.Children.Add(element);

                bool isSelfClosing = tag.EndsWith("/") || HtmlHelper.Instance.HtmlVoidTags.Contains(tagName);
                if (!isSelfClosing)
                    current = element;
            }

            return root;
        }

        private static readonly Regex AttributeRegex = new Regex("([^\\s=/]+)=([\"'])(.*?)\\2");

        private HtmlElement CreateElement(string tagName, string attributesString)
        {
            var element = new HtmlElement { Name = tagName };

            var attributes = AttributeRegex.Matches(attributesString);
            foreach (Match attribute in attributes)
            {
                string name = attribute.Groups[1].Value;
                string value = attribute.Groups[3].Value;
                element.Attributes.Add(attribute.Value);

                if (name == "class")
                    element.Classes.AddRange(value.Split(' ', StringSplitOptions.RemoveEmptyEntries));
                else if (name == "id")
                    element.Id = value;
            }

            return element;
        }
    }
}
