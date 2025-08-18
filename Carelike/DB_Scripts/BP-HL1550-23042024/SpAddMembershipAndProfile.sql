USE [CareLikeDb]
GO
/****** Object:  StoredProcedure [dbo].[SpAddMembershipAndProfile]    Script Date: 23-04-2024 09:58:48 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
  --exec  SpAddMembershipAndProfile 2731544,'881976E7C3',64  
   --exec  SpAddMembershipAndProfile 4519183,'A5BC43B4AB',64
   --exec  SpAddMembershipAndProfile 4519562,'222CF748F6',64
   --exec  SpAddMembershipAndProfile 4563588,'F3B6F0DD83',64

ALTER PROCEDURE [dbo].[SpAddMembershipAndProfile]                  
 @ImporterProviderId int,                
 @LegacyProviderId varchar(100),                
 @UserId INT                
AS                
BEGIN                
SET NOCOUNT ON;                  
 Declare @ProfileDefinitionId int                
 Declare @MembershipId int                
 Declare @LicenseNumber nvarchar(100)                
 Declare @ServiceArea nvarchar(150)                
 Declare @IsMsRecord bit = 0              
 Declare @IsNeurologistMS char(1)  -- Changed by Juhi on 28th May 2022, Change: added variable:  Declare @IsNeurologistMS char(1)      
 Declare @FileName nvarchar(250)  -- Changed by Juhi on 28th May 2022, Change: added variable:  Declare @IsNeurologistMS char(1)     
 
              
 SELECT @ProfileDefinitionId = [ipp].ProfileDefinitionId, @MembershipId = [ipp].MembershipId, @LicenseNumber = [ip].LicenseNumber, @ServiceArea = [ip].ServiceArea,     
 @IsNeurologistMS = [ip].IsNeurologistMS  , @FileName= [fdl].Filename    
 FROM ImporterProvider [ip]                
 JOIN ImporterProviderProfile [ipp] ON [ip].ImporterProviderId = [ipp].ImporterProviderId                
 join ImportFileUploadDtl [fdl] on [ip].FileId = [fdl].FileId    
 WHERE [ip].ImporterProviderId = @importerProviderId       
 
 print @ProfileDefinitionId
                 
    --IF EXISTS(SELECT ProfileDefinitionId FROM ProfileDefinition WHERE ProfileDefinitionId = @ProfileDefinitionId AND ProfileDefinitionName like 'MS%')              
 IF @ProfileDefinitionId is not null  and (EXISTS(select * from ProfileDefinition where ProfileDefinitionId = @ProfileDefinitionId)    )  
 begin        
 IF (EXISTS(SELECT ProfileDefinitionId FROM ProfileDefinition WHERE ProfileDefinitionId = @ProfileDefinitionId AND CategoryGroupId IN (10,11) ) or Lower(@IsNeurologistMS) = 'y' ) -- Changed by Juhi on 28th May 2022, Change: added condition:  or Lower(@IsNeurologistMS) = 'y'      
 BEGIN              
  SET @IsMsRecord = 1              
 END              
              
 IF Not EXISTS(SELECT ProfileDefinitionId FROM ProviderProfile WHERE ProviderId = @LegacyProviderId AND ProfileDefinitionId = @ProfileDefinitionId)                
 BEGIN                
    --Insert new category/profile to Provider                
    Insert Into ProviderProfile (ProviderProfileId, ProviderId, ProfileDefinitionId, CreatedDate, IsRemoved, IsMsRecord)                  
    VALUES (NewId(), @LegacyProviderId, @ProfileDefinitionId, Getdate(), 0, @IsMsRecord)                  
                
    --Insert new Log for category/profile to Provider                
    Insert Into Tbl_ImporterProviderActionLog (ImporterProviderId, FieldName, OldValue, NewValue, IsCommitted, IsAccepted, IsRejetcted, IsDiffered, ActionBy, ActionDate, StageId)                  
    VALUES (@ImporterProviderId,'Category','',@ServiceArea,1,0,0,0,@UserId,getdate(), 3)                  
    
 -- Update Provider ModifiedDate and Modifier -- Changed by Juhi on 28th May 2022, Change: added condition:  or Lower(@IsNeurologistMS) = 'y'      
          Update [dbo].[Provider] SET ModifiedDate = Getdate(), Modifier=@FileName, ModifierBy='Feed' where [ProviderId]=@LegacyProviderId    
    
   --Insert Questions              
   EXECUTE MSProviderInsert @LegacyProviderId,@ProfileDefinitionId              
 END              
 ELSE IF @IsMsRecord = 1 AND EXISTS(SELECT ProfileDefinitionId FROM ProviderProfile WHERE ProviderId = @LegacyProviderId AND ProfileDefinitionId = @ProfileDefinitionId AND IsMsRecord = 0)                
 BEGIN   
 

  UPDATE ProviderProfile SET IsMsRecord = @IsMsRecord, ModifiedDate = GETDATE() WHERE ProviderId = @LegacyProviderId AND ProfileDefinitionId = @ProfileDefinitionId              
  -- Update Provider ModifiedDate and Modifier -- Changed by Juhi on 28th May 2022, Change: added condition:  or Lower(@IsNeurologistMS) = 'y'      
  Update [dbo].[Provider] SET ModifiedDate = Getdate(), Modifier=@FileName, ModifierBy='Feed' where [ProviderId]=@LegacyProviderId    


 END              
end          
        
if @MembershipId is not null   and (EXISTS(select * from Membership where MembershipId = @MembershipId)         )  
begin        
 SET @IsMsRecord = 0               
 IF (EXISTS(SELECT MembershipId FROM Membership WHERE MembershipId = @MembershipId AND Issuer IN ('HealthLink Dimensions','MS Society ')) or Lower(@IsNeurologistMS) = 'y' ) -- Changed by Juhi on 28th May 2022, Change: added condition:  or Lower(@IsNeurologistMS) = 'y'      
 BEGIN              
  SET @IsMsRecord = 1              
 END              
            print 'ProfileDefination Done'  
 IF Not EXISTS(SELECT MembershipId FROM ProviderMembership WHERE ProviderId = @LegacyProviderId AND MembershipId = @MembershipId and (UntilDate is null or UntilDate > getDate()))                
 BEGIN                
   --Insert new Epmt and LicenseNumber to Provider                
   print 'ProviderMembership Insert'  
   Insert Into ProviderMembership (ProviderId, MembershipId, MembershipNumber, CreatedDate, IsRemoved, IsMsRecord)                  
   VALUES (@LegacyProviderId, @MembershipId, @LicenseNumber, Getdate(), 0, @IsMsRecord)                  
                
   --Insert new Epmt and LicenseNumber Log to Provider                
   print 'Tbl_ImporterProviderActionLog Insert'  
   Insert Into Tbl_ImporterProviderActionLog (ImporterProviderId, FieldName, OldValue, NewValue, IsCommitted, IsAccepted, IsRejetcted, IsDiffered, ActionBy, ActionDate, StageId)                  
   VALUES (@ImporterProviderId,'Membership','',@LicenseNumber,1,0,0,0,@UserId,getdate(), 3) 

 ----  Added by Deepa on 29th March 2023
 IF (EXISTS(SELECT ProviderProfileId FROM ProviderProfile WHERE ProviderId = @LegacyProviderId AND ProfileDefinitionId = @ProfileDefinitionId and  (UntilDate is not null and UntilDate<=getDate())))   
 BEGIN
  UPDATE ProviderProfile SET ModifiedDate = GETDATE(),UntilDate=null WHERE ProviderId = @LegacyProviderId AND ProfileDefinitionId = @ProfileDefinitionId and  (UntilDate is not null and UntilDate<=getDate())
 END 
 ----  Added by Deepa on 29th March 2023 
 END 
 
 ELSE IF @IsMsRecord = 1 AND EXISTS(SELECT MembershipId FROM ProviderMembership WHERE ProviderId = @LegacyProviderId AND MembershipId = @MembershipId AND IsMsRecord = 0 and (UntilDate is null or UntilDate > getDate()))                    
 BEGIN              
 print 'ProviderMembership update1'  
  UPDATE ProviderMembership SET IsMsRecord = @IsMsRecord, ModifiedDate = GETDATE() WHERE ProviderId = @LegacyProviderId AND MembershipId = @MembershipId              
 END              
 ELSE IF @MembershipId = 839 AND EXISTS(SELECT MembershipId FROM ProviderMembership WHERE ProviderId = @LegacyProviderId AND MembershipId = @MembershipId AND IsMsRecord = 0 and (UntilDate is null or UntilDate > getDate()))                
 BEGIN                
 print 'ProviderMembership update2'  
     UPDATE ProviderMembership SET IsMsRecord = @IsMsRecord, MembershipNumber= @LicenseNumber, ModifiedDate = GETDATE()              
     WHERE ProviderId = @LegacyProviderId AND MembershipId = @MembershipId              
 END               
 -- HL-1550 to update LicenseNumber for 875 & 876 
Else If @MembershipId in( 875,876) and @LicenseNumber is not null and EXISTS(SELECT MembershipId FROM ProviderMembership WHERE ProviderId = @LegacyProviderId AND MembershipId = @MembershipId and (UntilDate is null or UntilDate > getDate()))
Begin
	 print 'ProviderMembership update for' + cast (@MembershipId as varchar(5))   
	 UPDATE ProviderMembership SET IsMsRecord = @IsMsRecord, MembershipNumber= @LicenseNumber, ModifiedDate = GETDATE()              
     WHERE ProviderId = @LegacyProviderId AND MembershipId = @MembershipId            
End
-- HL-1550 ends 

 IF (@IsMsRecord = 0 and  @LicenseNumber is not null AND EXISTS(SELECT MembershipId FROM ProviderMembership WHERE ProviderId = @LegacyProviderId AND MembershipId = @MembershipId AND IsMsRecord = 0) )                 
 BEGIN            
   --Change by Harry on 23-01-2022  
   print 'ProviderMembership update3'   
   print @LicenseNumber  
   print @MembershipId
 UPDATE ProviderMembership SET MembershipNumber=@LicenseNumber, ModifiedDate = GETDATE() WHERE ProviderId = @LegacyProviderId AND MembershipId = @MembershipId 
 

IF (EXISTS(SELECT ProviderProfileId FROM ProviderProfile WHERE ProviderId = @LegacyProviderId  and (UntilDate is not null and  UntilDate<=getDate())))   
 BEGIN
 
   UPDATE ProviderProfile SET ModifiedDate = GETDATE(),UntilDate=null WHERE ProviderId = @LegacyProviderId  and (UntilDate is not null and UntilDate<=getDate())
 END 
 
 END            
        
end        
END 