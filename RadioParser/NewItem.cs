using static System.Runtime.InteropServices.JavaScript.JSType;

namespace RadioParser
{
    public class NewItem
    {
        public string Title { get; set; } = "";
        public DateTime Date { get; set; }
        public string Link { get; set; } = "";

        public NewItem(string title, DateTime date, string link)
        {
            Title = title;
            Date = date;
            Link = link;
        }
        public NewItem() { }
    }
}
