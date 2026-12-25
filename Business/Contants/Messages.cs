namespace Business.Contants
{
    public static class Messages
    {
        public const string UserAdded = "User added successfully!";
        public const string UserDeleted = "User deleted successfully!";
        public const string UserNotFound = "The user was not found.";
        public const string UserCannotDeleteSelf = "You cannot delete your own account.";
        public const string EmailInUse = "This e-mail address is already registered.";
        public const string LoginFailed = "The e-mail address or password is wrong.";
        public const string LoginSucceeded = "Welcome!";

        public const string EventAdded = "Event added successfully!";
        public const string EventDeleted = "Event deleted successfully!";
        public const string EventUpdated = "Event updated successfully!";
        public const string EventNotFound = "The event was not found.";
        public const string NotAllowed = "Only the organiser can change this event.";
        public const string DeadlineInPast = "The voting deadline must be in the future.";
        public const string DeadlineAfterDates = "Voting must end before the earliest date of the event.";

        public const string DateAdded = "Date added successfully!";
        public const string DateDeleted = "Date deleted successfully!";
        public const string DateNotFound = "The date was not found.";
        public const string DateRepeated = "Each date can be suggested only once.";
        public const string DateCount = "An event needs between 2 and 10 dates.";

        public const string VoteAdded = "Your vote has been saved!";
        public const string VoteDeleted = "Your vote has been removed!";
        public const string VoteNotFound = "You have not voted for this event.";
        public const string VoteIncomplete = "Choose an answer for each date.";
        public const string VotingClosed = "Voting for this event has ended.";
    }
}
