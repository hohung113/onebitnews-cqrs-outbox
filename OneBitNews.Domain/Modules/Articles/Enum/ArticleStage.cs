namespace OneBitNews.Domain.Modules.Articles.Enum
{
    public enum ArticleStage
    {
        Draft = 0,
        Submitted = 1,
        Review = 2,
        Revision = 3,
        Accepted = 4,
        Rejected = 5,
        Published = 6
    }
    public enum ArticleType
    {
        Research = 0,
        Review = 1,
        CaseStudy = 2
    }
    [Flags]
    public enum ContributionArea
    {
        None = 0,
        Writing = 1,
        Research = 2,
        DataAnalysis = 4,
        Review = 8
    }
    public enum ParticipantRole
    {
        Editor = 0,
        Reviewer = 1
    }
    public enum ReviewDecision
    {
        Accept = 0,
        Reject = 1,
        ReviseAndResubmit = 2
    }
    public enum UserRole
    {
        Author = 0,
        Editor = 1,
        Reviewer = 2,
        Admin = 3
    }
}
