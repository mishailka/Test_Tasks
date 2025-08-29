using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using OpenQA.Selenium.Support.UI;
using System;
using System.IO;
using System.Net;
using System.Net.Http;
using System.Threading.Tasks;

class Program
{
    static void Main()
    {
        string searchText = "котики и собачки";

        var options = new ChromeOptions();
        options.AddArgument("--start-maximized");

        using (IWebDriver driver = new ChromeDriver(options))
        {
            driver.Navigate().GoToUrl("https://yandex.ru/images/");

            WebDriverWait wait = new WebDriverWait(driver, TimeSpan.FromSeconds(10));

            // Находим активное поле для ввода - textarea, а не input
            IWebElement searchBox = wait.Until(d => d.FindElement(By.CssSelector("textarea.HeaderForm-Input")));

            // Скроллим к элементу и кликаем по нему
            ((IJavaScriptExecutor)driver).ExecuteScript("arguments[0].scrollIntoView(true);", searchBox);
            searchBox.Click();
            System.Threading.Thread.Sleep(1000);
            // Вводим текст и нажимаем Enter
            searchBox.SendKeys(searchText);
            System.Threading.Thread.Sleep(1000);
            searchBox.SendKeys(Keys.Enter);

            // Ждем, чтобы результаты загрузились
            System.Threading.Thread.Sleep(1000);
            Console.WriteLine("Поиск завершен!");

            var cat = driver.FindElement(By.CssSelector("[class = 'Link ImagesContentImage-Cover']"));
            cat.Click();

            System.Threading.Thread.Sleep(1000);

            // Берем первую картинку
            IWebElement firstImage = driver.FindElement(By.CssSelector("[alt = 'Picture background']"));

            // Получаем ссылку
            string src = firstImage.GetAttribute("src") ?? firstImage.GetAttribute("data-src");
            Console.WriteLine(src);


            if (src.StartsWith("//"))
                src = "https:" + src;

            Console.WriteLine("Скачиваем изображение: " + src);
            SaveImage(src, "image.jpg");
            Console.WriteLine("Изображение сохранено как image.jpg");
        }
    }
    // Синхронный метод для скачивания и сохранения изображения
    static void SaveImage(string url, string fileName)
    {
        using (WebClient client = new WebClient())
        {
            client.DownloadFile(url, fileName);
        }
    }
}
