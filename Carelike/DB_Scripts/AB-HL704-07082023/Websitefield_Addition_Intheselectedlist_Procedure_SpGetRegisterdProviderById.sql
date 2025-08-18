--Database: CarelikeDb

ALTER PROCEDURE [dbo].[Sp_GetRegisterdProviderById]
 @ProviderId nvarchar(128)
As
BEGIN
	SELECT r.ProviderId,r.DBAName,r.[Address],r.AptOrSuite,r.City,r.[State],r.PostalCode,r.PhoneNumber,r.Fax,r.EmailId,
	r.CategoryId,
	STUFF((SELECT ', ' + t2.ProfileDefinitionName
          FROM ProfileDefinition t2
          where t2.ProfileDefinitionId in (select value from [dbo].[FnSplitToInt](r.CategoryIds,','))
          FOR XML PATH (''))
          , 1, 1, '')  AS CategoryName,
	r.IsApproved,r.CreatedDate,r.CreatedBy,r.ModifiedDate,r.ModifiedBy, r.IsMelissaVerified, r.AptOrSuite
	,r.Website -- [Added on 25072023 Aboobacker] This line added newly, because of the requirement in the task HL-704 [Website filed display in Carelike public API claim listing page]
	FROM RegisterProvider r
	LEFT JOIN ProfileDefinition pd ON r.CategoryId = pd.ProfileDefinitionId
	WHERE r.ProviderId = @ProviderId AND r.IsApproved IS NULL
	ORDER BY r.CreatedDate DESC
END