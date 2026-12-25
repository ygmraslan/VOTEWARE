using Core.Entities.Concrete;
using Entities.Concrete;

namespace DataAccess.Concrete.EntityFramework.Context
{
    /// <summary>Boş veritabanına hayali kişiler ve etkinlikler ekler. Bu kişilerle giriş yapılamaz.</summary>
    public static class SampleData
    {
        public static void Seed(VoteWareContext context)
        {
            if (context.Events.Any()) return;

            var today = DateTime.Today;
            var users = new[] { "Deniz", "Ege", "Derya", "Umut", "Bahar" }
                .Select((name, i) => new User { UserName = name, Email = $"voter{i + 1}@example.com" }).ToList();

            context.Users.AddRange(users);
            context.Events.AddRange(
                New("Team dinner", "An evening out to celebrate the release.", users[0], 6,
                    [today.AddDays(9).AddHours(19), today.AddDays(10).AddHours(19), today.AddDays(13).AddHours(20)],
                    ["YMN", "YYN", "NYM", "MYY"]),
                New("C# study group", "Weekly meeting to work through exercises together.", users[1], 12,
                    [today.AddDays(14).AddHours(18), today.AddDays(16).AddHours(18)],
                    ["YN", "YM"]),
                New("Weekend hike", "An easy route of about ten kilometres.", users[2], 20,
                    [today.AddDays(23).AddHours(9), today.AddDays(24).AddHours(9), today.AddDays(30).AddHours(9), today.AddDays(31).AddHours(9)],
                    []),
                New("Board game night", "Bring your favourite game.", users[3], -3,
                    [today.AddDays(2).AddHours(19), today.AddDays(3).AddHours(19)],
                    ["NY", "MY", "YY", "NY", "YM"]));
            context.SaveChanges();

            Event New(string name, string description, User owner, int deadlineInDays, DateTime[] dates, string[] votes) => new()
            {
                EventName = name,
                Description = description,
                User = owner,
                Deadline = today.AddDays(deadlineInDays).AddHours(17),
                Dates = dates.Select((startsAt, d) => new Date
                {
                    StartsAt = startsAt,
                    Votes = votes.Select((choices, u) => new Vote { User = users[u], Choice = ToChoice(choices[d]) }).ToList()
                }).ToList()
            };
        }

        private static VoteChoice ToChoice(char letter) => letter switch
        {
            'Y' => VoteChoice.Yes,
            'M' => VoteChoice.Maybe,
            _ => VoteChoice.No
        };
    }
}
