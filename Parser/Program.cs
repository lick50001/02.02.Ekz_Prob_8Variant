using HtmlAgilityPack;
using System.Diagnostics;
using System.Globalization;
using System.Net;
using System.Net.Sockets;
using System.Reflection.Metadata.Ecma335;
using System.Text;
using System.Text.Json;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace RadioParser
{
    public class Program
    {
        static string latestJson = "[]";
        static void Main()
        {
            CultureInfo ru = new CultureInfo("ru-RU");
            Trace.Listeners.Add(new TextWriterTraceListener("log.txt"));
            Trace.AutoFlush = true;

            Console.WriteLine("Введите период обновления");
            int second = int.Parse(Console.ReadLine());

            Console.WriteLine("Введите дату новости(dd.MM.yyyy)");
            DateTime Date = DateTime.ParseExact(Console.ReadLine(), "dd.MM.yyyy", null);

            HttpClient client = new HttpClient();

            Task.Run(() =>
            {
                TcpListener server = new TcpListener(IPAddress.Any, 5000);
                server.Start();

                while (true)
                {
                    using TcpClient client = server.AcceptTcpClient();
                    using NetworkStream stream = client.GetStream();

                    byte[] data = Encoding.UTF8.GetBytes(latestJson);
                    stream.Write(data, 0, data.Length);
                }
            });
            while (true)
            {
                HttpResponseMessage response = client.GetAsync("https://prk.perm.ru/novosti-i-sobytiya").Result;
                string html = response.Content.ReadAsStringAsync().Result;

                Trace.WriteLine("Status " + response.StatusCode);
                Trace.WriteLine("html " + html);

                HtmlDocument doc = new HtmlDocument();
                doc.LoadHtml(html);
                var cards = doc.DocumentNode.SelectNodes("//div[contains(@class, 'news__elem')]");
                List<NewItem> newLIst = new List<NewItem>();
                foreach (var card in cards)
                {
                    var TitleNode = card.SelectSingleNode(".//a[contains(@class, 'news__title')]");
                    var DateNode = card.SelectSingleNode(".//div[contains(@class, 'news__date')]");

                    if (TitleNode == null || DateNode == null)
                        continue;

                    var title = WebUtility.HtmlDecode(TitleNode.InnerText.Trim());
                    DateTime date = DateTime.Parse(DateNode.InnerText.Trim(), ru);
                    string link = "https://prk.perm.ru" + TitleNode.GetAttributeValue("href", "");

                    if (Date.Day != date.Day || Date.Month != date.Month || Date.Year != date.Year)
                        continue;

                    Console.WriteLine($"{title} | {date:dd.MM.yyyy} | {link}");
                    newLIst.Add(new NewItem ( title, date, link ));
                }
                latestJson = JsonSerializer.Serialize(newLIst);
                Thread.Sleep(second * 1000);
            }
        }
    }
}