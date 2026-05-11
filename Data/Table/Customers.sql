CREATE TABLE [dbo].[Customers]
(
    CustomerId INT PRIMARY KEY IDENTITY(1,1),

    CustomerName NVARCHAR(100) NOT NULL,

    ContactNumber NVARCHAR(50) NOT NULL,

    RoomNumber INT NOT NULL,

    RoomType NVARCHAR(50) NOT NULL
)