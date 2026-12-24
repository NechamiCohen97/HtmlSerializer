using HtmlSerializer;

var serializer = new Serializer();

var html = await serializer.Load("https://www.medugam1000.com");
var root = serializer.Serialize(html);

var selector = Selector.Parse("div .s123-js-pjax");
var elements = root.FindElements(selector);

Console.WriteLine($"Found {elements.Count} elements:");
foreach (var element in elements)
    Console.WriteLine($"<{element.Name} id=\"{element.Id}\" class=\"{string.Join(" ", element.Classes)}\">");
