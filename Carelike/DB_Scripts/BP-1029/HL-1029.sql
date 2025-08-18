Use CarelikeDb

/*
	Created On : 09/11/2023
	Created For : HL-1029 capitalize name first letter 
	
*/

CREATE Function CapitalizeFirstLetter (@Name nvarchar(100))
returns varchar(100)
AS
Begin
	SET @Name = Ltrim(Rtrim(@Name))
	return UPPER(LEFT(@Name, 1)) +lower( STUFF(@Name, 1, 1, '') )
End

--------------------------------------------------------------------------------------------------------------------------------------------
Use CarelikeDb

/*
	Modified On : 09/11/2023
	Modified For : HL-1029 to update the first name and last name with the first letter capitalized
	-- GetEmailOfRegisteredProvider ''
*/
ALTER PROCEDURE [dbo].[GetEmailOfRegisteredProvider]
 @ProviderId nvarchar(128)
As
Begin
	SELECT a.Email, dbo.CapitalizeFirstLetter( a.FirstName) + ' ' + dbo.CapitalizeFirstLetter(a.LastName ) as [PartyName] -- HL-1029
	FROM CarelikeDb.dbo.RegisterProvider r
	LEFT JOIN CarelikeAuthDb.dbo.AspNetUsers a on r.CreatedBy = a.Id
	where ProviderId = @ProviderId
End
