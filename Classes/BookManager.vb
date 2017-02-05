''' <summary>
''' Business logic manager for book operations.
''' Handles book catalog management and validation.
''' </summary>
Public Class BookManager
    Private ReadOnly bookRepository As New BookRepository()

    ''' <summary>
    ''' Adds a new book to the library catalog.
    ''' </summary>
    ''' <param name="book">Book object to add.</param>
    ''' <returns>ID of the newly added book.</returns>
    ''' <exception cref="ArgumentException">Thrown when book data is invalid.</exception>
    Public Function AddBook(book As Book) As Integer
        ' Validate book data
        ValidateBook(book)

        ' Check if ISBN already exists
        Dim existingBook As Book = bookRepository.GetByISBN(book.ISBN)
        If existingBook IsNot Nothing Then
            Throw New ArgumentException("A book with this ISBN already exists in the catalog.")
        End If

        ' Add book to database
        Return bookRepository.Add(book)
    End Function

    ''' <summary>
    ''' Updates an existing book in the catalog.
    ''' </summary>
    ''' <param name="book">Book object with updated information.</param>
    ''' <returns>True if update was successful.</returns>
    ''' <exception cref="ArgumentException">Thrown when book data is invalid.</exception>
    Public Function UpdateBook(book As Book) As Boolean
        ValidateBook(book)

        ' Ensure book exists
        Dim existingBook As Book = bookRepository.GetById(book.BookID)
        If existingBook Is Nothing Then
            Throw New ArgumentException("Book not found.")
        End If

        ' Check if ISBN is being changed to an existing ISBN
        If Not book.ISBN.Equals(existingBook.ISBN, StringComparison.OrdinalIgnoreCase) Then
            Dim duplicateBook As Book = bookRepository.GetByISBN(book.ISBN)
            If duplicateBook IsNot Nothing AndAlso duplicateBook.BookID <> book.BookID Then
                Throw New ArgumentException("Another book with this ISBN already exists.")
            End If
        End If

        Return bookRepository.Update(book)
    End Function

    ''' <summary>
    ''' Retrieves a book by its ID.
    ''' </summary>
    ''' <param name="bookId">Book ID to search for.</param>
    ''' <returns>Book object if found, Nothing otherwise.</returns>
    Public Function GetBook(bookId As Integer) As Book
        Return bookRepository.GetById(bookId)
    End Function

    ''' <summary>
    ''' Searches books by ISBN.
    ''' </summary>
    ''' <param name="isbn">ISBN to search for.</param>
    ''' <returns>Book object if found, Nothing otherwise.</returns>
    Public Function GetBookByISBN(isbn As String) As Book
        Return bookRepository.GetByISBN(isbn)
    End Function

    ''' <summary>
    ''' Gets all active books in the catalog.
    ''' </summary>
    ''' <returns>List of Book objects.</returns>
    Public Function GetAllBooks() As List(Of Book)
        Return bookRepository.GetAll()
    End Function

    ''' <summary>
    ''' Searches books by title, author, or ISBN.
    ''' </summary>
    ''' <param name="searchTerm">Search term to look for.</param>
    ''' <returns>List of matching Book objects.</returns>
    Public Function SearchBooks(searchTerm As String) As List(Of Book)
        If String.IsNullOrWhiteSpace(searchTerm) Then
            Return GetAllBooks()
        End If

        Return bookRepository.Search(searchTerm)
    End Function

    ''' <summary>
    ''' Marks a book as checked out (decreases available copies).
    ''' </summary>
    ''' <param name="bookId">Book ID to check out.</param>
    ''' <returns>True if checkout was successful.</returns>
    ''' <exception cref="InvalidOperationException">Thrown when book is not available.</exception>
    Public Function CheckOutBook(bookId As Integer) As Boolean
        Dim book As Book = bookRepository.GetById(bookId)

        If book Is Nothing Then
            Throw New ArgumentException("Book not found.")
        End If

        If Not book.IsAvailable() Then
            Throw New InvalidOperationException("No copies of this book are currently available.")
        End If

        Return bookRepository.UpdateAvailableCopies(bookId, book.AvailableCopies - 1)
    End Function

    ''' <summary>
    ''' Marks a book as returned (increases available copies).
    ''' </summary>
    ''' <param name="bookId">Book ID to return.</param>
    ''' <returns>True if return was successful.</returns>
    Public Function ReturnBook(bookId As Integer) As Boolean
        Dim book As Book = bookRepository.GetById(bookId)

        If book Is Nothing Then
            Throw New ArgumentException("Book not found.")
        End If

        ' Ensure we don't exceed total copies
        If book.AvailableCopies >= book.TotalCopies Then
            Throw New InvalidOperationException("Cannot return more copies than total copies owned.")
        End If

        Return bookRepository.UpdateAvailableCopies(bookId, book.AvailableCopies + 1)
    End Function

    ''' <summary>
    ''' Validates book data before saving.
    ''' </summary>
    ''' <param name="book">Book object to validate.</param>
    ''' <exception cref="ArgumentException">Thrown when validation fails.</exception>
    Private Sub ValidateBook(book As Book)
        If book Is Nothing Then
            Throw New ArgumentNullException("book", "Book object cannot be null.")
        End If

        If String.IsNullOrWhiteSpace(book.ISBN) Then
            Throw New ArgumentException("ISBN is required.")
        End If

        If String.IsNullOrWhiteSpace(book.Title) Then
            Throw New ArgumentException("Title is required.")
        End If

        If String.IsNullOrWhiteSpace(book.Author) Then
            Throw New ArgumentException("Author is required.")
        End If

        If book.TotalCopies < 1 Then
            Throw New ArgumentException("Total copies must be at least 1.")
        End If

        If book.AvailableCopies < 0 OrElse book.AvailableCopies > book.TotalCopies Then
            Throw New ArgumentException("Available copies must be between 0 and total copies.")
        End If

        ' Validate ISBN format (basic check for 10 or 13 digits)
        Dim isbnDigits As String = New String(book.ISBN.Where(Function(c) Char.IsDigit(c)).ToArray())
        If isbnDigits.Length <> 10 AndAlso isbnDigits.Length <> 13 Then
            Throw New ArgumentException("ISBN must be either 10 or 13 digits.")
        End If
    End Sub

    ''' <summary>
    ''' Gets the most popular books based on checkout frequency.
    ''' </summary>
    ''' <param name="topCount">Number of top books to retrieve.</param>
    ''' <returns>List of popular Book objects.</returns>
    Public Function GetPopularBooks(Optional topCount As Integer = 10) As List(Of Book)
        ' This would join with Transactions table to get checkout counts
        ' For simplicity, returning books with lowest available copies
        Dim allBooks As List(Of Book) = GetAllBooks()
        Return allBooks.OrderBy(Function(b) b.AvailableCopies).Take(topCount).ToList()
    End Function
End Class
