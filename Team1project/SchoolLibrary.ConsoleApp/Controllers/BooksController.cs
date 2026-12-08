using Microsoft.AspNetCore.Mvc;
using SchoolLibrary.Business;

namespace SchoolLibrary.ConsoleApp.Controllers;

public class BooksController : Controller
{
    private readonly BookService _bookService;

    public BooksController(BookService bookService)
    {
        _bookService = bookService;
    }

    public IActionResult Index(string? search)
    {
        var books = _bookService.SearchBooks(search);

        ViewBag.Search = search;

        return View(books);
    }

    public IActionResult Details(int id)
    {
        var book = _bookService.GetBook(id);

        if (book == null)
        {
            return NotFound();
        }

        return View(book);
    }
}