using System.Text.RegularExpressions;

namespace HtmlSerializer
{
    public class Selector
    {
        public string TagName { get; set; }
        public string Id { get; set; }
        public List<string> Classes { get; set; } = new List<string>();

        public Selector Parent { get; set; }
        public Selector Child { get; set; }

        public static Selector Parse(string query)
        {
            var levels = query.Split(' ', StringSplitOptions.RemoveEmptyEntries);

            Selector root = new Selector();
            Selector current = root;

            for (int i = 0; i < levels.Length; i++)
            {
                // פירוק לפי # ו-. תוך שמירת המפריד בתחילת כל חלק
                var parts = Regex.Split(levels[i], "(?=[#.])");

                foreach (var part in parts)
                {
                    if (part.StartsWith("#"))
                        current.Id = part.Substring(1);
                    else if (part.StartsWith("."))
                        current.Classes.Add(part.Substring(1));
                    else if (HtmlHelper.Instance.HtmlTags.Contains(part))
                        current.TagName = part;
                }

                if (i < levels.Length - 1)
                {
                    var child = new Selector { Parent = current };
                    current.Child = child;
                    current = child;
                }
            }

            return root;
        }
    }
}
