using ASP2.Models;
using Microsoft.AspNetCore.Mvc;

namespace ASP2.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BooksController : ControllerBase
    {
        private readonly static List<Book> _books = new List<Book>
        {
            new Book
            {
                Id = 1,
                Title = "The Great Gatsby",
                Author = "F. Scott Fitzgerald",
                Category = "Classic",
                Price = 15,
                Stock = 10,
                PageCount = 180,
                PublishedYear = 1925,
                IsAvailable = true
            },
            new Book
            {
                Id = 2,
                Title = "1984",
                Author = "George Orwell",
                Category = "Dystopian",
                Price = 20,
                Stock = 8,
                PageCount = 328,
                PublishedYear = 1949,
                IsAvailable = true
            },
            new Book
            {
                Id = 3,
                Title = "The Hobbit",
                Author = "J.R.R. Tolkien",
                Category = "Fantasy",
                Price = 25,
                Stock = 5,
                PageCount = 310,
                PublishedYear = 1937,
                IsAvailable = true
            },
            new Book
            {
                Id = 4,
                Title = "Harry Potter",
                Author = "J.K. Rowling",
                Category = "Fantasy",
                Price = 30,
                Stock = 0,
                PageCount = 400,
                PublishedYear = 1997,
                IsAvailable = false
            },
            new Book
            {
                Id = 5,
                Title = "The Alchemist",
                Author = "Paulo Coelho",
                Category = "Novel",
                Price = 18,
                Stock = 7,
                PageCount = 208,
                PublishedYear = 1988,
                IsAvailable = true
            },
            new Book
            {
                Id = 6,
                Title = "Atomic Habits",
                Author = "James Clear",
                Category = "Self-help",
                Price = 22,
                Stock = 12,
                PageCount = 320,
                PublishedYear = 2018,
                IsAvailable = true
            }
        };

        [HttpGet]
        public ActionResult<List<Book>> GetAll()
        {
            return Ok(_books);
        }

        [HttpGet("{id:int}")]
        public ActionResult<Book> GetById(int id)
        {
            var book = _books.FirstOrDefault(x => x.Id == id);

            if (book == null)
            {
                return NotFound();
            }

            return Ok(book);
        }

        [HttpPost]
        public ActionResult<Book> Create(Book book)
        {
            if (string.IsNullOrWhiteSpace(book.Title) ||
                string.IsNullOrWhiteSpace(book.Author) ||
                string.IsNullOrWhiteSpace(book.Category))
            {
                return BadRequest();
            }

            if (book.Price <= 0 ||
                book.Stock < 0 ||
                book.PageCount <= 0)
            {
                return BadRequest();
            }

            if (book.PublishedYear < 1000 ||
                book.PublishedYear > DateTime.Now.Year)
            {
                return BadRequest();
            }

            book.Id = _books.Max(x => x.Id) + 1;

            _books.Add(book);

            return CreatedAtAction(nameof(GetById), new { id = book.Id }, book);
        }

        [HttpPut("{id:int}")]
        public IActionResult Update(int id, Book book)
        {
            var existingBook = _books.FirstOrDefault(x => x.Id == id);

            if (existingBook == null)
            {
                return NotFound();
            }

            if (string.IsNullOrWhiteSpace(book.Title) ||
                string.IsNullOrWhiteSpace(book.Author) ||
                string.IsNullOrWhiteSpace(book.Category))
            {
                return BadRequest();
            }

            if (book.Price <= 0 ||
                book.Stock < 0 ||
                book.PageCount <= 0)
            {
                return BadRequest();
            }

            if (book.PublishedYear < 1000 ||
                book.PublishedYear > DateTime.Now.Year)
            {
                return BadRequest();
            }

            existingBook.Title = book.Title;
            existingBook.Author = book.Author;
            existingBook.Category = book.Category;
            existingBook.Price = book.Price;
            existingBook.Stock = book.Stock;
            existingBook.PageCount = book.PageCount;
            existingBook.PublishedYear = book.PublishedYear;
            existingBook.IsAvailable = book.IsAvailable;

            return NoContent();
        }

        [HttpPatch("{id:int}/stock")]
        public IActionResult UpdateStock(int id, int stock)
        {
            if (stock < 0)
            {
                return BadRequest();
            }

            var book = _books.FirstOrDefault(x => x.Id == id);

            if (book == null)
            {
                return NotFound();
            }

            book.Stock = stock;

            return Ok(book);
        }

        [HttpDelete("{id:int}")]
        public IActionResult Delete(int id)
        {
            var book = _books.FirstOrDefault(x => x.Id == id);

            if (book == null)
            {
                return NotFound();
            }

            _books.Remove(book);

            return NoContent();
        }

        [HttpGet("search")]
        public ActionResult<List<Book>> Search(string title)
        {
            var books = _books.Where(x =>
                x.Title.Contains(title, StringComparison.OrdinalIgnoreCase));

            return Ok(books);
        }

        [HttpGet("author")]
        public ActionResult<List<Book>> GetByAuthor(string name)
        {
            var books = _books.Where(x =>
                x.Author.Equals(name, StringComparison.OrdinalIgnoreCase));

            return Ok(books);
        }

        [HttpGet("category/{category}")]
        public ActionResult<List<Book>> GetByCategory(string category)
        {
            var books = _books.Where(x =>
                x.Category.Equals(category, StringComparison.OrdinalIgnoreCase));

            return Ok(books);
        }

        [HttpGet("filter")]
        public ActionResult<List<Book>> Filter(decimal minPrice, decimal maxPrice)
        {
            if (minPrice < 0 || maxPrice < 0 || minPrice > maxPrice)
            {
                return BadRequest();
            }

            var books = _books.Where(x =>
                x.Price >= minPrice && x.Price <= maxPrice);

            return Ok(books);
        }

        [HttpGet("available")]
        public ActionResult<List<Book>> GetAvailable()
        {
            var books = _books.Where(x =>
                x.Stock > 0 && x.IsAvailable);

            return Ok(books);
        }

        [HttpGet("year/{year:int}")]
        public ActionResult<List<Book>> GetByYear(int year)
        {
            var books = _books.Where(x =>
                x.PublishedYear == year);

            return Ok(books);
        }

        [HttpGet("sorted")]
        public ActionResult<List<Book>> Sort(string direction = "asc")
        {
            if (direction == "asc")
            {
                return Ok(_books.OrderBy(x => x.Price));
            }

            if (direction == "desc")
            {
                return Ok(_books.OrderByDescending(x => x.Price));
            }

            return BadRequest();
        }

        [HttpGet("statistics")]
        public IActionResult Statistics()
        {
            var result = new
            {
                totalBooks = _books.Count,
                totalStock = _books.Sum(x => x.Stock),
                averagePrice = _books.Average(x => x.Price),
                minimumPrice = _books.Min(x => x.Price),
                maximumPrice = _books.Max(x => x.Price)
            };

            return Ok(result);
        }
    }
}