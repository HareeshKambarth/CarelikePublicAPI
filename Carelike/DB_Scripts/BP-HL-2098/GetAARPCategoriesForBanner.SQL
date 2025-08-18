Use CareLikeDb
/*
	HL-2098 
*/
-- GetAARPCategoriesForBanner 0,'ALZ'
CREATE Procedure GetAARPCategoriesForBanner
(
	@Id int =0, 
	@Type varchar(5)=''
)
AS
Begin
	
	If(@Type = 'ALZ')
	Begin

		Select PD.ProfileDefinitionId Id , PD.ProfileDefinitionName CategoryName
		from ProfileDefinition PD 
		inner join 
		CategoryGroup  C on PD.CategoryGroupId = C.CategoryGroupId
		where C.CategoryGroupId = 6 and PD.ProfileDefinitionId not in (85)
	End
	Else If (@Type = 'AARP')
	Begin
		
		Select PD.ProfileDefinitionId Id , PD.ProfileDefinitionName CategoryName
		from ProfileDefinition PD 
		inner join 
		CategoryGroup  C on PD.CategoryGroupId = C.CategoryGroupId
		where C.CategoryGroupId = 9 and PD.ProfileDefinitionId not in (88,90)
	End
End 


