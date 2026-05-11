CREATE PROCEDURE [dbo].[GetAllCustomers]
	AS
BEGIN

    SELECT *
    FROM Customers
    ORDER BY CustomerId DESC

END
GO