using Microsoft.AspNetCore.Mvc;
using SchoolLibrary.Services;

namespace SchoolLibrary.ConsoleApp.Controllers;

public class GenresController : Controller
{
    private readonly GenreService _genreService;

    public GenresController(GenreService genreService)
    {
        _genreService = genreService;
    }

    public IActionResult Index()
    {
        var genres = _genreService.GetAll();
        return View(genres);
    }

    [HttpGet]
    public IActionResult Create()
    {
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Create(string name)
    {
        var result = _genreService.Create(name);

        if (!result.Success)
        {
            ViewBag.Error = result.Message;
            ViewBag.Name = name;
            return View();
        }

        TempData["Success"] = result.Message;
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public IActionResult Edit(int id)
    {
        var genre = _genreService.GetById(id);

        if (genre == null)
            return NotFound();

        return View(genre);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Edit(int id, string name)
    {
        var result = _genreService.Rename(id, name);

        if (!result.Success)
        {
            var genre = _genreService.GetById(id);

            if (genre == null)
                return NotFound();

            ViewBag.Error = result.Message;
            ViewBag.Name = name;

            return View(genre);
        }

        TempData["Success"] = result.Message;
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Delete(int id)
    {
        var result = _genreService.Delete(id);

        TempData[result.Success ? "Success" : "Error"] = result.Message;

        return RedirectToAction(nameof(Index));
    }
}