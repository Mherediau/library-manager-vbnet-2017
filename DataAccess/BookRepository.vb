Imports System.Data.SqlClient

''' <summary>
''' Repository class for Book data access operations.
''' </summary>
Public Class BookRepository
    ''' <summary>
    ''' Adds a new book to the database.
    ''' </summary>
    ''' <param name="book">Book object to add.</param>
    ''' <returns>ID of the newly created book.</returns>
    Public Function Add(book As Book) As Integer
        Dim query As String = "INSERT INTO Books (ISBN, Title, Author, Publisher, PublishedYear, Category, " &
                               "DeweyDecimal, TotalCopies, AvailableCopies, Location, BranchID, IsActive, CreatedDate) " &
                               "VALUES (@ISBN, @Title, @Author, @Publisher, @PublishedYear, @Category, " &
                               "@DeweyDecimal, @TotalCopies, @AvailableCopies, @Location, @BranchID, @IsActive, @CreatedDate); " &
                               "SELECT CAST(SCOPE_IDENTITY() AS INT);"

        Dim parameters() As SqlParameter = {
            DatabaseHelper.CreateParameter("@ISBN", book.ISBN),
            DatabaseHelper.CreateParameter("@Title", book.Title),
            DatabaseHelper.CreateParameter("@Author", book.Author),
            DatabaseHelper.CreateParameter("@Publisher", book.Publisher),
            DatabaseHelper.CreateParameter("@PublishedYear", book.PublishedYear),
            DatabaseHelper.CreateParameter("@Category", book.Category),
            DatabaseHelper.CreateParameter("@DeweyDecimal", book.DeweyDecimal),
            DatabaseHelper.CreateParameter("@TotalCopies", book.TotalCopies),
            DatabaseHelper.CreateParameter("@AvailableCopies", book.AvailableCopies),
            DatabaseHelper.CreateParameter("@Location", book.Location),
            DatabaseHelper.CreateParameter("@BranchID", book.BranchID),
            DatabaseHelper.CreateParameter("@IsActive", book.IsActive),
            DatabaseHelper.CreateParameter("@CreatedDate", book.CreatedDate)
        }

        Return Convert.ToInt32(DatabaseHelper.ExecuteScalar(query, parameters))
    End Function

    ''' <summary>
    ''' Updates an existing book in the database.
    ''' </summary>
    ''' <param name="book">Book object with updated information.</param>
    ''' <returns>True if update was successful.</returns>
    Public Function Update(book As Book) As Boolean
        Dim query As String = "UPDATE Books SET ISBN=@ISBN, Title=@Title, Author=@Author, Publisher=@Publisher, " &
                               "PublishedYear=@PublishedYear, Category=@Category, DeweyDecimal=@DeweyDecimal, " &
                               "TotalCopies=@TotalCopies, AvailableCopies=@AvailableCopies, Location=@Location, " &
                               "BranchID=@BranchID, IsActive=@IsActive, UpdatedDate=@UpdatedDate " &
                               "WHERE BookID=@BookID"

        Dim parameters() As SqlParameter = {
            DatabaseHelper.CreateParameter("@BookID", book.BookID),
            DatabaseHelper.CreateParameter("@ISBN", book.ISBN),
            DatabaseHelper.CreateParameter("@Title", book.Title),
            DatabaseHelper.CreateParameter("@Author", book.Author),
            DatabaseHelper.CreateParameter("@Publisher", book.Publisher),
            DatabaseHelper.CreateParameter("@PublishedYear", book.PublishedYear),
            DatabaseHelper.CreateParameter("@Category", book.Category),
            DatabaseHelper.CreateParameter("@DeweyDecimal", book.DeweyDecimal),
            DatabaseHelper.CreateParameter("@TotalCopies", book.TotalCopies),
            DatabaseHelper.CreateParameter("@AvailableCopies", book.AvailableCopies),
            DatabaseHelper.CreateParameter("@Location", book.Location),
            DatabaseHelper.CreateParameter("@BranchID", book.BranchID),
            DatabaseHelper.CreateParameter("@IsActive", book.IsActive),
            DatabaseHelper.CreateParameter("@UpdatedDate", DateTime.Now)
        }

        Return DatabaseHelper.ExecuteNonQuery(query, parameters) > 0
    End Function

    ''' <summary>
    ''' Retrieves a book by its ID.
    ''' </summary>
    ''' <param name="bookId">Book ID to search for.</param>
    ''' <returns>Book object if found, Nothing otherwise.</returns>
    Public Function GetById(bookId As Integer) As Book
        Dim query As String = "SELECT * FROM Books WHERE BookID = @BookID"
        Dim parameter As SqlParameter = DatabaseHelper.CreateParameter("@BookID", bookId)

        Using reader As SqlDataReader = DatabaseHelper.ExecuteReader(query, parameter)
            If reader.Read() Then
                Return MapReaderToBook(reader)
            End If
        End Using

        Return Nothing
    End Function

    ''' <summary>
    ''' Searches books by ISBN.
    ''' </summary>
    ''' <param name="isbn">ISBN to search for.</param>
    ''' <returns>Book object if found, Nothing otherwise.</returns>
    Public Function GetByISBN(isbn As String) As Book
        Dim query As String = "SELECT * FROM Books WHERE ISBN = @ISBN"
        Dim parameter As SqlParameter = DatabaseHelper.CreateParameter("@ISBN", isbn)

        Using reader As SqlDataReader = DatabaseHelper.ExecuteReader(query, parameter)
            If reader.Read() Then
                Return MapReaderToBook(reader)
            End If
        End Using

        Return Nothing
    End Function

    ''' <summary>
    ''' Gets all active books from the database.
    ''' </summary>
    ''' <returns>List of Book objects.</returns>
    Public Function GetAll() As List(Of Book)
        Dim books As New List(Of Book)
        Dim query As String = "SELECT * FROM Books WHERE IsActive = 1 ORDER BY Title"

        Using reader As SqlDataReader = DatabaseHelper.ExecuteReader(query)
            While reader.Read()
                books.Add(MapReaderToBook(reader))
            End While
        End Using

        Return books
    End Function

    ''' <summary>
    ''' Searches books by title, author, or ISBN.
    ''' </summary>
    ''' <param name="searchTerm">Search term to look for.</param>
    ''' <returns>List of matching Book objects.</returns>
    Public Function Search(searchTerm As String) As List(Of Book)
        Dim books As New List(Of Book)
        Dim query As String = "SELECT * FROM Books WHERE IsActive = 1 AND " &
                               "(Title LIKE @SearchTerm OR Author LIKE @SearchTerm OR ISBN LIKE @SearchTerm) " &
                               "ORDER BY Title"

        Dim parameter As SqlParameter = DatabaseHelper.CreateParameter("@SearchTerm", "%" & searchTerm & "%")

        Using reader As SqlDataReader = DatabaseHelper.ExecuteReader(query, parameter)
            While reader.Read()
                books.Add(MapReaderToBook(reader))
            End While
        End Using

        Return books
    End Function

    ''' <summary>
    ''' Updates the available copies count for a book.
    ''' </summary>
    ''' <param name="bookId">Book ID to update.</param>
    ''' <param name="availableCopies">New available copies count.</param>
    ''' <returns>True if update was successful.</returns>
    Public Function UpdateAvailableCopies(bookId As Integer, availableCopies As Integer) As Boolean
        Dim query As String = "UPDATE Books SET AvailableCopies = @AvailableCopies, UpdatedDate = @UpdatedDate WHERE BookID = @BookID"

        Dim parameters() As SqlParameter = {
            DatabaseHelper.CreateParameter("@BookID", bookId),
            DatabaseHelper.CreateParameter("@AvailableCopies", availableCopies),
            DatabaseHelper.CreateParameter("@UpdatedDate", DateTime.Now)
        }

        Return DatabaseHelper.ExecuteNonQuery(query, parameters) > 0
    End Function

    ''' <summary>
    ''' Maps a SqlDataReader row to a Book object.
    ''' </summary>
    ''' <param name="reader">SqlDataReader positioned at a row.</param>
    ''' <returns>Book object populated with data.</returns>
    Private Function MapReaderToBook(reader As SqlDataReader) As Book
        Return New Book With {
            .BookID = Convert.ToInt32(reader("BookID")),
            .ISBN = reader("ISBN").ToString(),
            .Title = reader("Title").ToString(),
            .Author = reader("Author").ToString(),
            .Publisher = If(IsDBNull(reader("Publisher")), Nothing, reader("Publisher").ToString()),
            .PublishedYear = If(IsDBNull(reader("PublishedYear")), Nothing, Convert.ToInt32(reader("PublishedYear"))),
            .Category = If(IsDBNull(reader("Category")), Nothing, reader("Category").ToString()),
            .DeweyDecimal = If(IsDBNull(reader("DeweyDecimal")), Nothing, reader("DeweyDecimal").ToString()),
            .TotalCopies = Convert.ToInt32(reader("TotalCopies")),
            .AvailableCopies = Convert.ToInt32(reader("AvailableCopies")),
            .Location = If(IsDBNull(reader("Location")), Nothing, reader("Location").ToString()),
            .BranchID = If(IsDBNull(reader("BranchID")), Nothing, Convert.ToInt32(reader("BranchID"))),
            .IsActive = Convert.ToBoolean(reader("IsActive")),
            .CreatedDate = Convert.ToDateTime(reader("CreatedDate")),
            .UpdatedDate = If(IsDBNull(reader("UpdatedDate")), Nothing, Convert.ToDateTime(reader("UpdatedDate")))
        }
    End Function
End Class
