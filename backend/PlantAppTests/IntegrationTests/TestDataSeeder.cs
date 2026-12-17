using Microsoft.EntityFrameworkCore;
using PlantApp.Data;
using PlantApp.Domain.Models;
using PlantApp.Domain.Models.Categories;

namespace PlantAppTests.IntegrationTests;

public static class TestDataSeeder
{
    public static async Task SeedAsync(AppDbContext db)
    {

        // ------------------------------------------
        // FRAGRANCES
        // ------------------------------------------

        var fragrances = new List<Fragrance>
        {
            new() { Name = "Sweet" },
            new() { Name = "Floral" },
            new() { Name = "Citrus" },
            new() { Name = "Herbal" },
            new() { Name = "Spicy" },
            new() { Name = "Woody" },
            new() { Name = "Unpleasant" },
            new() { Name = "No fragrance" }
        };

        db.Fragrances.AddRange(fragrances);
        await db.SaveChangesAsync();


        // ------------------------------------------
        // PLANT FAMILIES
        // ------------------------------------------

        var families = new List<PlantFamily>
        {
            new() { Name = "Araceae" },
            new() { Name = "Asparagaceae" },
            new() { Name = "Rosaceae" },
            new() { Name = "Lamiaceae" },
            new() { Name = "Cactaceae" }
        };

        db.PlantFamilies.AddRange(families);
        await db.SaveChangesAsync();

        // ------------------------------------------
        // USERS
        // ------------------------------------------

        var admin = new User
        {
            Email = "admin@test.com",
            Password = "$2a$11$ntRsz56rolGPWi8XNBZii.VWRszgT5wQlmK7MSYA7j.GfhJNcGjnG",
            Username = "testadmin",
            DisplayName = "Test Admin",
            RoleId = 1,
            Gender = 'F',
            DateOfBirth = new DateOnly(1990, 5, 10),
            Contact = "admin@test.com"
        };

        var user1 = new User
        {
            Email = "user1@test.com",
            Password = "$2a$11$ntRsz56rolGPWi8XNBZii.VWRszgT5wQlmK7MSYA7j.GfhJNcGjnG",
            Username = "testuser1",
            DisplayName = "Test User 1",
            RoleId = 3,
            Gender = 'F',
            DateOfBirth = new DateOnly(2000, 3, 15),
            Contact = "user1@test.com"
        };

        var user2 = new User
        {
            Email = "user2@test.com",
            Password = "$2a$11$ntRsz56rolGPWi8XNBZii.VWRszgT5wQlmK7MSYA7j.GfhJNcGjnG",
            Username = "testuser2",
            DisplayName = "Test User 2",
            RoleId = 3,
            Gender = 'M',
            DateOfBirth = new DateOnly(1998, 8, 20),
            Contact = "user2@test.com"
        };

        db.Users.AddRange(admin, user1, user2);
        await db.SaveChangesAsync();

        // ------------------------------------------
        // LOAD MIGRATION LOOKUP DATA
        // ------------------------------------------
        var sunlights = await db.Sunlights.OrderBy(x => x.Id).ToListAsync();
        var aspects = await db.Aspects.OrderBy(x => x.Id).ToListAsync();
        var soils = await db.Soils.OrderBy(x => x.Id).ToListAsync();
        var moistures = await db.Moistures.OrderBy(x => x.Id).ToListAsync();
        var phs = await db.Phs.OrderBy(x => x.Id).ToListAsync();
        var exposures = await db.Exposures.OrderBy(x => x.Id).ToListAsync();
        var habits = await db.Habits.OrderBy(x => x.Id).ToListAsync();
        var seasons = await db.Seasons.OrderBy(x => x.Id).ToListAsync();
        var countries = await db.Countries.OrderBy(x => x.Id).ToListAsync();
        var frequencies = await db.Frequencies.OrderBy(x => x.Id).ToListAsync();
        var attributeTypes = await db.PlantAttributeTypes.OrderBy(x => x.Id).ToListAsync();
        var hardinessLevels = await db.HardinessLevels.OrderBy(x => x.Id).ToListAsync();
        var spreads = await db.Spreads.OrderBy(x => x.Id).ToListAsync();
        var heightTypes = await db.HeightTypes.OrderBy(x => x.Id).ToListAsync();
        var growthTimes = await db.TimeToFullHeight.OrderBy(x => x.Id).ToListAsync();

        // ------------------------------------------
        // PLANTS
        // ------------------------------------------

        var monstera = new Plant
        {
            BotanicalName = "Monstera deliciosa",
            CommonName = "Swiss Cheese Plant",
            FragranceId = fragrances[0].Id,
            HardinessLevelId = hardinessLevels[1].Id,
            SpreadTypeId = spreads[3].Id,
            HeightTypeId = heightTypes[2].Id,
            TimeToFullHeightId = growthTimes[2].Id,
            FamilyId = families[0].Id,
            IsSpecie = true,
            IsLowMaintenance = true,
            IsDroughtResistant = false,
            IsPlantForPollinators = false,
            Toxicity = "Toxic to pets",
            Cultivation = "Grow in bright indirect light.",
            PestResistance = "Moderate",
            DiseaseResistance = "Moderate",
            Pruning = "Remove damaged leaves.",
            Propagation = "Stem cuttings",
            EntityDescription = "A popular tropical indoor plant.",
            Sunlights = new List<Sunlight>
            {
                sunlights[0], sunlights[1]
            },
            Aspects = new List<Aspect>
            {
                aspects[0], aspects[3]
            },
            SoilTypes = new List<SoilType>
            {
                soils[0], soils[2]
            },
            Moistures = new List<Moisture>
            {
                moistures[0], moistures[2]
            },
            Phs = new List<Ph>
            {
                phs[0], phs[2]
            },
            Exposures = new List<Exposure>
            {
                exposures[0]
            },
            Habits = new List<PlantApp.Domain.Models.Habit>
            {
                habits[0], habits[1]
            },
            Seasons = new List<Season>
            {
                seasons[0], seasons[1], seasons[2], seasons[3]
            }
        };

        var pothos = new Plant
        {
            BotanicalName = "Epipremnum aureum",
            CommonName = "Golden Pothos",
            FragranceId = fragrances[7].Id,
            HardinessLevelId = hardinessLevels[0].Id,
            SpreadTypeId = spreads[3].Id,
            HeightTypeId = heightTypes[6].Id,
            TimeToFullHeightId = growthTimes[1].Id,
            FamilyId = families[0].Id,
            IsSpecie = true,
            IsLowMaintenance = true,
            IsDroughtResistant = true,
            IsPlantForPollinators = false,
            Toxicity = "Toxic to pets",
            Cultivation = "Suitable for indoor growing.",
            PestResistance = "Good",
            DiseaseResistance = "Good",
            Pruning = "Trim trailing stems.",
            Propagation = "Water propagation",
            EntityDescription = "A trailing tropical houseplant.",
            Sunlights = new List<Sunlight>
            {
                sunlights[1], sunlights[2]
            },
            Aspects = new List<Aspect>
            {
                aspects[1], aspects[2]
            },
            SoilTypes = new List<SoilType>
            {
                soils[0], soils[3]
            },
            Moistures = new List<Moisture>
            {
                moistures[0], moistures[2]
            },
            Phs = new List<Ph>
            {
                phs[0], phs[2]
            },
            Exposures = new List<Exposure>
            {
                exposures[0], exposures[1]
            },
            Habits = new List<PlantApp.Domain.Models.Habit>
            {
                habits[1], habits[10]
            },
            Seasons = new List<Season>
            {
                seasons[0], seasons[1]
            }
        };

        var rose = new Plant
        {
            BotanicalName = "Rosa canina",
            CommonName = "Dog Rose",
            FragranceId = fragrances[1].Id,
            HardinessLevelId = hardinessLevels[5].Id,
            SpreadTypeId = spreads[3].Id,
            HeightTypeId = heightTypes[3].Id,
            TimeToFullHeightId = growthTimes[3].Id,
            FamilyId = families[2].Id,
            IsSpecie = true,
            IsLowMaintenance = false,
            IsDroughtResistant = false,
            IsPlantForPollinators = true,
            Toxicity = "Non-toxic",
            Cultivation = "Grow outdoors in a sunny position.",
            PestResistance = "Moderate",
            DiseaseResistance = "Moderate",
            Pruning = "Prune after flowering.",
            Propagation = "Seeds and cuttings",
            EntityDescription = "A flowering outdoor shrub.",
            Sunlights = new List<Sunlight>
            {
                sunlights[0]
            },
            Aspects = new List<Aspect>
            {
                aspects[0], aspects[2], aspects[3]
            },
            SoilTypes = new List<SoilType>
            {
                soils[0], soils[1]
            },
            Moistures = new List<Moisture>
            {
                moistures[0]
            },
            Phs = new List<Ph>
            {
                phs[1], phs[2]
            },
            Exposures = new List<Exposure>
            {
                exposures[1]
            },
            Habits = new List<PlantApp.Domain.Models.Habit>
            {
                habits[0], habits[7]
            },
            Seasons = new List<Season>
            {
                seasons[1], seasons[2]
            }
        };

        var lavender = new Plant
        {
            BotanicalName = "Lavandula angustifolia",
            CommonName = "English Lavender",
            FragranceId = fragrances[3].Id,
            HardinessLevelId = hardinessLevels[6].Id,
            SpreadTypeId = spreads[2].Id,
            HeightTypeId = heightTypes[2].Id,
            TimeToFullHeightId = growthTimes[2].Id,
            FamilyId = families[3].Id,
            IsSpecie = true,
            IsLowMaintenance = true,
            IsDroughtResistant = true,
            IsPlantForPollinators = true,
            Toxicity = "Generally considered low risk",
            Cultivation = "Requires well-drained soil.",
            PestResistance = "Good",
            DiseaseResistance = "Good",
            Pruning = "Prune after flowering.",
            Propagation = "Cuttings",
            EntityDescription = "An aromatic Mediterranean shrub.",
            Sunlights = new List<Sunlight>
            {
                sunlights[0]
            },
            Aspects = new List<Aspect>
            {
                aspects[0], aspects[2]
            },
            SoilTypes = new List<SoilType>
            {
                soils[1], soils[2]
            },
            Moistures = new List<Moisture>
            {
                moistures[0]
            },
            Phs = new List<Ph>
            {
                phs[1], phs[2]
            },
            Exposures = new List<Exposure>
            {
                exposures[1]
            },
            Habits = new List<PlantApp.Domain.Models.Habit>
            {
                habits[0], habits[11]
            },
            Seasons = new List<Season>
            {
                seasons[1], seasons[2]
            }
        };

        var cactus = new Plant
        {
            BotanicalName = "Echinopsis oxygona",
            CommonName = "Easter Lily Cactus",
            FragranceId = fragrances[4].Id,
            HardinessLevelId = hardinessLevels[0].Id,
            SpreadTypeId = spreads[1].Id,
            HeightTypeId = heightTypes[1].Id,
            TimeToFullHeightId = growthTimes[4].Id,
            FamilyId = families[4].Id,
            IsSpecie = true,
            IsLowMaintenance = true,
            IsDroughtResistant = true,
            IsPlantForPollinators = true,
            Toxicity = "Non-toxic",
            Cultivation = "Use a free-draining cactus mix.",
            PestResistance = "Good",
            DiseaseResistance = "Good",
            Pruning = "Remove damaged growth.",
            Propagation = "Offsets and seeds",
            EntityDescription = "A flowering cactus.",
            Sunlights = new List<Sunlight>
            {
                sunlights[0], sunlights[1]
            },
            Aspects = new List<Aspect>
            {
                aspects[0], aspects[2]
            },
            SoilTypes = new List<SoilType>
            {
                soils[2]
            },
            Moistures = new List<Moisture>
            {
                moistures[0], moistures[1]
            },
            Phs = new List<Ph>
            {
                phs[0], phs[2]
            },
            Exposures = new List<Exposure>
            {
                exposures[1]
            },
            Habits = new List<PlantApp.Domain.Models.Habit>
            {
                habits[2], habits[11]
            },
            Seasons = new List<Season>
            {
                seasons[0], seasons[1]
            }
        };

        var plants = new List<Plant>
        {
            monstera, pothos, rose, lavender, cactus
        };

        db.Plants.AddRange(plants);
        await db.SaveChangesAsync();

        // ------------------------------------------
        // SYNONYM PLANT
        // ------------------------------------------

        var monsteraSynonym = new Plant
        {
            BotanicalName = "Monstera deliciosa var. borsigiana",
            CommonName = "Borsigiana Monstera",
            SynonymParentPlantId = monstera.Id,
            TimeToFullHeightId = growthTimes[2].Id,
            FamilyId = families[0].Id,
            IsSpecie = false
        };

        db.Plants.Add(monsteraSynonym);
        await db.SaveChangesAsync();

        // ------------------------------------------
        // PLANT SEASON ATTRIBUTES
        // ------------------------------------------

        var seasonAttributes = new List<PlantSeasonAttribute>
        {
            new()
            {
                PlantId = rose.Id,
                SeasonId = seasons[1].Id,
                PlantAttributeTypeId = attributeTypes[0].Id,
                Colour = "Pink"
            },
            new()
            {
                PlantId = rose.Id,
                SeasonId = seasons[2].Id,
                PlantAttributeTypeId = attributeTypes[2].Id,
                Colour = "Red"
            },
            new()
            {
                PlantId = lavender.Id,
                SeasonId = seasons[1].Id,
                PlantAttributeTypeId = attributeTypes[0].Id,
                Colour = "Purple"
            },
            new()
            {
                PlantId = monstera.Id,
                SeasonId = seasons[0].Id,
                PlantAttributeTypeId = attributeTypes[1].Id,
                Colour = "Green"
            },
            new()
            {
                PlantId = cactus.Id,
                SeasonId = seasons[1].Id,
                PlantAttributeTypeId = attributeTypes[0].Id,
                Colour = "White"
            }
        };

        db.PlantSeasonAttributes.AddRange(seasonAttributes);

        // ------------------------------------------
        // PLACES
        // ------------------------------------------

        var places = new List<Place>
        {
            new()
            {
                Name = "Living Room",
                Address = "Test Street 1",
                City = "Zagreb",
                UserId = user1.Id,
                CountryId = countries[0].Id,
                SunlightIntensity = 4,
                HumidityIntensity = 3
            },
            new()
            {
                Name = "Balcony",
                Address = "Test Street 1",
                City = "Zagreb",
                UserId = user1.Id,
                CountryId = countries[0].Id,
                SunlightIntensity = 5,
                HumidityIntensity = 2
            },
            new()
            {
                Name = "Bedroom",
                Address = "Test Street 1",
                City = "Zagreb",
                UserId = user1.Id,
                CountryId = countries[0].Id,
                SunlightIntensity = 2,
                HumidityIntensity = 4
            },
            new()
            {
                Name = "Garden",
                Address = "Test Street 2",
                City = "Munich",
                UserId = user2.Id,
                CountryId = countries[1].Id,
                SunlightIntensity = 5,
                HumidityIntensity = 3
            },
            new()
            {
                Name = "Terrace",
                Address = "Test Street 3",
                City = "Ljubljana",
                UserId = user2.Id,
                CountryId = countries[2].Id,
                SunlightIntensity = 4,
                HumidityIntensity = 2
            },
            new()
            {
                Name = "Greenhouse",
                Address = "Test Street 4",
                City = "Vienna",
                UserId = admin.Id,
                CountryId = countries[3].Id,
                SunlightIntensity = 3,
                HumidityIntensity = 5
            }
        };

        db.Places.AddRange(places);
        await db.SaveChangesAsync();

        // ------------------------------------------
        // PLANT GROUPS
        // ------------------------------------------

        var group1 = new PlantGroup
        {
            Name = "Indoor Plants",
            Description = "Indoor plant collection",
            UserId = user1.Id
        };

        var group2 = new PlantGroup
        {
            Name = "Outdoor Plants",
            Description = "Plants growing outdoors",
            UserId = user1.Id
        };

        var group3 = new PlantGroup
        {
            Name = "Garden Collection",
            Description = "Garden plants",
            UserId = user2.Id
        };

        db.PlantGroups.AddRange(group1, group2, group3);
        await db.SaveChangesAsync();

        // ------------------------------------------
        // PLANTED PLANTS
        // ------------------------------------------

        var planted = new List<Planted>
        {
            new()
            {
                PlaceId = places[0].Id,
                PlantId = monstera.Id,
                Name = "My Monstera",
                DatePlanted = DateOnly.FromDateTime(DateTime.UtcNow.AddDays(-90)),
                Source = "Garden center",
                Note = "Growing well",
                IsOutside = false,
                PlantStatusId = 1,
                PlantGroupId = group1.Id
            },
            new()
            {
                PlaceId = places[0].Id,
                PlantId = pothos.Id,
                Name = "Golden Pothos",
                DatePlanted = DateOnly.FromDateTime(DateTime.UtcNow.AddDays(-45)),
                Source = "Gift",
                IsOutside = false,
                PlantStatusId = 5,
                PlantGroupId = group1.Id
            },
            new()
            {
                PlaceId = places[1].Id,
                PlantId = cactus.Id,
                Name = "My Cactus",
                DatePlanted = DateOnly.FromDateTime(DateTime.UtcNow.AddDays(-120)),
                Source = "Garden center",
                IsOutside = true,
                PlantStatusId = 1,
                PlantGroupId = group2.Id
            },
            new()
            {
                PlaceId = places[2].Id,
                PlantId = monstera.Id,
                Name = "Bedroom Monstera",
                DatePlanted = DateOnly.FromDateTime(DateTime.UtcNow.AddDays(-20)),
                Source = "Cutting",
                IsOutside = false,
                PlantStatusId = 8,
                PlantGroupId = group1.Id
            },
            new()
            {
                PlaceId = places[3].Id,
                PlantId = rose.Id,
                Name = "Garden Rose",
                DatePlanted = DateOnly.FromDateTime(DateTime.UtcNow.AddDays(-200)),
                Source = "Nursery",
                IsOutside = true,
                PlantStatusId = 6,
                PlantGroupId = group3.Id
            },
            new()
            {
                PlaceId = places[4].Id,
                PlantId = lavender.Id,
                Name = "Lavender",
                DatePlanted = DateOnly.FromDateTime(DateTime.UtcNow.AddDays(-150)),
                Source = "Nursery",
                IsOutside = true,
                PlantStatusId = 1,
                PlantGroupId = group3.Id
            }
        };

        db.Planteds.AddRange(planted);
        await db.SaveChangesAsync();

        // ------------------------------------------
        // GROWTH LOGS
        // ------------------------------------------

        var growthLogs = new List<GrowthLog>
        {
            new()
            {
                Title = "New leaves appeared",
                Note = "The plant is growing well.",
                PlantStatusId = 1,
                ObservationDate = DateOnly.FromDateTime(DateTime.UtcNow.AddDays(-5)),
                PlaceId = places[0].Id,
                PlantGroupId = group1.Id,
                Planted = new List<Planted> { planted[0] }
            },
            new()
            {
                Title = "Yellowing leaves",
                Note = "Some leaves started turning yellow.",
                PlantStatusId = 2,
                ObservationDate = DateOnly.FromDateTime(DateTime.UtcNow.AddDays(-3)),
                PlaceId = places[0].Id,
                PlantGroupId = group1.Id,
                Planted = new List<Planted> { planted[1] }
            },
            new()
            {
                Title = "Flowering",
                Note = "The rose has started flowering.",
                PlantStatusId = 6,
                ObservationDate = DateOnly.FromDateTime(DateTime.UtcNow.AddDays(-2)),
                PlaceId = places[3].Id,
                PlantGroupId = group3.Id,
                Planted = new List<Planted> { planted[4] }
            },
            new()
            {
                Title = "New growth",
                Note = "New growth observed.",
                PlantStatusId = 5,
                ObservationDate = DateOnly.FromDateTime(DateTime.UtcNow),
                PlaceId = places[4].Id,
                PlantGroupId = group3.Id,
                Planted = new List<Planted> { planted[5] }
            }
        };

        db.GrowthLogs.AddRange(growthLogs);
        await db.SaveChangesAsync();

        // ------------------------------------------
        // REMINDERS
        // ------------------------------------------

        var reminders = new List<Reminder>
        {
            new()
            {
                PlantedId = planted[0].Id,
                ReminderTypeId = 1,
                FrequencyTypeId = frequencies[0].Id,
                FrequencyNum = 7,
                OriginalDueDate = DateTime.UtcNow.AddDays(-1),
                NextDueDate = DateTime.UtcNow.AddDays(6),
                Note = "Water every week"
            },
            new()
            {
                PlantedId = planted[0].Id,
                ReminderTypeId = 2,
                FrequencyTypeId = frequencies[1].Id,
                FrequencyNum = 4,
                OriginalDueDate = DateTime.UtcNow.AddDays(-10),
                NextDueDate = DateTime.UtcNow.AddDays(18),
                Note = "Fertilize monthly"
            },
            new()
            {
                PlantedId = planted[1].Id,
                ReminderTypeId = 1,
                FrequencyTypeId = frequencies[0].Id,
                FrequencyNum = 5,
                OriginalDueDate = DateTime.UtcNow.AddDays(-2),
                NextDueDate = DateTime.UtcNow.AddDays(3),
                Note = "Check soil moisture"
            },
            new()
            {
                PlantedId = planted[4].Id,
                ReminderTypeId = 3,
                FrequencyTypeId = frequencies[2].Id,
                FrequencyNum = 3,
                OriginalDueDate = DateTime.UtcNow,
                NextDueDate = DateTime.UtcNow.AddMonths(3),
                Note = "Prune the rose"
            },
            new()
            {
                PlantedId = planted[5].Id,
                ReminderTypeId = 1,
                FrequencyTypeId = frequencies[1].Id,
                FrequencyNum = 2,
                OriginalDueDate = DateTime.UtcNow,
                NextDueDate = DateTime.UtcNow.AddDays(14),
                Note = "Water lavender"
            }
        };

        db.Reminders.AddRange(reminders);

        // ------------------------------------------
        // REMINDER HISTORY
        // ------------------------------------------

        var reminderHistory = new List<ReminderHistory>
        {
            new()
            {
                PlantedId = planted[0].Id,
                ReminderTypeId = 1,
                FrequencyTypeId = frequencies[0].Id,
                FrequencyNum = 7,
                DueDate = DateTime.UtcNow.AddDays(-8),
                DateDone = DateTime.UtcNow.AddDays(-8),
                delay = 0
            },
            new()
            {
                PlantedId = planted[0].Id,
                ReminderTypeId = 1,
                FrequencyTypeId = frequencies[0].Id,
                FrequencyNum = 7,
                DueDate = DateTime.UtcNow.AddDays(-15),
                DateDone = DateTime.UtcNow.AddDays(-14),
                delay = 1
            },
            new()
            {
                PlantedId = planted[1].Id,
                ReminderTypeId = 1,
                FrequencyTypeId = frequencies[0].Id,
                FrequencyNum = 5,
                DueDate = DateTime.UtcNow.AddDays(-6),
                DateDone = DateTime.UtcNow.AddDays(-6),
                delay = 0
            }
        };

        db.ReminderHistory.AddRange(reminderHistory);

        // ------------------------------------------
        // PLACE HISTORY
        // ------------------------------------------

        var placeHistory = new List<PlaceHistory>
        {
            new()
            {
                PlantedId = planted[0].Id,
                PlaceId = places[0].Id,
                StartDate = DateTime.UtcNow.AddDays(-90)
            },
            new()
            {
                PlantedId = planted[1].Id,
                PlaceId = places[0].Id,
                StartDate = DateTime.UtcNow.AddDays(-45)
            },
            new()
            {
                PlantedId = planted[4].Id,
                PlaceId = places[3].Id,
                StartDate = DateTime.UtcNow.AddDays(-200)
            }
        };

        db.PlaceHistory.AddRange(placeHistory);

        // ------------------------------------------
        // PLANT EXCHANGES
        // ------------------------------------------

        var exchanges = new List<PlantExchange>
        {
            new()
            {
                UserId = user1.Id,
                PlantedId = planted[1].Id,
                Title = "Golden Pothos for sale",
                Content = "Healthy Golden Pothos available.",
                PlantStatus = "Healthy",
                Contact = user1.Email,
                MainImage = "https://test.com/photos-main.jpg",
                IsActive = true,
                ExchangeTypeId = 1,
                City = "Zagreb",
                CountryId = countries[0].Id,
                Price = 10,
                Shipping = "Pickup"
            },
            new()
            {
                UserId = user1.Id,
                PlantedId = planted[2].Id,
                Title = "Cactus exchange",
                Content = "Looking to exchange this cactus.",
                PlantStatus = "Healthy",
                Contact = user1.Email,
                MainImage = "https://test.com/cactus-main.jpg",
                IsActive = true,
                ExchangeTypeId = 2,
                City = "Zagreb",
                CountryId = countries[0].Id,
                ExchangeFor = "Succulent",
                Shipping = "Pickup"
            },
            new()
            {
                UserId = user2.Id,
                PlantedId = planted[4].Id,
                Title = "Free rose cutting",
                Content = "Giving away a rose cutting.",
                PlantStatus = "Healthy",
                Contact = user2.Email,
                MainImage = "https://test.com/rose-main.jpg",
                IsActive = true,
                ExchangeTypeId = 3,
                City = "Munich",
                CountryId = countries[1].Id,
                Shipping = "Pickup"
            },
            new()
            {
                UserId = user2.Id,
                Title = "Inactive plant listing",
                Content = "This listing is no longer active.",
                PlantStatus = "Growing",
                Contact = user2.Email,
                MainImage = "https://test.com/inactive-main.jpg",
                IsActive = false,
                ExchangeTypeId = 1,
                City = "Ljubljana",
                CountryId = countries[2].Id,
                Price = 15,
                Shipping = "Pickup"
            }
        };

        db.PlantExchanges.AddRange(exchanges);

        // ------------------------------------------
        // USER RATINGS
        // ------------------------------------------

        var ratings = new List<UserRating>
        {
            new()
            {
                RaterId = user1.Id,
                RatedId = user2.Id,
                Rating = 5,
                Comment = "Great communication!"
            },
            new()
            {
                RaterId = user2.Id,
                RatedId = user1.Id,
                Rating = 4,
                Comment = "Friendly and reliable."
            },
            new()
            {
                RaterId = admin.Id,
                RatedId = user1.Id,
                Rating = 3,
                Comment = "Good overall experience."
            }
        };

        db.UserRatings.AddRange(ratings);

        // ------------------------------------------
        // IMAGES
        // ------------------------------------------

        var images = new List<Image>
        {
            new()
            {
                Url = "https://test.com/monstera-1.jpg",
                Copyright = "Test image",
                UserId = user1.Id,
                Plants = new List<Plant> { monstera }
            },
            new()
            {
                Url = "https://test.com/monstera-2.jpg",
                Copyright = "Test image",
                UserId = user1.Id,
                Plants = new List<Plant> { monstera }
            },
            new()
            {
                Url = "https://test.com/pothos-1.jpg",
                Copyright = "Test image",
                UserId = user1.Id,
                Plants = new List<Plant> { pothos }
            },
            new()
            {
                Url = "https://test.com/rose-1.jpg",
                Copyright = "Test image",
                UserId = user2.Id,
                Plants = new List<Plant> { rose }
            },
            new()
            {
                Url = "https://test.com/lavender-1.jpg",
                Copyright = "Test image",
                UserId = user2.Id,
                Plants = new List<Plant> { lavender }
            },
            new()
            {
                Url = "https://test.com/cactus-1.jpg",
                Copyright = "Test image",
                UserId = admin.Id,
                Plants = new List<Plant> { cactus }
            }
        };

        db.Images.AddRange(images);

        await db.SaveChangesAsync();

        var plantCount = await db.Plants.CountAsync();
    }
}

