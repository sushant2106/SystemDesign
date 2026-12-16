using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using BookCrud.Data;
using BookCrud.Models;
using Microsoft.EntityFrameworkCore;
using BookCrud.DTO;

namespace BookCrud.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BookController : ControllerBase
    {
        private readonly AppDbContext _db;

        public BookController(AppDbContext db)
        {
            _db = db;
        }

        [HttpPost]
        public async Task<ActionResult<string>> CreateBook(Book book)
        {
           await  _db.Books.AddAsync(book);
          //  _db.SaveChanges();
            await _db.SaveChangesAsync();  
            return Ok("Book created successfully");
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Book>>> GetAllBooks()
        {  

            //var books2=_db.Books.AsNoTracking().Select(book => new BookResonseDTO(
               
            //    book.Title,
            //    book.Description,
            //    book.Author,
            //    book.Price

            //)).OrderBy(book => book.Price).ToList();

            //_db.Books.AsNoTracking().FirstOrDefault(book => book.Id == id);
            //deffered execution
            var books = await  _db.Books.Where(book => book.Price > 1000).ToListAsync();//expression tree
            if(books == null)
            {
                return    NotFound("No books found");
            }
            return Ok(books);


       

       


        }

        [HttpGet("pagination/{pageNumber:int}/{pageSize:int}")]
        public ActionResult<IEnumerable<Book>> GetBooksByPage(int pageNumber, int pageSize)
        {
            //var books=_db.Books.AsNoTracking().Skip((pageNumber - 1) * pageSize).Take(pageSize).ToList();

            var books = _db.Books.AsNoTracking().Select(book => new BookResonseDTO(
                book.Title,
                book.Description,
                book.Author,
                book.Price
            )).Skip((pageNumber - 1) * pageSize).Take(pageSize).ToList();



            return Ok(books);

        }


        [HttpGet("{id:int}")]
        public ActionResult<Book> GetBook(int id)
        {
            var book = _db.Books.Find(id);
            //_db.Books.AsNoTracking().FirstOrDefault(book => book.Id == id);
            //_db.Books.AsNoTracking().First(book => book.Id == id);
            //SingleOrDefault 
            //Single
            //Any --> boolean return 
            if (book == null)
            {
                return NotFound("Book not found");
            }
            return Ok(book);
        }

        [HttpPut("{id:int}")]
        public ActionResult<Book> UpdateBook( Book newBook,int id)
        {
            var existingBook = _db.Books.Find(id);
            if (existingBook == null)
            {
                return NotFound("Book not found");
            }

           // _db.Books.Update(newBook);
           existingBook.Author = newBook.Author;
           existingBook.Title = newBook.Title;
            existingBook.Description = newBook.Description;
            existingBook.Price= newBook.Price;


            _db.SaveChanges();
            return Ok(existingBook);
        }

        [HttpDelete("{id:int")]
        public ActionResult<string> DeleteBook(int id)
        {
            var book = _db.Books.Find(id);
            if (book == null)
            {
                return NotFound("Book not found");
            }
            _db.Books.Remove(book);
            _db.SaveChanges();
            return Ok("Book deleted successfully");

        }

        

    }
}
