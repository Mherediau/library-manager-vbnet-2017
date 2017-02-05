''' <summary>
''' Member entity representing a library member/patron.
''' </summary>
Public Class Member
    ''' <summary>
    ''' Primary key for the member record.
    ''' </summary>
    Public Property MemberID As Integer

    ''' <summary>
    ''' Unique member number (barcode).
    ''' </summary>
    Public Property MemberNumber As String

    ''' <summary>
    ''' Member's first name.
    ''' </summary>
    Public Property FirstName As String

    ''' <summary>
    ''' Member's last name.
    ''' </summary>
    Public Property LastName As String

    ''' <summary>
    ''' Member's email address.
    ''' </summary>
    Public Property Email As String

    ''' <summary>
    ''' Member's phone number.
    ''' </summary>
    Public Property Phone As String

    ''' <summary>
    ''' Street address.
    ''' </summary>
    Public Property Address As String

    ''' <summary>
    ''' City.
    ''' </summary>
    Public Property City As String

    ''' <summary>
    ''' Postal/ZIP code.
    ''' </summary>
    Public Property ZipCode As String

    ''' <summary>
    ''' Membership type: Adult, Child, Senior, Student.
    ''' </summary>
    Public Property MembershipType As String

    ''' <summary>
    ''' Date member registered.
    ''' </summary>
    Public Property RegistrationDate As Date

    ''' <summary>
    ''' Membership expiry date.
    ''' </summary>
    Public Property ExpiryDate As Date

    ''' <summary>
    ''' Indicates if membership is active.
    ''' </summary>
    Public Property IsActive As Boolean

    ''' <summary>
    ''' Total outstanding fines owed.
    ''' </summary>
    Public Property OutstandingFines As Decimal

    ''' <summary>
    ''' Date member record was created.
    ''' </summary>
    Public Property CreatedDate As DateTime

    ''' <summary>
    ''' Initializes a new instance of the Member class.
    ''' </summary>
    Public Sub New()
        IsActive = True
        OutstandingFines = 0D
        CreatedDate = DateTime.Now
        RegistrationDate = Date.Today
        ExpiryDate = Date.Today.AddYears(1)
    End Sub

    ''' <summary>
    ''' Gets full name of member.
    ''' </summary>
    ''' <returns>First and last name combined.</returns>
    Public Function GetFullName() As String
        Return String.Format("{0} {1}", FirstName, LastName)
    End Function

    ''' <summary>
    ''' Checks if membership is currently valid.
    ''' </summary>
    ''' <returns>True if membership has not expired.</returns>
    Public Function IsMembershipValid() As Boolean
        Return IsActive AndAlso ExpiryDate >= Date.Today
    End Function

    ''' <summary>
    ''' Checks if member can borrow books.
    ''' </summary>
    ''' <param name="maxFineAllowed">Maximum fine amount allowed for borrowing.</param>
    ''' <returns>True if member is eligible to borrow.</returns>
    Public Function CanBorrow(Optional maxFineAllowed As Decimal = 10D) As Boolean
        Return IsMembershipValid() AndAlso OutstandingFines <= maxFineAllowed
    End Function

    ''' <summary>
    ''' Gets days until membership expires.
    ''' </summary>
    ''' <returns>Number of days remaining, or negative if expired.</returns>
    Public Function GetDaysUntilExpiry() As Integer
        Return CInt((ExpiryDate - Date.Today).TotalDays)
    End Function

    ''' <summary>
    ''' Returns formatted display string for member.
    ''' </summary>
    ''' <returns>Member information as string.</returns>
    Public Overrides Function ToString() As String
        Return String.Format("{0} ({1})", GetFullName(), MemberNumber)
    End Function
End Class
