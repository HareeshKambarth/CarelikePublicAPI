USE [CareLikeDb]
GO
/****** Object:  StoredProcedure [dbo].[SearchMsApiPartyV2]    Script Date: 2025-02-06 12:45:37 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
--[dbo].[SearchMsApiPartyV2] '','','','49331','','',50,32,null,0,0,0,0
--[dbo].[SearchMsApiPartyV2] '','','','90210','','',25,4,null,0,0,0,0
--[dbo].[SearchMsApiPartyV2] '','','','90210','','',25,1,null,0,0,0,0
ALTER PROCEDURE [dbo].[SearchMsApiPartyV2]
(
	 @Name nvarchar(200),
	 @Address nvarchar(200), 
	 @State nvarchar(200),   
	 @Zip nvarchar(50),  
	 @Phone nvarchar(50),     
	 @Category nvarchar(150), 
	 @Radius int = NULL,
	 @CategoryId int = NULL,
	 @ParentCategotyId int = NULL,
	 @PartnerComprehensiveCare bit = 0,
	 @PartnerCare bit = 0,
	 @GroupAffiliation bit = 0,
	 @NetworkPlan bit = 0
 )
 AS
BEGIN    
SET NOCOUNT ON;              
	/**--exec SearchMsApiPartyList '','','','49331','','',50,4,NULL,0,0,0,0**/
   Declare @CatQuery nvarchar(MAX) = '', @PCatQuery nvarchar(MAX) = ''	  
   IF @CategoryId IS NOT NULL --CategoryId              
   BEGIN   
	SET @CatQuery = (select [dbo].[FnGetSqlQuery](@CategoryId,0))	
   END
   IF @ParentCategotyId IS NOT NULL --CategoryId              
   BEGIN   
	SET @PCatQuery = (select [dbo].[FnGetSqlQuery](@ParentCategotyId,1))	
   END

   Declare @PTable nvarchar(max) = 'Declare @ProviderTable Table (ProviderId nvarchar(128), ProviderName nvarchar(150), [Address] nvarchar(200), City nvarchar(50), [State] varchar(5), Zip varchar(20), Phonenumber nvarchar(100),ResponseOptionValue nvarchar(max),DistanceInMiles decimal(18,2), CreatedDate datetime, UntilDate datetime)'
   Declare @RTable nvarchar(max) = 'Declare @ResponseTable Table (ProviderId nvarchar(128), ResponseOptionValue nvarchar(max))'


 DECLARE @SelectPart AS NVARCHAR(MAX), @WherePart AS NVARCHAR(MAX), @GroupByPart AS NVARCHAR(MAX), @OrderbyPart AS NVARCHAR(MAX), @GeoLocationPart AS NVARCHAR(MAX) = ''            
 SET @SelectPart = 'SELECT p.ProviderId, p.DBAName AS ProviderName, pa.[Address], pa.AptOrSuite, pa.City, pa.[State], pa.PostalCode AS Zip, pp.Phonenumber, o.ResponseOptionValue, CAST(0.00 AS NUMERIC(18,2)) as DistanceInMiles, p.CreatedDate, p.UntilDate
				  FROM [Provider] p   
				  LEFT JOIN ProviderAddress pa ON pa.ProviderId = p.ProviderId AND pa.AddressTypeId = 1 AND pa.IsSecondary = 0                   
				  LEFT JOIN ProviderPhone pp ON pp.ProviderId = p.ProviderId AND pp.PhoneTypeId = 2
				  INNER JOIN ProviderProfile pro on p.ProviderId = pro.ProviderId
				  INNER JOIN ProfileMapping pm on pro.ProfileDefinitionId = pm.ProfileDefinitionId and pm.ApiId = 80
				  LEFT JOIN dbo.ProviderProfileProperty b ON pro.providerid = p.ProviderId AND pro.ProviderProfileId = b.ProviderProfileId
				  LEFT JOIN dbo.ProviderProfilePropertyRespOption r on b.ProviderProfilePropertyid = r.ProviderProfilePropertyId
				  LEFT JOIN dbo.ResponseOption o on r.ResponseOptionId = o.ResponseOptionId  '        

 SET @GroupByPart = ' GROUP BY p.ProviderId, p.DBAName, pa.[Address], pa.AptOrSuite, pa.City, pa.[State], pa.PostalCode, pp.PhoneNumber, p.CreatedDate, p.UntilDate '                
 SET @OrderbyPart = ' ORDER BY '          
        
 SET @WherePart = ' WHERE p.IsRemoved = 0 AND (p.UntilDate IS NULL OR p.UntilDate > GETDATE()) AND (pro.UntilDate IS NULL OR pro.UntilDate > GETDATE()) AND p.DisplayOnMs = 1 AND pm.ApiId = 80 and Latitude is not null and Longitude is not null '
					--AND p.DBAName not in (Select DBAName from RestrictedProviders WHERE ProfileDefinitionId = pro.ProfileDefinitionId) '          
       
  IF @Name <> ''  --DbaName                  
   BEGIN        
    SET @WherePart += ' and p.DbaName LIKE ''%' + @Name + '%'' '          
    SET @OrderbyPart += ' p.DbaName,'           
   END 
  IF @Address <> '' --Address
	BEGIN 
		IF @Radius IS NULL 
		BEGIN 
			SET @WherePart += ' and pa.[Address] != '''' AND pa.[Address] IS NOT NULL AND pa.[Address] !=''_'' AND pa.[Address] LIKE ''%' + @Address +'%'' '          
			SET @OrderbyPart += ' pa.[Address],'              
		END  
		ELSE 
		BEGIN 
		   SET @GeoLocationPart = 'Declare @ZipCenter geography    SELECT Top 1 @ZipCenter = Geography::Point(Latitude, Longitude, 4326) FROM ProviderAddress WHERE AddressTypeId = 1 and [Address] like ''%'+@Address+'%'' '      
		   SET @SelectPart = Replace(@SelectPart, 'CAST(0.00 AS NUMERIC(18,2)) as DistanceInMiles', 'CAST(@ZipCenter.STDistance(pa.GeoLocation)*0.000621371 AS NUMERIC(18,2)) as DistanceInMiles')    
		   SET @WherePart += 'AND @ZipCenter.STDistance(pa.GeoLocation) <= (@Radius * 1609.34)'      
		   SET @WherePart = Replace(@WherePart, '@Radius',''+@Radius+'')      
		   SET @GroupByPart = ' GROUP BY p.ProviderId, p.DBAName, pa.[Address], pa.AptOrSuite, pa.City, pa.[State], pa.PostalCode, pp.PhoneNumber, o.ResponseOptionValue, @ZipCenter.STDistance(pa.GeoLocation)*0.000621371, p.CreatedDate, p.UntilDate '      
		END    
	END 
	          
  IF @Zip <> ''--Zip                
  BEGIN      
	IF @Radius IS NULL      
		BEGIN      
		 SET @WherePart += 'and Case when CHARINDEX(''-'', pa.PostalCode) > 0 then LEFT(pa.PostalCode, CHARINDEX(''-'', pa.PostalCode) - 1) else pa.PostalCode end = '''+ Case when CHARINDEX('-', @Zip) > 0 then LEFT(@Zip, CHARINDEX('-', @Zip) - 1) else @Zip end +''' '      
		END      
   ELSE      
	   BEGIN      
		 SET @GeoLocationPart = 'Declare @ZipCenter geography    SELECT Top 1 @ZipCenter = Geography::Point(Latitude, Longitude, 4326) FROM ZipCodeInfo WHERE ZipCode = '+Case when CHARINDEX('-', @Zip) > 0 then LEFT(@Zip, CHARINDEX('-', @Zip) - 1) else @Zip end+''      
		 SET @SelectPart = Replace(@SelectPart, 'CAST(0.00 AS NUMERIC(18,2)) as DistanceInMiles', 'CAST(@ZipCenter.STDistance(pa.GeoLocation)*0.000621371 AS NUMERIC(18,2)) as DistanceInMiles')    
		 SET @WherePart += 'AND @ZipCenter.STDistance(pa.GeoLocation) <= (@Radius * 1609.34)'      
		 SET @WherePart = Replace(@WherePart, '@Radius',''+@Radius+'')      
		 SET @GroupByPart = ' GROUP BY p.ProviderId, p.DBAName, pa.[Address], pa.AptOrSuite, pa.City, pa.[State], pa.PostalCode, pp.PhoneNumber, o.ResponseOptionValue, @ZipCenter.STDistance(pa.GeoLocation)*0.000621371, p.CreatedDate, p.UntilDate '      
		END      
		--SET @OrderbyPart += ' pa.PostalCode, '    
		SET @OrderbyPart += ' DistanceInMiles, '    
  END    
                              
  IF @Phone <> '' --PhoneNumber                           
   BEGIN        
    SET @WherePart += 'and REPLACE(REPLACE(REPLACE(Replace(pp.PhoneNumber,''-'',''''), ''('',''''),'')'',''''), '' '','''') = REPLACE(REPLACE(REPLACE(Replace('''+@Phone+''',''-'',''''), ''('',''''),'')'',''''), '' '','''') '            
    SET @OrderbyPart += ' pp.PhoneNumber,'          
   END   
                   
  IF @State <> ''  --State                  
   BEGIN        
    SET @WherePart += ' AND pa.[State] = ''' + @State + ''' '           
    SET @OrderbyPart += ' pa.[State],'          
   END       
    
  IF @Category <> ''  --Category                  
   BEGIN        
    SET @WherePart += ' AND rt.[ReferralName] = ''' + @Category + ''' '        
   END       
     
  IF @CategoryId IS NOT NULL AND @CatQuery <> '' --CategoryId              
   BEGIN   	
    --SET @WherePart += ' AND ' + @CatQuery + ' '
	SET @WherePart += ' AND pm.ReferralTypeId = '+cast(@CategoryId as varchar(10))+' AND pm.ProfileDefinitionId IS NOT NULL '

	--IF @CategoryId = 1
	--BEGIN
	--	SET @WherePart += ' AND ((pro.IsMsRecord=1 and pro.ProfileDefinitionId=77 ) or (pro.ProfileDefinitionId<>77 )) '
	--END
	  
   END

    IF @CategoryId IS NOT NULL AND @CatQuery = '' --CategoryId              
   BEGIN   	
    SET @WherePart += ' AND 1 = 0 '
	  print('')
   END

   IF @ParentCategotyId IS NOT NULL AND @PCatQuery <> '' --ParentCategoryId              
   BEGIN   	
    SET @WherePart += ' AND pm.ProfileDefinitionId IS NOT NULL AND pm.ReferralTypeId IN (SELECT ReferralTypeId FROM ReferralType WHERE ReferralCategoryId = ' + cast(@ParentCategotyId as varchar(10)) + ' )  '	
	--print('')	
		--IF @ParentCategotyId = 1
		--BEGIN
		--	SET @WherePart += ' AND ((pro.IsMsRecord=1 and pro.ProfileDefinitionId=77 ) or (pro.ProfileDefinitionId<>77 )) '
		--END
   END
  
  IF @ParentCategotyId IS NOT NULL AND @PCatQuery = '' --CategoryId              
   BEGIN   	
    SET @WherePart += ' AND 1 = 0 '
	  print('')
   END

  IF @PartnerComprehensiveCare = 1 --PartnerComprehensiveCare
   BEGIN
	--SET @WherePart += 'AND CASE WHEN imp.IsComprehensiveCare = ''x'' THEN 1 ELSE 0 END = 1 '
		print('')
   END

   IF @PartnerCare = 1 --PartnerCare
   BEGIN
	--SET @WherePart += 'AND CASE WHEN imp.IsPartnerInCare = ''x'' THEN 1 ELSE 0 END = 1 '
	    print('')
   END
  
   IF @GroupAffiliation = 1 --GroupAffiliation
   BEGIN
		--SET @WherePart += 'AND imp.GroupAffiliation IS NOT NULL '
		print('')
   END

   IF @NetworkPlan = 1 --NetworkPlan
   BEGIN
		--SET @WherePart += 'AND imp.NetworkPlan IS NOT NULL '
		print('')
   END
     
  DECLARE @Query AS NVARCHAR(MAX)
  IF(@OrderbyPart != ' ORDER BY ')
   BEGIN        
    SET @OrderbyPart = SUBSTRING(@OrderbyPart, 0, LEN(@OrderbyPart))          
 SET @Query = @SelectPart + @WherePart + @GroupByPart + @OrderbyPart            
   END        
  ELSE        
   BEGIN        
    SET @OrderbyPart += ' p.DbaName'        
    SET @Query = @SelectPart + @wherePart + @GroupByPart + @OrderbyPart        
   END           
 

declare @apiId as int

declare @ProfileDefinitionId int
declare @PortalMappingQRY varchar(Max)
set @PortalMappingQRY=''
select @apiId=ApiId,@ProfileDefinitionId=ProfileDefinitionId from  ProfileMapping where ReferralTypeId=@CategoryId  AND ProfileDefinitionId IS NOT NULL

if(@ProfileDefinitionId=77 and @apiId=80)
begin
set @WherePart += ' AND  ((pro.IsMsRecord=1 and pro.ProfileDefinitionId=77 ) or (pro.ProfileDefinitionId<>77 ))'
end


if(@apiId=80)
begin
    if(@ProfileDefinitionId=24)
	begin
set @PortalMappingQRY ='and ProviderId in
			(
				select distinct pp.providerid from  ProviderProfile pp
		inner join ProviderProfileProperty ppp on ppp.ProviderProfileId= pp.ProviderProfileId
		inner join ProviderProfilePropertyRespOption pppr on  ppp.ProviderProfilePropertyId= pppr.ProviderProfilePropertyId
		inner join ResponsePortalMapping rpm on rpm.ResponseOptionId=pppr.ResponseOptionId 
		where rpm.ApiId in (74,79,80) 
			)'
end
   end
   --'+@PortalMappingQRY+'
 print @SelectPart + @wherePart + @GroupByPart 
 SET @Query = ' ;WITH MAINCTE AS ( ' +  @SelectPart + @wherePart + @GroupByPart + ' ) 
				
				insert into @ProviderTable (ProviderId, ProviderName, [Address], City, [State], Zip, Phonenumber,ResponseOptionValue,DistanceInMiles, CreatedDate, UntilDate)
				select ProviderId, ProviderName, 
				CASE WHEN AptOrSuite IS NOT NULL AND AptOrSuite <> '''' THEN [Address] + '', '' + [AptOrSuite]
				ELSE [Address] END, 
				City, [State], Zip, Phonenumber, ResponseOptionValue,DistanceInMiles, CreatedDate, UntilDate 
				from MAINCTE	
				where ProviderId not in
				(
					select distinct pp.providerid   
					from Providerprofile pp
					inner join  APIRestrictedProviders r on r.ProfileDefinitionId = pp.ProfileDefinitionId  
					where r.ApiId in (74,79,80) and ProviderName like ''%''+r.dbaname+''%''
				)
				'+@PortalMappingQRY+'
			and ProviderId not in
				(
					  select p.providerId from provider p
					inner join ProviderMembership pm on p.providerid=pm.providerid
					inner join Membership m on m.MembershipId=pm.MembershipId
					inner join ExcludedEpmt ex on m.MembershipId=ex.EmptId
					INNER JOIN [dbo].[CustomerAPI] ca WITH (NOLOCK) on ca.APIId = ex.APIId
				)
				and ProviderId not in
				(
					 	 select providerid from ProviderProfileMappingExclude e
			 inner join ProfileMapping m on e.ProfileMappingid=m.ProfileMappingid
			 where   apiid in (74,79,80) 
				)
				insert into @ResponseTable (ProviderId, ResponseOptionValue)
				select ProviderId, ResponseOptionValue from @ProviderTable
				where ResponseOptionValue in (''Partner in Care'',''Center for Comprehensive Care'',''What group are you affiliated with?'',''What Network Plans are offered?'')

				--delete from @ProviderTable where providerid in(
				--select p.providerid 
				--from @ProviderTable p
				--inner join Providerprofile pp on p.providerid=pp.providerid
				--inner join  APIRestrictedProviders r on p.ProviderName like ''%''+r.dbaname+''%'' AND r.ProfileDefinitionId = pp.ProfileDefinitionId
				--where r.ApiId in (74,79,80)
				--)

				SELECT distinct pt.ProviderId, pt.ProviderName, pt.[Address], pt.City, pt.[State], 
				Case when CHARINDEX(''-'', pt.Zip) > 0 then LEFT(pt.Zip, CHARINDEX(''-'', pt.Zip) - 1) else pt.Zip end AS Zip,
				--pt.Zip, 
				pt.Phonenumber, 	
				CAST((SELECT Count(1) FROM @ResponseTable o  WHERE o.ProviderId = pt.ProviderId and o.ResponseOptionValue LIKE ''Partner in Care'') as bit) as IsPartnerInCare,
				CAST((SELECT Count(1) FROM @ResponseTable o  WHERE o.ProviderId = pt.ProviderId and o.ResponseOptionValue LIKE ''Center for Comprehensive Care'') as bit) as IsComprehensiveCare,
				(SELECT top(1) o.ResponseOptionValue FROM @ResponseTable o WHERE o.ProviderId = pt.ProviderId and o.ResponseOptionValue LIKE ''What group are you affiliated with?'') as GroupAffiliation,
				(SELECT top(1) o.ResponseOptionValue FROM @ResponseTable o WHERE o.ProviderId = pt.ProviderId and o.ResponseOptionValue LIKE ''What Network Plans are offered?'') as NetworkPlan,		
				pt.DistanceInMiles, pt.CreatedDate, pt.UntilDate	
				FROM @ProviderTable pt
				--GROUP BY pt.ProviderId, pt.ProviderName, pt.[Address], pt.City, pt.[State], pt.Zip, pt.Phonenumber, pt.DistanceInMiles, pt.CreatedDate, pt.UntilDate
				order by pt.DistanceInMiles   '

 Declare @QuestInfo nvarchar(max) = '', @CatInfo nvarchar(max) = '', @AwardInfo nvarchar(max) = ''

  SET @QuestInfo = '  ;WITH CTE
	AS (
		select DISTINCT 
			   Case when ro.ResponseOptionText is null then ppp.PropertyLongText
			   else ro.ResponseOptionText end as ResponseOptionText,
			   q.QuestionText,
			   q.QuestionTypeId,
			   pp.ProviderId
		from ProviderProfile pp
		INNER JOIN ProfileMapping pm on pp.ProfileDefinitionId = pm.ProfileDefinitionId and pm.ApiId = 80
		INNER JOIN ProfileDefinition pd on pp.ProfileDefinitionId = pd.ProfileDefinitionId
		LEFT JOIN ProviderProfileProperty ppp on pp.ProviderProfileId = ppp.ProviderProfileId		
		LEFT JOIN ProviderProfilePropertyRespOption rs on ppp.ProviderProfilePropertyId = rs.ProviderProfilePropertyId
		LEFT JOIN ResponseOption ro on rs.ResponseOptionId = ro.ResponseOptionId
		LEFT JOIN Question q on ppp.QuestionId = q.QuestionId
		WHERE pp.ProviderId in (select ProviderId from @ProviderTable)
		AND (pp.UntilDate IS NULL OR pp.UntilDate > GETDATE())
		AND  q.Active = 1 and q.questiontypeid in (2,8,13,9) and q.QuestionText in (
					''Please provide a brief overview of your services.'',
					''Please list all types of insurance accepted.'',
					''What are your hours of operations?'',
					''To what extent is your office accessible to persons with disabilities?'',
					''Languages spoken'',
					''Do you have experience working with patients with multiple sclerosis?'',
					''Approximate number of unique patients (unduplicated) with MS seen annually.'',
					''Please describe any specialized training you or your staff have received on MS.'',			
					''Are Home visits or telemedicine offered?'',
					''What forms of payment do you accept?'',
					''Do you have experience working with individuals living with MS?'',					
					''Group Affiliation'',
					''Partners in Care'',
					''Payment Accepted'',
					''What group are you affiliated with?'',
					''What Network Plans are offered?'',
					''What payment sources are accepted?'',
					''What services do you provide?'',
					''Who do you provide service for?'',
					''Who maintains ownership of the vehicles?'',
					''Will this service supply Occupational Therapy?'',
					''Will this service supply Physical Therapy?'',
					''Will this service supply Skilled Nursing Care?'',
					''Will this service supply Speech Therapy?'')
					 AND pd.ProfileDefinitionName like CASE 
						WHEN q.QuestionText = ''Group Affiliation'' 
						THEN ''MS %'' 
					ELSE pd.ProfileDefinitionName END
				)

				SELECT QuestionTypeId, QuestionText, 
						ResponseOptionText =  Replace(Replace(STUFF((SELECT '', '' + ResponseOptionText
													FROM CTE b 
												   WHERE b.QuestionText = a.QuestionText and b.ProviderId = a.ProviderId
												  FOR XML PATH('''')), 1, 2, ''''),'','','', ''),''  '','' ''), ProviderId
				FROM CTE a
				Where ResponseOptionText IS NOT NULL AND ResponseOptionText <> ''Unknown''
				AND QuestionTypeId IS NOT NULL AND QuestionText IS NOT NULL
				GROUP BY QuestionTypeId, QuestionText, ProviderId
				order by QuestionTypeId, QuestionText   '


  SET @CatInfo = 'SELECT DISTINCT rt.ReferralTypeId as CategoryId, rt.ReferralTypeName as CategoryName, rc.ReferralCategoryName as CategoryGroupName, rc.ReferralCategoryId as ParentCategoryId, 
					rt.ReferralDescription as CategoryDescription, rc.ReferralCategoryDescription as ParentCategoryDescription, rc.ParentCategoryImage as ParentCategoryIconAttribute,
					'''' as CategoryIconAttribute, '''' as CategoryButtonText, p.ProviderId
					FROM [Provider] p
					JOIN @ProviderTable pt on p.ProviderId = pt.ProviderId
					JOIN ProviderProfile PP ON p.ProviderId = pp.ProviderId
					JOIN ProfileMapping pm on pp.ProfileDefinitionId = pm.ProfileDefinitionId
					JOIN ReferralType rt on pm.ReferralTypeId = rt.ReferralTypeId
					JOIN ReferralCategory rc on rt.ReferralCategoryId = rc.ReferralCategoryId
					where (pp.IsRemoved = 0 OR pp.IsRemoved IS NULL) AND (pp.UntilDate IS NULL OR pp.UntilDate > GETDATE()) AND pm.ApiId = 80 '

SET @AwardInfo = '  SELECT distinct p.ProviderId, p.AwardId, p.EarnedDate, p.AwardYear, a.PreTitle, a.Title, (''https://www.bestofhomecare.com/bestofhomecare/img/'' + a.LogoImage) as AwardImage, a.Color
					FROM ProviderAward p
					JOIN @ProviderTable pt on p.ProviderId = pt.ProviderId
					JOIN Award a on p.AwardId = a.AwardId '

 --Print @GeoLocationPart    
 --Print @Query    

 IF @GeoLocationPart = ''      
  EXEC(@Query)      
 ELSE      
  EXEC(@PTable + '   '  + @RTable + '     ' +  @GeoLocationPart +  '    ' + @Query + '    ' + @QuestInfo + '   ' + @CatInfo + '   ' + @AwardInfo)


  --- Insert Log ---

INSERT INTO ApiRequestLog 
(
	RequestUrl,
	[Name],
	[Address],
	[State],
	[Zip],
	[Phone],
	[Category],
	[Miles],
	[ParentCategory],
	[PartnerComprehensiveCare],
	[PartnerCare],
	[GroupAffiliation],
	[NetworkPlan]
) 
VALUES 
(
	'MsProvidersDetailV2', 
	''+@Name+'',
	''+@Address+'',
	''+@State+'',
	''+@Zip+'',
	''+@Phone+'',
	''+cast(@CategoryId as varchar(10))+'',
	''+cast(@Radius as varchar(10))+'',
	''+cast(@ParentCategotyId as varchar(10))+'',
	''+CAST(@PartnerComprehensiveCare as varchar(1))+'',
	''+CAST(@PartnerCare as varchar(1))+'',
	''+CAST(@GroupAffiliation as varchar(1))+'',
	''+CAST(@NetworkPlan as varchar(1))+''
)

------------------

 SET NOCOUNT OFF;          
END 