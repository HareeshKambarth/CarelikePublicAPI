Use CareLikeDb;
GO

--GetQuestionResponseByProviderId  'C06A1897DD'
ALTER PROCEDURE [dbo].[GetQuestionResponseByProviderId]
	@ProviderId nvarchar(128)
As
BEGIN
	;WITH CTE
	AS (
		select DISTINCT 
			   Case when  ro.ResponseOptionText is null and q.QuestionTypeId = 9 then (case when ppp.Propertybool  = 1 then 'Yes' else 'No' end )
			    when ro.ResponseOptionText is null then ppp.PropertyLongText
			   else ro.ResponseOptionText end as ResponseOptionText,
			   q.QuestionText,
			   q.QuestionTypeId
		from ProviderProfile pp
		left join ProviderProfileProperty ppp on pp.ProviderProfileId = ppp.ProviderProfileId		
		left join ProviderProfilePropertyRespOption rs on ppp.ProviderProfilePropertyId = rs.ProviderProfilePropertyId
		left join ResponseOption ro on rs.ResponseOptionId = ro.ResponseOptionId
		left join Question q on ppp.QuestionId = q.QuestionId
		where pp.ProviderId = @ProviderId 
		AND  q.Active = 1 
		AND (pp.UntilDate IS NULL OR pp.UntilDate > GETDATE())
		AND (ppp.UntilDate IS NULL OR ppp.UntilDate > GETDATE())
		and q.questiontypeid in (2,8,13,9) and q.QuestionText in (
					'Please provide a brief overview of your services.',
					'Please provide a brief overview of your business.', -- HL-2721 - Added alternate case for business overview
					'Please list all types of insurance accepted.',
					'What are your hours of operations?',
					'To what extent is your office accessible to persons with disabilities?',
					'Languages spoken',
					'Do you have experience working with patients with multiple sclerosis?',
					'Approximate number of unique patients (unduplicated) with MS seen annually.',
					'Please describe any specialized training you or your staff have received on MS.',			
					'Are Home visits or telemedicine offered?',
					'What forms of payment do you accept?',
					'Do you have experience working with individuals living with MS?',					
					'Group Affiliation',
					'Partners in Care',
					'Payment Accepted',
					'What group are you affiliated with?',
					'What Network Plans are offered?',
					'What payment sources are accepted?',
					'What services do you provide?',
					'Who do you provide service for?',
					'Who maintains ownership of the vehicles?',
					'Will this service supply Occupational Therapy?',
					'Will this service supply Physical Therapy?',
					'Will this service supply Skilled Nursing Care?',
					'Will this service supply Speech Therapy?')
	)

	SELECT QuestionTypeId, QuestionText, 
			ResponseOptionText =  STUFF((SELECT ', ' + ResponseOptionText
										FROM CTE b 
									   WHERE b.QuestionText = a.QuestionText 
									  FOR XML PATH('')), 1, 2, '')
	FROM CTE a
	Where ResponseOptionText IS NOT NULL AND ResponseOptionText <> 'Unknown'
	GROUP BY  QuestionTypeId, QuestionText
	order by QuestionTypeId, QuestionText
END

