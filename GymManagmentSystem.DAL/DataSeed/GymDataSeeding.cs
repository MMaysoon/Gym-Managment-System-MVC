using GymManagmentSystem.DAL.DBContext;
using GymManagmentSystem.DAL.Models;
using GymManagmentSystem.DAL.Models.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace GymManagementSystem.DAL.DataSeed
{
    public static class GymDataSeeding
    {
        public static async Task SeedAsync(GymDBContext dbContext, string seedFilesPath, ILogger logger, CancellationToken ct = default)
        {
            try
            {
                if (!await dbContext.Plans.AnyAsync(ct))
                {
                    var plans = LoadDataFromJsonFile(Path.Combine(seedFilesPath, "plans.json"));
                    if (plans.Count == 0)
                    {
                        logger.LogWarning("No plans found in plans.json; using the built-in sample plans.");
                        plans = GetDefaultPlans();
                    }
                    await dbContext.Plans.AddRangeAsync(plans, ct);
                    logger.LogInformation("Seeded {Count} plans.", plans.Count);
                }

                if (dbContext.ChangeTracker.HasChanges())
                    await dbContext.SaveChangesAsync(ct);

                await SeedSyntheticMembersAsync(dbContext, logger, ct);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Gym data seeding failed.");
                throw;
            }
        }

        private static async Task SeedSyntheticMembersAsync(GymDBContext dbContext, ILogger logger, CancellationToken ct)
        {
            var sampleMembers = GetDefaultMembers();
            var sampleEmails = sampleMembers.Select(member => member.Email).ToList();
            var existingEmails = (await dbContext.Members
                .Where(member => sampleEmails.Contains(member.Email))
                .Select(member => member.Email)
                .ToListAsync(ct))
                .ToHashSet(StringComparer.OrdinalIgnoreCase);
            var membersToAdd = sampleMembers
                .Where(member => !existingEmails.Contains(member.Email))
                .ToList();

            if (membersToAdd.Count > 0)
            {
                await dbContext.Members.AddRangeAsync(membersToAdd, ct);
                await dbContext.SaveChangesAsync(ct);
                logger.LogInformation("Seeded {Count} synthetic members and their health records.", membersToAdd.Count);
            }

            var seededMembers = (await dbContext.Members
                .Where(member => sampleEmails.Contains(member.Email))
                .ToListAsync(ct))
                .ToDictionary(member => member.Email, StringComparer.OrdinalIgnoreCase);
            var seededMemberIds = seededMembers.Values.Select(member => member.Id).ToList();
            var membersWithMemberships = await dbContext.Memberships
                .Where(membership => seededMemberIds.Contains(membership.MemberId))
                .Select(membership => membership.MemberId)
                .Distinct()
                .ToListAsync(ct);
            var activePlans = await dbContext.Plans
                .Where(plan => plan.IsActive)
                .OrderBy(plan => plan.DurationInDays)
                .ToListAsync(ct);

            if (activePlans.Count == 0)
                return;

            var now = DateTime.Now;
            var membershipSeeds = new[]
            {
                (Email: sampleMembers[0].Email, Plan: activePlans[0], EndDate: now.AddDays(activePlans[0].DurationInDays)),
                (Email: sampleMembers[1].Email, Plan: activePlans[^1], EndDate: now.AddDays(activePlans[^1].DurationInDays)),
                (Email: sampleMembers[2].Email, Plan: activePlans[0], EndDate: now.AddDays(-10))
            };
            var membershipsToAdd = membershipSeeds
                .Where(seed => seededMembers.ContainsKey(seed.Email))
                .Where(seed => !membersWithMemberships.Contains(seededMembers[seed.Email].Id))
                .Select(seed => CreateMembership(seededMembers[seed.Email], seed.Plan, seed.EndDate))
                .ToList();

            if (membershipsToAdd.Count == 0)
                return;

            await dbContext.Memberships.AddRangeAsync(membershipsToAdd, ct);
            await dbContext.SaveChangesAsync(ct);
            logger.LogInformation("Seeded {Count} synthetic memberships.", membershipsToAdd.Count);
        }

        private static List<Member> GetDefaultMembers() =>
        [
            CreateMember("Amina Hassan", "amina.hassan@example.com", "01000000001", new DateOnly(1994, 5, 12), Gender.Female, 65m, 165m, "O+"),
            CreateMember("Karim Nabil", "karim.nabil@example.com", "01100000002", new DateOnly(1990, 8, 23), Gender.Male, 82m, 178m, "A+"),
            CreateMember("Salma Youssef", "salma.youssef@example.com", "01200000003", new DateOnly(1998, 2, 17), Gender.Female, 58.5m, 162m, "B+"),
            CreateMember("Youssef Adel", "youssef.adel@example.com", "01500000004", new DateOnly(1987, 11, 6), Gender.Male, 91m, 181m, "AB+")
        ];

        private static Member CreateMember(
            string name,
            string email,
            string phone,
            DateOnly dateOfBirth,
            Gender gender,
            decimal weight,
            decimal height,
            string bloodType)
        {
            var member = new Member
            {
                Name = name,
                Email = email,
                Phone = phone,
                DateOfBirth = dateOfBirth,
                Gender = gender,
                IsActive = true,
                Address = new Address
                {
                    BuildingNumber = 1,
                    street = "Test Street",
                    City = "Cairo"
                },
                MemberSessions = new HashSet<Booking>(),
                MemberPlans = new HashSet<MemberShip>(),
                HealthRecord = new HealthRecord
                {
                    Weight = weight,
                    Height = height,
                    BloodType = bloodType,
                    Note = "Synthetic seed data for development and testing."
                }
            };
            member.HealthRecord.Member = member;
            return member;
        }

        private static MemberShip CreateMembership(Member member, Plan plan, DateTime endDate) =>
            new()
            {
                Member = member,
                Plan = plan,
                EndDate = endDate
            };

        private static List<Plan> GetDefaultPlans() =>
        [
            new Plan
            {
                Name = "Basic Plan",
                Description = "A flexible monthly membership for everyday gym access.",
                DurationInDays = 30,
                Price = 500m,
                IsActive = true
            },
            new Plan
            {
                Name = "Premium Plan",
                Description = "A three-month membership for members looking for longer-term training.",
                DurationInDays = 90,
                Price = 1200m,
                IsActive = true
            }
        ];

        private static List<Plan> LoadDataFromJsonFile(string filePath)
        {
            if (!File.Exists(filePath))
                return [];

            var options = new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            };
            options.Converters.Add(new JsonStringEnumConverter());
            return JsonSerializer.Deserialize<List<Plan>>(File.ReadAllText(filePath), options) ?? [];
        }
    }
}
