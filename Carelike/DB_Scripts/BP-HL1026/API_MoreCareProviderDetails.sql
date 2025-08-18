
---------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------

/*          
exec [dbo].[API_MoreCareProviderDetails] @apiid = 71, @APIKey='75253bcd-114e-4198-bc2c-b6fb905566c1', @ProviderIds='FEAC2F260B'
exec [dbo].[API_MoreCareProviderDetails] @apiid = 71, @APIKey='75253bcd-114e-4198-bc2c-b6fb905566c1', @ProviderIds='61A044E89F,B1B1D97986,A3A8601C3D,19444F0795,20B5559CBC,984E23B385,9C0E3234B7,85D7E3AAB8,2B11FE25AA,BE217FC44C'          
          
exec [dbo].[API_MoreCareProviderDetails] @apiid = 71, @APIKey='75253bcd-114e-4198-bc2c-b6fb905566c1', @ProviderIds='6C33EC5BFF,939B1234B1,2CB6A5E95B,152B9F1903,5A779FADAA,5E3449475C,38B537A1B0,325C517F29,5F20282C68,3CE8D2084C,FEE8A8CDDF,AB865A0EEC,3AB2619


Modified On : 02/11/2023  
Modified For : HL-1026 
  
*/        
  
ALTER PROCEDURE [dbo].[API_MoreCareProviderDetails]                 
@APIId int =0,                
@APIKey nvarchar(max) = NULL   ,             
@ProviderIds nvarchar(max) = NULL                 
--@DateTimeSince datetime = NULL                
AS                
BEGIN             
 SET NOCOUNT ON;          
Declare @DT datetime = getdate()            
                  
  IF OBJECT_ID('tempdb..#ProviderList') IS NOT NULL                
    DROP TABLE #ProviderList                
                
  CREATE TABLE #ProviderList (                
    ProviderId nvarchar(200)                
  )                
          
  INSERT INTO #ProviderList (ProviderId)          
  SELECT Item from dbo.FnSplitString(@ProviderIds,',')           
          
print 'ProviderList: ' + cast(datediff(millisecond,@DT,getdate())   as nvarchar(100))          
set @dt = getdate()            
   
-----Table[0]----------[GetProviderAddresses]            
  SELECT                
    a.ProviderId,                
    a.[Address],                
    a.AddressId,                
    at.AddressTypeName,                
    a.AptOrSuite,                
    a.Attention,                
    a.City,                
    a.PostalCode,                
    a.[State],                
    a.ModifiedDate,                
    a.CreatedDate,                
    a.UntilDate,                
    a.Latitude,                
    a.Longitude                
  FROM ProviderAddress a                
  INNER JOIN AddressType at ON a.AddressTypeId = at.AddressTypeId                
  INNER JOIN APIAddressMapping am ON a.AddressTypeId = am.AddressTypeID                
  INNER JOIN #ProviderList p ON p.ProviderId = a.ProviderId                
  WHERE am.APIId = @APIId                
                
          
print 'Provider Address: ' + cast(datediff(millisecond,@DT,getdate())   as nvarchar(100))          
set @dt = getdate()   
  
-----Table[1]----------GetProviderMemberShip                    
  SELECT                
    pm.ProviderId,           
 m.MembershipTypeId,          
    mt.MembershipType,                
    pm.MembershipNumber,                
    pm.CreatedDate,                
    pm.ModifiedDate,                
    pm.UntilDate,                
    m.Issuer,                
    m.FullName,                
    m.Abbreviation                
  FROM ProviderMembership pm                
  INNER JOIN Membership m ON pm.MembershipId = m.MembershipId                
  INNER JOIN MembershipType mt ON m.MembershipTypeId = mt.MembershipTypeId                
  INNER JOIN APIMembershipMapping mm ON m.MembershipTypeId = mm.MembershipTypeId                
  INNER JOIN #ProviderList p ON p.ProviderId = pm.ProviderId                
  WHERE pm.IsRemoved = 0 /*and pm.ProviderId = @ProviderId*/ AND mm.APIId = @APIId                
               
print 'GetProviderMemberShip: ' + cast(datediff(millisecond,@DT,getdate())   as nvarchar(100))          
set @dt = getdate()  
  
-----Table[2]----------GetProviderPhones                    
  SELECT                
    p.PhoneTypeId ,        
    p.PhoneId,                
    pt.PhoneTypeName,                
    p.PhoneNumber,                
    p.Extension,                
  p.UntilDate,                
    p.CreatedDate,                
    p.ModifiedDate   ,        
 p.ProviderId    
  FROM ProviderPhone p                
  INNER JOIN PhoneType pt ON p.PhoneTypeId = pt.PhoneTypeId                
  INNER JOIN APIPhoneMapping pm ON p.PhoneTypeId = pm.PhoneTypeID             
  INNER JOIN #ProviderList i ON i.ProviderId = p.ProviderId                
  WHERE /*p.ProviderId = @ProviderId and*/ pm.APIId = @APIId           
            
  print 'GetProviderPhones: ' + cast(datediff(millisecond,@DT,getdate())   as nvarchar(100))          
set @dt = getdate()            
----------------------------------------------------------------------                
                
 IF OBJECT_ID('tempdb..#QuestionMaster') IS NOT NULL                
     DROP TABLE #QuestionMaster                
                 
 SELECT                
 p.ProviderId,              
   q.QuestionId,                
   q.ProfileDefinitionId,                
   q.QuestionText,                
   cat.ProfileDefinitionName,                
 qt.QuestionTypeKey,                
   q.CreatedDate,                
   q.ModifiedDate INTO #QuestionMaster                
 FROM Question q INNER JOIN ProviderProfile pp ON q.ProfileDefinitionId = pp.ProfileDefinitionId                
 LEFT  JOIN ProviderProfileProperty ppp ON pp.ProviderProfileId = ppp.ProviderProfileId AND q.QuestionId = ppp.QuestionId     -- HL-1026 changed inner join to left join          
 INNER JOIN [Provider] p ON pp.ProviderId = p.ProviderId                
 INNER JOIN APIQuestionMapping qm ON q.QuestionId = qm.QuestionId                
 INNER JOIN CustomerAPI c ON qm.APIId = c.APIId                
 INNER JOIN QuestionType qt ON q.QuestionTypeId = qt.QuestionTypeId                
 INNER JOIN ProfileDefinition cat ON q.ProfileDefinitionId = cat.ProfileDefinitionId                
 INNER JOIN #ProviderList i ON i.ProviderId = p.ProviderId                
 WHERE c.APIKey = @APIKey                
 AND pp.IsRemoved = 0                
 AND p.IsRemoved = 0                
                  
-----Table[3]----------             
 SELECT * FROM #QuestionMaster                
                 
-----Table[4]----------           
 SELECT                
   q.QuestionId,                
   qt.QuestionTypeKey                
 FROM Question q                
 INNER JOIN QuestionType qt ON q.QuestionTypeId = qt.QuestionTypeId                
 INNER JOIN #QuestionMaster qm ON qm.QuestionId = q.QuestionId                
 GROUP BY q.QuestionId, qt.QuestionTypeKey                
                 
-----Table[5]----------            
 SELECT i.ProviderId,ppp.*                
 FROM ProviderProfile pp                
 INNER JOIN ProviderProfileProperty ppp ON pp.ProviderProfileId = ppp.ProviderProfileId                
 INNER JOIN #ProviderList i ON i.ProviderId = pp.ProviderId                
 INNER JOIN #QuestionMaster qm ON qm.QuestionId = ppp.QuestionId                
 WHERE pp.IsRemoved = 0                
                 
-----Table[6]----------             
 SELECT                
   pp.ProviderId,                
   ppp.QuestionId,                
   r.ResponseOptionText,                
   r.SNAP_PropertyValue      
 FROM ProviderProfile pp                
 INNER JOIN ProviderProfileProperty ppp ON pp.ProviderProfileId = ppp.ProviderProfileId                
 INNER JOIN ProviderProfilePropertyRespOption pppr ON ppp.ProviderProfilePropertyId = pppr.ProviderProfilePropertyId                
 INNER JOIN ResponseOption r ON pppr.ResponseOptionId = r.ResponseOptionId                
 INNER JOIN #ProviderList i ON i.ProviderId = pp.ProviderId                
 INNER JOIN #QuestionMaster qm ON qm.QuestionId = ppp.QuestionId                
 WHERE pp.IsRemoved = 0                
 GROUP BY pp.ProviderId, ppp.QuestionId, r.ResponseOptionText,SNAP_PropertyValue           
          
  print 'Question: ' + cast(datediff(millisecond,@DT,getdate())   as nvarchar(100))          
set @dt = getdate()           
  
  -----Table[7]---------- --GetProviderProviderDefinition 
  SELECT
  pp.ProviderId,
  pd.ProfileDefinitionId AS CategoryID,
  pd.ProfileDefinitionName AS CategoryName,
  pd.ProfileKey AS ProfileKey,
   pd.ProfileDefinitionDescription AS CategoryDescription,
     cg.CategoryGroupId AS ParentCategoryId,
  cg.CategoryGroupName AS CategoryGroupName 
FROM ProviderProfile pp 
INNER JOIN #ProviderList pl on pl.ProviderId = pp.ProviderId   
LEFT JOIN ProfileDefinition pd ON pp.ProfileDefinitionId = pd.ProfileDefinitionId
LEFT JOIN CategoryGroup cg ON pd.CategoryGroupId = cg.CategoryGroupId
WHERE  (pp.IsRemoved = 0 OR pp.IsRemoved IS NULL)
AND pd.CategoryGroupId NOT IN (10, 11)
ORDER BY pd.ProfileDefinitionName

-----Table[7]---------- --GetProviderProviderDefinition  commented on 14-04-2022 for not display all category        
 --SELECT          
 --  p.ProviderId,          
 --  d.ProfileDefinitionId AS CategoryID,          
 --  d.ProfileDefinitionName AS CategoryName,          
 --  d.ProfileKey,          
 --  d.ProfileDefinitionDescription AS CategoryDescription,          
 --  d.CategoryGroupId AS ParentCategoryId,          
 --  g.CategoryGroupName AS CategoryGroupName          
 --FROM CustomerAPI c          
 --JOIN APIQuestionMapping cq ON c.APIId = cq.APIId          
 --JOIN ProfileDefinition d ON cq.ProfileDefinitionId = d.ProfileDefinitionId          
 --JOIN CategoryGroup g ON d.CategoryGroupId = g.CategoryGroupId          
 --JOIN Question q ON cq.QuestionId = q.QuestionId          
 --JOIN ProviderProfileProperty ppp ON q.QuestionId = ppp.QuestionId          
 --JOIN ProviderProfile pp ON ppp.ProviderProfileId = pp.ProviderProfileId          
 --JOIN [Provider] p ON pp.ProviderId = p.ProviderId          
 --JOIN #ProviderList pl on pl.ProviderId = p.ProviderId          
 --WHERE c.APIKey = @APIKey          
 --AND c.APIId = @APIId          
 ----AND p.ProviderId = @ProviderId          
 --AND p.IsRemoved != 1          
 --AND pp.IsRemoved != 1          
 --GROUP BY p.ProviderId,d.ProfileDefinitionId, d.ProfileDefinitionName, d.ProfileKey, d.CategoryGroupId, g.CategoryGroupName, d.ProfileDefinitionDescription               
                 
          
-----Table[8]---------- --GetProviderProviderDefinition          
  SELECT pp.ProviderId, pp.ProfileDefinitionId, q.SNAP_PropertyName as [ProfileKey],             
  CASE             
   WHEN q.SNAP_PropertyName = 'cms-overall-rating' THEN Cast(ppp.PropertyDecimal as varchar)            
   WHEN q.SNAP_PropertyName = 'cms-quality-of-patient-care-star-rating' THEN Cast(ppp.PropertyDecimal as varchar)            
   WHEN q.SNAP_PropertyName = 'cms-hospital-overall-rating' THEN Cast(ppp.PropertyDecimal as varchar)            
   WHEN q.SNAP_PropertyName = 'total-performance-score' THEN Cast(ppp.PropertyDecimal as varchar)            
   WHEN q.SNAP_PropertyName = 'cms-link' THEN ppp.PropertyLongText            
   WHEN q.SNAP_PropertyName = 'cms-updated-from-cms-date' THEN Cast(ppp.PropertyDateTime as varchar)            
  ELSE '' END AS [ProfileValue]            
  FROM ProviderProfile pp            
  JOIN ProviderProfileProperty ppp on pp.ProviderProfileId = ppp.ProviderProfileId            
  JOIN Question q on q.QuestionId = ppp.QuestionId            
  JOIN ProfileDefinition pd on pp.ProfileDefinitionId = pd.ProfileDefinitionId            
  JOIN #ProviderList pl on pl.ProviderId = pp.ProviderId          
  WHERE  q.SNAP_PropertyName in ('cms-overall-rating', 'cms-quality-of-patient-care-star-rating','cms-hospital-overall-rating', 'total-performance-score','cms-link', 'cms-updated-from-cms-date')            
            
  print 'Provider Defination: ' + cast(datediff(millisecond,@DT,getdate())   as nvarchar(100))          
set @dt = getdate()        
  
-----Table[9]------------GetProviderEmails    
 SELECT          
   pe.ProviderId,          
   pe.EmailAddress          
 FROM ProviderEmail pe          
 INNER JOIN Provider p ON p.ProviderId = pe.ProviderId          
 JOIN #ProviderList pl on pl.ProviderId = pe.ProviderId          
 WHERE p.IsRemoved <> 1 AND pe.EmailTypeId = 1          
          
  print 'email: ' + cast(datediff(millisecond,@DT,getdate())   as nvarchar(100))          
set @dt = getdate()    
  
 --Table[10] --GetProviderWebsites          
 SELECT          
   pe.ProviderId,          
   pe.SocialMediaLink          
 FROM ProviderSocialMedia pe          
 INNER JOIN [Provider] p ON p.ProviderId = pe.ProviderId          
 JOIN #ProviderList pl on pl.ProviderId = pe.ProviderId          
 WHERE  pe.SocialMediaTypeId = 1          
 AND p.IsRemoved <> 1          
          
   print 'website: ' + cast(datediff(millisecond,@DT,getdate())   as nvarchar(100))          
set @dt = getdate()    
  
-----Table[11]---------- --GetProviderPhotos          
          
 SELECT          
  pe.ProviderId,          
   pe.ImagePath          
 FROM ProviderPhoto pe          
 INNER JOIN [Provider] p ON p.ProviderId = pe.ProviderId          
 JOIN #ProviderList pl on pl.ProviderId = pe.ProviderId          
 WHERE pe.PhotoTypeId = 1          
 AND p.IsRemoved <> 1          
  
-----Table[12]       
select a.PartyID,a.ProviderId from Map_SNAP_Party_Provider a INNER JOIN #ProviderList p ON a.ProviderId = p.ProviderId              
print datediff(millisecond,@DT,getdate())            
set @dt = getdate()            
          
--------------------------------------------------------------------                
END 

