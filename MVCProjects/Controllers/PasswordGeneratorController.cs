using System.Security.Cryptography;
using Microsoft.AspNetCore.Mvc;
using MVCProjects.Models;

namespace MVCProjects.Controllers;

public class PasswordGeneratorController : Controller
{
    private const string UppercaseChars = "ABCDEFGHIJKLMNOPQRSTUVWXYZ";
    private const string LowercaseChars = "abcdefghijklmnopqrstuvwxyz";
    private const string NumberChars = "0123456789";
    private const string SymbolChars = "!@#$%&*_-+=?";

    [HttpGet]
    public IActionResult Index()
    {
        return View(new PasswordGeneratorViewModel());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Index(PasswordGeneratorViewModel model)
    {
        var charPool = BuildCharacterPool(model);
        if (!ModelState.IsValid || charPool.Length == 0)
        {
            if (charPool.Length == 0)
            {
                ModelState.AddModelError(string.Empty, "Selecciona al menos un tipo de caracter.");
            }

            return View(model);
        }

        model.GeneratedPassword = GeneratePassword(model.Length, charPool);
        return View(model);
    }

    private static string BuildCharacterPool(PasswordGeneratorViewModel model)
    {
        var pool = string.Empty;

        if (model.IncludeUppercase)
        {
            pool += UppercaseChars;
        }

        if (model.IncludeLowercase)
        {
            pool += LowercaseChars;
        }

        if (model.IncludeNumbers)
        {
            pool += NumberChars;
        }

        if (model.IncludeSymbols)
        {
            pool += SymbolChars;
        }

        return pool;
    }

    private static string GeneratePassword(int length, string pool)
    {
        var result = new char[length];
        var poolChars = pool.ToCharArray();
        var bytes = new byte[length];

        RandomNumberGenerator.Fill(bytes);

        for (var i = 0; i < length; i++)
        {
            result[i] = poolChars[bytes[i] % poolChars.Length];
        }

        return new string(result);
    }
}
