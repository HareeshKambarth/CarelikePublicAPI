
USE [CareLikeDb]
GO


---------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------



/*
	Created By : Bipin
	Created On : 12/10/2023
	Created For: HL-1049 for getting claim parties count based on role id 
*/
-- GetClaimPartiesCount 11
CREATE Procedure GetClaimPartiesCount
(
	@RoleId int
)
As
Begin
	
	If(@Roleid = 17) /* RoleId 17- Autism Speaks  */
	Begin
			Select 
					count (1) Cnts
			From
					RegisterProvider P 
					Inner Join
					CarelikeAuthdb.dbo.AspnetUserRoles UR On UR.UserId = P.CreatedBy  
					Inner Join
					CarelikeAuthdb.dbo.AspnetRoles R On R.Id = UR.RoleId
			Where	R.Name = 'ASProviderUser'  And P.IsEscalated = 1 And IsApproved is null 
	End

	Else If (@Roleid = 11)
	Begin
		
			Select 
					count (1) Cnts
			From
					RegisterProvider P 
					Inner Join
					CarelikeAuthdb.dbo.AspnetUserRoles UR On UR.UserId = P.CreatedBy  
					Inner Join
					CarelikeAuthdb.dbo.AspnetRoles R On R.Id = UR.RoleId
			Where	R.Name = 'MSProviderUser'  And P.IsEscalated = 1 And IsApproved is null 

	End

	Else
	Begin

		Select 
					count (1) Cnts
			From
					RegisterProvider P 
					Left Join
					CarelikeAuthdb.dbo.AspnetUserRoles UR On UR.UserId = P.CreatedBy  
					Left Join
					CarelikeAuthdb.dbo.AspnetRoles R On R.Id = UR.RoleId
			Where	P.IsEscalated = 0 And IsApproved is null 
	End
End


