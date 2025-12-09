
using System;
using System.Linq;
using Xunit;
using MyLibrary2.Application;
using MyLibrary2.Application.Interfaces;
using MyLibrary2.Domain.Errors;
using MyLibrary2.Infrastructure;

namespace MyLibrary2.Tests
{
    // Unit tests for BookService
    public class BookServiceTests
    {
        // Helper to create service with in-memory repo
        private static IBookService CreateServiceWithRepo(out IBookRepository repo)
        {
            repo = new InMemoryBookRepository();
            return new BookService(repo);
        }

        /// <summary>
        /// Verifies that the Add method creates books with sequential IDs and trims whitespace from the title and
        /// author fields.
        /// </summary>
        [Fact]
        public void Add_Should_CreateBook_WithSequentialId_AndTrimmedFields()
        {
            var service = CreateServiceWithRepo(out _);

            // Add two books, checking IDs and trimmed fields
            var b1 = service.Add("  Title A  ", "  Author A ");
            var b2 = service.Add("Title B", "Author B");

            Assert.Equal(1, b1.Id);
            Assert.Equal("Title A", b1.Title);
            Assert.Equal("Author A", b1.Author);

            Assert.Equal(2, b2.Id);
            Assert.Equal("Title B", b2.Title);
            Assert.Equal("Author B", b2.Author);
        }

        /// <summary>
        /// Verifies that the Add method throws a ValidationException when the title or author parameters are null,
        /// empty, or consist only of whitespace.
        /// </summary>
        /// <param name="title">The title of the item to add. Must not be null, empty, or whitespace.</param>
        /// <param name="author">The author of the item to add. Must not be null, empty, or whitespace.</param>
        [Theory]
        [InlineData(null, "Author")]
        [InlineData("Title", null)]
        [InlineData("", "Author")]
        [InlineData("Title", "")]
        [InlineData("   ", "Author")]
        [InlineData("Title", "   ")]
        public void Add_Should_ThrowValidationException_OnInvalidTitleOrAuthor(string? title, string? author)
        {
            var service = CreateServiceWithRepo(out _);

            var ex = Assert.Throws<ValidationException>(() => service.Add(title ?? string.Empty, author ?? string.Empty));
            Assert.Contains("Title and Author cannot be empty", ex.Message, StringComparison.OrdinalIgnoreCase);
        }

        /// <summary>
        /// Verifies that the Get method returns an existing book.
        /// </summary>
        [Fact]
        public void Get_Should_ReturnExistingBook()
        {
            var service = CreateServiceWithRepo(out _);
            // add a book to retrieve
            var created = service.Add("T", "A");
            // fetch created book
            var fetched = service.Get(created.Id);
            // verify fetched book matches created
            Assert.Equal(created.Id, fetched.Id);
            Assert.Equal("T", fetched.Title);
            Assert.Equal("A", fetched.Author);
        }

        /// <summary>
        /// Verifies that the Get method throws a NotFoundException when called with an ID that does not exist.
        /// </summary>
        [Fact]
        public void Get_Should_ThrowNotFound_ForMissingId()
        {
            var service = CreateServiceWithRepo(out _);
            // attempt to get non-existent book 999
            Assert.Throws<NotFoundException>(() => service.Get(999));
        }

        /// <summary>
        /// Verifies that updating an existing item modifies its title and author as expected.
        /// </summary>
        [Fact]
        public void Update_Should_ModifyTitleAndAuthor()
        {
            var service = CreateServiceWithRepo(out _);
            // create initial book
            var created = service.Add("Old Title", "Old Author");
            // update book's title and author
            service.Update(created.Id, "New Title", "New Author");
            // fetch updated book
            var updated = service.Get(created.Id);
            // verify changes
            Assert.Equal("New Title", updated.Title);
            Assert.Equal("New Author", updated.Author);
        }

        /// <summary>
        /// Verifies that the Update method throws a ValidationException when provided with invalid input values.
        /// </summary>
        [Fact]
        public void Update_Should_ThrowValidation_OnInvalidInput()
        {
            var service = CreateServiceWithRepo(out _);
            var created = service.Add("T", "A");
            // test invalid title and author inputs via empty or whitespace values
            Assert.Throws<ValidationException>(() => service.Update(created.Id, "", "A2"));
            Assert.Throws<ValidationException>(() => service.Update(created.Id, "T2", "  "));
        }

        /// <summary>
        /// Verifies that the Update method throws a NotFoundException when called with an ID that does not exist.
        /// </summary>
        [Fact]
        public void Update_Should_ThrowNotFound_ForMissingId()
        {
            var service = CreateServiceWithRepo(out _);
            // attempt to update non-existent book ID 123, expect NotFoundException
            Assert.Throws<NotFoundException>(() => service.Update(123, "X", "Y"));
        }

        /// <summary>
        /// Verifies that removing an existing book deletes it from the repository.
        /// </summary>
        [Fact]
        public void Remove_Should_DeleteExistingBook()
        {
            var service = CreateServiceWithRepo(out _);
            // create a book to remove
            var created = service.Add("T", "A");
            // remove the book
            service.Remove(created.Id);
            // verify it no longer exists, resulting in NotFoundException
            Assert.Throws<NotFoundException>(() => service.Get(created.Id));
        }

        /// <summary>
        /// Verifies that the Remove method throws a NotFoundException when called with an ID that does not exist.
        /// </summary>
        [Fact]
        public void Remove_Should_ThrowNotFound_ForMissingId()
        {
            var service = CreateServiceWithRepo(out _);
            // attempt to remove non-existent book ID 555, expect NotFoundException
            Assert.Throws<NotFoundException>(() => service.Remove(555));
        }

        /// <summary>
        /// Verifies that the list and count operations accurately reflect the current state of the service after items
        /// are added.
        /// </summary>
        [Fact]
        public void List_And_Count_Should_ReflectCurrentState()
        {
            var service = CreateServiceWithRepo(out _);
            // initially, service should be empty
            Assert.Equal(0, service.Count());
            service.Count();
            // list should also be empty
            Assert.Empty(service.List());
            // add two books
            service.Add("B1", "A1");
            service.Add("B2", "A2");
            // verify count and list reflect additions
            Assert.Equal(2, service.Count());
            Assert.Equal(2, service.List().Count());
        }
    }
}
