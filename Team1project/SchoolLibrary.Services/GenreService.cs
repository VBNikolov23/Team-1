using SchoolLibrary.Services;
using SchoolLibrary.Data.Models;
using SchoolLibrary.Data.Repositories;

namespace SchoolLibrary.Services;

public class GenreService
{
    private readonly IGenreRepository _repository;

    public GenreService(IGenreRepository repository)
    {
        _repository = repository;
    }

    public List<Genre> GetAll()
    {
        return _repository.GetAll();
    }

    public Genre? GetById(int id)
    {
        return _repository.GetById(id);
    }

    public OperationResult Create(string name)
    {
        name = name?.Trim() ?? "";

        if (string.IsNullOrWhiteSpace(name))
            return OperationResult.Fail("Името на жанра е задължително.");

        if (name.Length > 50)
            return OperationResult.Fail("Името не може да е повече от 50 символа.");

        if (_repository.NameExists(name))
            return OperationResult.Fail("Вече съществува жанр с това име.");

        _repository.Add(new Genre { Name = name });

        return OperationResult.Ok("Жанрът е добавен успешно.");
    }

    public OperationResult Rename(int id, string name)
    {
        var genre = _repository.GetById(id);

        if (genre == null)
            return OperationResult.Fail("Жанрът не е намерен.");

        name = name?.Trim() ?? "";

        if (string.IsNullOrWhiteSpace(name))
            return OperationResult.Fail("Името на жанра е задължително.");

        if (name.Length > 50)
            return OperationResult.Fail("Името не може да е повече от 50 символа.");

        if (_repository.NameExists(name, id))
            return OperationResult.Fail("Вече съществува жанр с това име.");

        genre.Name = name;

        _repository.Update(genre);

        return OperationResult.Ok("Жанрът е преименуван успешно.");
    }

    public OperationResult Delete(int id)
    {
        var genre = _repository.GetById(id);

        if (genre == null)
            return OperationResult.Fail("Жанрът не е намерен.");

        int bookCount = genre.Books.Count;

        if (bookCount > 0)
            return OperationResult.Fail(
                $"Жанрът не може да бъде изтрит, защото съдържа {bookCount} книги.");

        _repository.Delete(genre);

        return OperationResult.Ok("Жанрът е изтрит успешно.");
    }
}