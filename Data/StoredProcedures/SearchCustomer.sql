CREATE PROCEDURE [dbo].[SearchCustomer]
	@Keyword NVARCHAR(100)
AS
BEGIN

    SELECT *
    FROM Customers
    WHERE CustomerName LIKE '%' + @Keyword + '%'
       OR ContactNumber LIKE '%' + @Keyword + '%'
       OR RoomType LIKE '%' + @Keyword + '%'

END
GO