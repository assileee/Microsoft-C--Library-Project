1. OOP
    Location: All Models (Models/ folder)

_Encapsulation:_

    // Example: Author.cs
       public class Author
       {
       [Key]
       public int Id { get; set; }  // Private backing, public property
    
       [Required, MaxLength(100)]
       public string Name { get; set; } = string.Empty;
       }

_Inheritance_:

   Location: All DTO files (DTO/ folder)

    / Example: AuthorDtos.cs
    public class CreateAuthorDto { ... }
    public class UpdateAuthorDto : CreateAuthorDto  // ⬅️ INHERITANCE
    {
    public int Id { get; set; }
    }

_Abstraction:_

  Location: All Service files (Services/ folder)

    // Example: BookService.cs
    public interface IBookService { ... }  // ⬅️ ABSTRACTION
    public class BookService : IBookService { ... }

_Polymorphism:_

  Location: All Controllers (Controllers/ folder)

    // Example: BookController.cs
    public class BookController
    {
    private readonly IBookService _service;  // ⬅️ POLYMORPHISM
    // Works with any implementation of IBookService
    }

2. DEPENDENCY INJECTION

_Registration:_

  Location: Program.cs (lines 7-14)

    // Services registered in DI container
    builder.Services.AddDbContext<Library_AppContext>(...);
    builder.Services.AddScoped<IAuthorService, AuthorService>();
    builder.Services.AddScoped<IBookService, BookService>();
    builder.Services.AddScoped<IGenreService, GenreService>();
    builder.Services.AddScoped<IReviewService, ReviewService>();

_Constructor Injection in Controllers:_

  Location: All Controllers (Controllers/ folder)

    // Example: BookController.cs
    public BookController(IBookService bookService)  // ⬅️ DI HERE
    {
    _bookService = bookService;
    }

_Constructor Injection in Services:_

Location: All Services (Services/ folder)
    
    // Example: BookService.cs
    public BookService(Library_AppContext ctx)  // ⬅️ DI HERE
    {
    _ctx = ctx;
    }

3. SERVICE CLASSES

Location: Services/ folder

_AuthorService.cs_

Interface: IAuthorService
Class: AuthorService
Methods: GetAllAsync, GetByIdAsync, CreateAsync, UpdateAsync, DeleteAsync


_BookService.cs_

Interface: IBookService
Class: BookService
Methods: GetAllAsync, GetByIdAsync, CreateAsync, UpdateAsync, DeleteAsync


_GenreService.cs_

Interface: IGenreService
Class: GenreService
Methods: GetAllAsync, GetByIdAsync, CreateAsync, UpdateAsync, DeleteAsync


_ReviewService.cs_

Interface: IReviewService
Class: ReviewService
Methods: GetAllAsync, GetByBookIdAsync, GetByIdAsync, CreateAsync, UpdateAsync, DeleteAsync


4. Database Relationships 

Location: Library_AppContext.cs (OnModelCreating method)

_Tables:_

Authors (Models/Author.cs)
Books (Models/Book.cs)
Genres (Models/Genre.cs)
BookGenres (Models/BookGenre.cs) - Junction table
Reviews (Models/Review.cs)

_Relationships:_

One-to-Many: Author → Books

    // Library_AppContext.cs, line ~38
    modelBuilder.Entity<Book>()
    .HasOne(b => b.Author)
    .WithMany(a => a.Books)
    .HasForeignKey(b => b.AuthorId)
    .OnDelete(DeleteBehavior.Restrict);

One-to-Many: Book → Reviews

    // Library_AppContext.cs, line ~55
    modelBuilder.Entity<Review>()
    .HasOne(r => r.Book)
    .WithMany(b => b.Reviews)
    .HasForeignKey(r => r.BookId)
    .OnDelete(DeleteBehavior.Cascade);

Many-to-Many: Book ↔ Genre (via BookGenre)

    // Library_AppContext.cs, lines ~44-53
    modelBuilder.Entity<BookGenre>()
    .HasOne(bg => bg.Book)
    .WithMany(b => b.BookGenres)
    .HasForeignKey(bg => bg.BookId);
    
    modelBuilder.Entity<BookGenre>()
    .HasOne(bg => bg.Genre)
    .WithMany(g => g.BookGenres)
    .HasForeignKey(bg => bg.GenreId);

5. Exception Handling 

_In Controllers:_

Location: All Controllers (Controllers/ folder)

    // Example: BookController.cs, POST method
    try
    {
    var created = await _bookService.CreateAsync(dto);
    return CreatedAtAction(...);
    }
    catch (ArgumentException ex)
    {
    return BadRequest(new { error = ex.Message });
    }

_Global Exception Middleware:_

Location: Middleware/GlobalExceptionHandlerMiddleware.cs

    public async Task InvokeAsync(HttpContext context)
    {
    try
    {
    await _next(context);
    }
    catch (Exception ex)
    {
    // Handles all unhandled exceptions
    await HandleExceptionAsync(context, ex);
    }
    }

Registered in: Program.cs, line ~33

    app.UseGlobalExceptionHandler();

_In Services:_

Location: All Service classes

    // Example: BookService.cs
    if (!await _ctx.Authors.AnyAsync(a => a.Id == dto.AuthorId))
    throw new ArgumentException("AuthorId does not exist.");
    
    if (dto.PublishedDate.Date > DateTime.UtcNow.Date)
    throw new ArgumentException("Published date cannot be in the future.");

6. Attributes

_Data Annotations:_

Location: All Model files (Models/ folder)

    c// Example: Book.cs
    [Key]                              // Primary key
    [Required]                         // Required field
    [MaxLength(150)]                   // Max length constraint
    [ForeignKey(nameof(Author))]       // Foreign key

    csharp// Example: Review.cs
    [Range(1, 5, ErrorMessage = "Rating must be between 1 and 5")]

_Controller Attributes:_

Location: All Controllers (Controllers/ folder)

    [ApiController]                    // API controller behavior
    [Route("api/[controller]")]        // Routing
    [HttpGet]                          // GET method
    [HttpPost]                         // POST method
    [HttpPut("{id}")]                  // PUT method with route parameter
    [HttpDelete("{id}")]               // DELETE method

_Custom Validation:_

Location: Model files that implement IValidatableObject

    // Example: Author.cs
    public class Author : IValidatableObject
    {
    public IEnumerable<ValidationResult> Validate(ValidationContext _)
    {
    if (DateOfBirth.Date > DateTime.UtcNow.Date)
    yield return new ValidationResult("Date of birth cannot be in the future.");
    }
    }

7. Middleware 

Location: Middleware/ folder

Request Logging Middleware_

   File: Middleware/RequestLoggingMiddleware.cs

    public class RequestLoggingMiddleware
    {
    public async Task InvokeAsync(HttpContext context)
    {
    // Logs request details
    _logger.LogInformation("Incoming request: {Method} {Path}", ...);
    await _next(context);
    // Logs response details
    }
    }

_Global Exception Handler Middleware_

    public class GlobalExceptionHandlerMiddleware
    {
    public async Task InvokeAsync(HttpContext context)
    {
    try { await _next(context); }
    catch (Exception ex) { /* Handle globally */ }
    }
    }

Both registered in: Program.cs, lines 33-34

    app.UseGlobalExceptionHandler();
    app.UseRequestLogging();




