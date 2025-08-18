Use CareLikeDb;
Go
-- HL-2098 
-- GetSelectedCategoriesByType 17, 'ALZ'
CREATE Procedure GetSelectedCategoriesByType
(
	@BannerId int,
	@Type varchar(5)
)

AS
Begin
		-- Get category based on type
		Create table #temp_Category 
		(
			Id int,
			CategoryName varchar(50)
		)
		Insert into #temp_Category exec GetAARPCategoriesForBanner @Id = 0 , @Type = @Type
		SELECT CategoryId FROM BannerCategoryMapping B 
		inner join #temp_Category C on C.Id = B.CategoryId
		WHERE BannerId = @BannerId 



		
End

