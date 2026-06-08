using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SmsTask.Server.Models;

namespace SmsTask.Server.Controllers;

[Authorize]
[ApiController]
[Route("api/[controller]")]
public class MenuController : ControllerBase
{
    [HttpPost]
    public IActionResult Index([FromBody] CommandRequest request)
    {
        switch (request.Command)
        {
            case "GetMenu":
                return Ok(GetMenuResponse());

            case "SendOrder":
                return Ok(new
                {
                    Command = "SendOrder",
                    Success = true,
                    ErrorMessage = "",
                    Data = new
                    {
                        OrderId = Guid.NewGuid()
                    }
                });

            default:
                return Ok(new
                {
                    Command = request.Command,
                    Success = false,
                    ErrorMessage = $"Unknown command '{request.Command}'",
                    Data = (object?)null
                });
        }
    }

    private static object GetMenuResponse()
    {
        return new
        {
            Command = "GetMenu",
            Success = true,
            ErrorMessage = "",
            Data = new
            {
                MenuItems = new[]
                {
                    new
                    {
                        Id = "5979224",
                        Article = "A1004292",
                        Name = "Каша гречневая",
                        Price = 50,
                        IsWeighted = false,
                        FullPath = @"ПРОИЗВОДСТВО\Гарниры",
                        Barcodes = new[]
                        {
                            "57890975627974236429"
                        }
                    },
                    new
                    {
                        Id = "9084246",
                        Article = "A1004293",
                        Name = "Конфеты Коровка",
                        Price = 300,
                        IsWeighted = true,
                        FullPath = @"ДЕСЕРТЫ\Развес",
                        Barcodes = Array.Empty<string>()
                    }
                }
            }
        };
    }
}
