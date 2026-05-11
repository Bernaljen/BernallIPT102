CREATE PROCEDURE [dbo].[UpdateCustomer]
(
    @CustomerId INT,
    @CustomerName NVARCHAR(100),
    @ContactNumber NVARCHAR(50),
    @RoomNumber INT,
    @RoomType NVARCHAR(50)
)
AS
BEGIN

    UPDATE Customers
    SET
        CustomerName = @CustomerName,
        ContactNumber = @ContactNumber,
        RoomNumber = @RoomNumber,
        RoomType = @RoomType
    WHERE CustomerId = @CustomerId

END
GO