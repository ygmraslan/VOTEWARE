using Business.Contants;

namespace Business.Concrete
{
    /// <summary>Etkinlik ve tarih işlemlerinin ortak kuralları. Kural bozulmuşsa mesajı, uygunsa null döner.</summary>
    internal static class EventRules
    {
        public const int MinimumDates = 2;
        public const int MaximumDates = 10;

        public static string? Check(DateTime deadline, IReadOnlyCollection<DateTime> dates)
        {
            if (deadline <= DateTime.Now) return Messages.DeadlineInPast;
            if (dates.Count is < MinimumDates or > MaximumDates) return Messages.DateCount;
            if (dates.Distinct().Count() != dates.Count) return Messages.DateRepeated;
            if (dates.Min() <= deadline) return Messages.DeadlineAfterDates;
            return null;
        }

        /// <summary>API istemcileri saati UTC gönderebilir, veritabanında yerel saat tutulur.</summary>
        public static DateTime ToLocal(DateTime value)
        {
            return value.Kind == DateTimeKind.Utc ? value.ToLocalTime() : value;
        }
    }
}
