CREATE PROCEDURE [dbo].[AddCustomer]
(
    @CustomerName NVARCHAR(100),
    @ContactNumber NVARCHAR(50),
    @RoomNumber INT,
    @RoomType NVARCHAR(50)
)
AS
BEGIN

    INSERT INTO Customers
    (
        CustomerName,
        ContactNumber,
        RoomNumber,
        RoomType
    )
    VALUES
    (
        @CustomerName,
        @ContactNumber,
        @RoomNumber,
        @RoomType
    )

END
GO