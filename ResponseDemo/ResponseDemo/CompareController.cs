using Microsoft.AspNetCore.Mvc;
using ResponseDemo.Models;

namespace ResponseDemo.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CompareController : ControllerBase
{
    // Два разных способа вернуть тот же результат

    // Способ 1: Автоматическая сериализация в JSON
    [HttpGet("auto-json")]
    public Product GetProductAutoJson()
    {
        return new Product
        {
            Id = 1,
            Name = "Автоматический JSON",
            Price = 1000,
            Category = "Тест"
        };
    }

    // Способ 2: Явное указание результата
    [HttpGet("manual-json")]
    public IActionResult GetProductManualJson()
    {
        var product = new Product
        {
            Id = 1,
            Name = "Ручной JSON",
            Price = 1000,
            Category = "Тест"
        };

        return Ok(product); // Явно указываем статус 200 и объект
    }

    // Способ 3: Кастомный формат
    [HttpGet("custom-format")]
    public IActionResult GetCustomFormat()
    {
        var product = new Product
        {
            Id = 1,
            Name = "Кастомный формат",
            Price = 1000,
            Category = "Тест"
        };

        // Возвращаем в другом формате
        return Ok(new
        {
            success = true,
            data = product,
            timestamp = DateTime.Now
        });
    }
}