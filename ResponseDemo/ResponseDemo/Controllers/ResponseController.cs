using Microsoft.AspNetCore.Mvc;
using ResponseDemo.Models;
using System.Text;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace ResponseDemo.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ResponseController : ControllerBase
{
    // 1.Возврат простого текста
    [HttpGet("text")]
    public string GetText()
    {
        return "Это простой текстовый ответ";
    }

    // 2.Возврат JSON объекта
    [HttpGet("json")]
    public Product GetJson()
    {
        return new Product
        {
            Id = 1,
            Name = "Ноутбук",
            Price = 50000,
            Category = "Электроника"
        };
    }

    // 3.Возврат JSON массива
    [HttpGet("json-array")]
    public List<Product> GetJsonArray()
    {
        return new List<Product>
        {
            new Product { Id = 1, Name = "Ноутбук", Price = 50000, Category = "Электроника" },
            new Product { Id = 2, Name = "Мышь", Price = 1000, Category = "Аксессуары" },
            new Product { Id = 3, Name = "Клавиатура", Price = 2000, Category = "Аксессуары" }
        };
    }

    // 4.Возврат HTML
    [HttpGet("html")]
    public ContentResult GetHtml()
    {
        var html = """
            <!DOCTYPE html>
            <html>
            <head>
                <title>HTML Response</title>
                <style>
                    body { font-family: Arial, sans-serif; padding: 20px; }
                    .container { max-width: 800px; margin: 0 auto; }
                    .product { border: 1px solid #ddd; padding: 15px; margin: 10px 0; }
                </style>
            </head>
            <body>
                <div class="container">
                    <h1>HTML server response</h1>
                    <div class="product">
                        <h3>product </h3>
                        <p><strong>name:</strong> cool laptop </p>
                        <p><strong>price:</strong> 50 000 rub.</p>
                    </div>
                    <p>This HTML was generated on the server!</p>
                </div>
            </body>
            </html>
            """;

        return Content(html, "text/html");
    }

    // 5.Возврат файла (текстового)
    [HttpGet("file")]
    public IActionResult GetFile()
    {
        var content = "Это содержимое текстового файла\nСоздано: " + DateTime.Now;
        var bytes = Encoding.UTF8.GetBytes(content);

        return File(bytes, "text/plain", "example.txt");
    }

    // 6.Возврат статус кодов
    [HttpGet("status/{code}")]
    public IActionResult GetStatus(int code)
    {
        return code switch
        {
            200 => Ok("Запрос успешно обработан"),
            201 => Created("/api/product/1", new { id = 1, name = "Новый товар" }),
            400 => BadRequest("Неверный запрос"),
            404 => NotFound("Ресурс не найден"),
            500 => StatusCode(500, "Внутренняя ошибка сервера"),
            _ => StatusCode(code, $"Статус код: {code}")
        };
    }

    // 7.Перенаправление (Redirect)
    [HttpGet("redirect")]
    public IActionResult RedirectExample()
    {
        return Redirect("/api/Response/text");
    }

    // 8.Возврат XML
    [HttpGet("xml")]
    public IActionResult GetXml()
    {
        var xml = """
            <?xml version="1.0" encoding="UTF-8"?>
            <product>
                <id>1</id>
                <name>Ноутбук</name>
                <price>50000</price>
                <category>Электроника</category>
            </product>
            """;

        return Content(xml, "application/xml");
    }

    // 9.Кастомный результат
    [HttpGet("custom")]
    public IActionResult GetCustom()
    {
        var data = new
        {
            Message = "Кастомный ответ",
            Timestamp = DateTime.Now,
            Version = "1.0",
            Data = new { Id = 1, Name = "Тестовый объект" }
        };

        return new ObjectResult(data)
        {
            StatusCode = 202,
            ContentTypes = { "application/json" }
        };
    }
}

