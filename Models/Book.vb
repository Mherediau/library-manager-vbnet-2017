''' <summary>
''' Book entity representing a library book or media item.
''' </summary>
Public Class Book
    ''' <summary>
    ''' Primary key for the book record.
    ''' </summary>
    Public Property BookID As Integer

    ''' <summary>
    ''' International Standard Book Number (ISBN).
    ''' </summary>
    Public Property ISBN As String

    ''' <summary>
    ''' Book title.
    ''' </summary>
    Public Property Title As String

    ''' <summary>
    ''' Author name(s).
    ''' </summary>
    Public Property Author As String

    ''' <summary>
    ''' Publisher name.
    ''' </summary>
    Public Property Publisher As String

    ''' <summary>
    ''' Year of publication.
    ''' </summary>
    Public Property PublishedYear As Integer?

    ''' <summary>
    ''' Book category/genre.
    ''' </summary>
    Public Property Category As String

    ''' <summary>
    ''' Dewey Decimal Classification number.
    ''' </summary>
    Public Property DeweyDecimal As String

    ''' <summary>
    ''' Total number of copies owned.
    ''' </summary>
    Public Property TotalCopies As Integer

    ''' <summary>
    ''' Number of copies currently available for checkout.
    ''' </summary>
    Public Property AvailableCopies As Integer

    ''' <summary>
    ''' Physical location in library (shelf/section).
    ''' </summary>
    Public Property Location As String

    ''' <summary>
    ''' Branch ID where book is located.
    ''' </summary>
    Public Property BranchID As Integer?

    ''' <summary>
    ''' Indicates if book is active in catalog.
    ''' </summary>
    Public Property IsActive As Boolean

    ''' <summary>
    ''' Date book was added to catalog.
    ''' </summary>
    Public Property CreatedDate As DateTime

    ''' <summary>
    ''' Date book record was last updated.
    ''' </summary>
    Public Property UpdatedDate As DateTime?

    ''' <summary>
    ''' Initializes a new instance of the Book class.
    ''' </summary>
    Public Sub New()
        TotalCopies = 1
        AvailableCopies = 1
        IsActive = True
        CreatedDate = DateTime.Now
    End Sub

    ''' <summary>
    ''' Checks if book is available for checkout.
    ''' </summary>
    ''' <returns>True if at least one copy is available.</returns>
    Public Function IsAvailable() As Boolean
        Return AvailableCopies > 0 AndAlso IsActive
    End Function

    ''' <summary>
    ''' Gets the number of copies currently checked out.
    ''' </summary>
    ''' <returns>Number of checked out copies.</returns>
    Public Function GetCheckedOutCount() As Integer
        Return TotalCopies - AvailableCopies
    End Function

    ''' <summary>
    ''' Returns formatted display string for book.
    ''' </summary>
    ''' <returns>Book information as string.</returns>
    Public Overrides Function ToString() As String
        Return String.Format("{0} by {1} (ISBN: {2})", Title, Author, ISBN)
    End Function
End Class
