namespace HtmlSerializer
{
    public static class HtmlElementExtensions
    {
        public static HashSet<HtmlElement> FindElements(this HtmlElement element, Selector selector)
        {
            var result = new HashSet<HtmlElement>();
            FindElements(element, selector, result);
            return result;
        }

        private static void FindElements(HtmlElement element, Selector selector, HashSet<HtmlElement> result)
        {
            // Descendants מחזירה גם את האלמנט עצמו, ולכן מסננים אותו כדי לקבל רק צאצאים
            var descendants = element.Descendants().Where(e => e != element);
            var filtered = descendants.Where(e => IsMatch(e, selector)).ToList();

            // תנאי עצירה: הגענו לסלקטור האחרון
            if (selector.Child == null)
            {
                foreach (var match in filtered)
                    result.Add(match);
                return;
            }

            // הפעלת הריקורסיה על הרשימה המסוננת עם הסלקטור הבא
            foreach (var match in filtered)
                FindElements(match, selector.Child, result);
        }

        private static bool IsMatch(HtmlElement element, Selector selector)
        {
            if (selector.TagName != null && element.Name != selector.TagName)
                return false;
            if (selector.Id != null && element.Id != selector.Id)
                return false;
            return selector.Classes.All(c => element.Classes.Contains(c));
        }
    }
}
