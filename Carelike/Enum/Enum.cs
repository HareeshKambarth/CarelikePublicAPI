namespace Carelike.Enum
{
    public class Enum
    {
    }

    public enum Animation : int
    {
        NoAnimation = 1,
        FadeAnimation = 2,
        SlideLeftAnimation = 3,
        SlideRightAnimation = 4,
        SlideDownAnimation = 5,
        SlideUpAnimation = 6,
        ZoomInAnimation = 7,
        ZoomOutAnimation = 8,
        Rotate360Animation = 9,
        DissolveAnimation = 10
    }

    public enum UserRole : int
    {
        SuperAdmin = 1,
        Admin = 2,
        Company = 5,
        Client = 6,
        ImporterCompany = 7,
        IdentityReviewer = 8,
        DataFeedReviewer = 9,
        Healthlink = 10,
        MsSociety = 11,
        Epic = 12,
        UIHealth = 13,
        TrinityHealth = 14,
        ALZApp = 16,
        AutismSpeaks = 17
    }

    public enum FiletypeEnum : int
    {
        xls = 1,
        xlsx = 2,
        pdf = 3,
        xml = 4,
        json = 5
    }


    public enum ExceptionTypeEnum : int
    {
        DuplicateFile = 1,
        InvalidNameFormat = 2,
        InvalidHeaderFormat = 3,
        UnMappedCategories = 4
    }

    public enum ProviderAddressTypeEnum : int
    {
        Physical_Address = 1,
        Mailing_Address = 2,
        //Billing_Address = 3,
        Physical_Address_Second = 4,
        Physical_Address_Third = 5,
        Physical_Address_Fourth = 6
    }

    public enum ProviderPhoneTypeEnum : int
    {
        Phone = 2,
        Fax = 4,
        SecureFax = 5
    }

    public enum RuleMasterEnum : int
    {
        Name = 1,
        PhysicalAddress = 2,
        PhysicalZip = 3,
        MailingAddress = 4,
        MailingZip = 5,
        Phone = 6,
        Fax = 7,
        Email = 8
    }

    public enum FeedAction : int
    {
        Reject = 1,
        New = 2,
        Commit = 3,
        Escalate = 4,
        Cancel = 5,
        Waiting=6,
        Note = 7,
        Update = 8,
        Nochange = 9,
        CommitToLegacy = 10,
        Revert = 11
    }

    public enum FeedRecords : int
    {
        TotalRecords = 1,
        TotalSuccess = 2,
        TotalFailures = 3,
        TotalEscalated = 4
    }

    public enum FileFilter : int
    {
        All = 1,
        WithoutEsclate = 2,
        WithEsclate = 3
    }

    public enum RuleFilter : int
    {
        Matched = 1,
        UnMatched = 2,
        All = 3,
        OneToMany = 4
    }

    public enum LicenceAction : int
    {
        Extend = 1,
        Remove = 2,
        RemoveFromEmpt = 3,
        Expire = 4
    }

    public enum MembershipAction : int
    {
        Extend = 1,
        Remove = 2,
        RemoveFromEmpt = 3,
        Expire = 4
    }

    public enum MatchType : int
    {
        OneToOne = 1,
        UnMatched = 2,
        OneToMany = 3
    }

    public enum SearchType : int
    {
        ProviderId = 1,
        DbaName = 2,
        Address = 3,
        PhoneNumber = 4
    }

    public enum WhitelistUserType : int
    {
        //Carelike = 1,
        //MsSociety = 2,
        //Epic = 3,
        //UiHealth = 4,
        //Trinity = 5,
        //Bsw = 6
        Carelike = 1,
        Mayo = 3,
        Alz = 4,
        Arthritis = 5,
        MsSociety = 6,
        UiHealth = 7,
        Trinity = 8,
        Epic = 9,
        Bsw = 10
    }

    public enum ContactTypeEnum : int
    {
        SiteDirector = 2,
        Liaison = 4,
        Admissions = 5,
        Administrator = 6
    }

    public class ProviderConstraint
    {
        public const string Meditech = "a2cf4108-1914-4cf8-a0df-e709dec0bc47"; // Meditech Provider
    }
}