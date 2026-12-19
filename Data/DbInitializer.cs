using KarnelTravelGuide.Models;
using Microsoft.EntityFrameworkCore;

namespace KarnelTravelGuide.Data
{
    /// <summary>
    /// Ensures the SQL Server database schema exists and seeds curated Pakistan travel data on first startup.
    /// </summary>
    public static class DbInitializer
    {
        /// <summary>
        /// Creates the database if missing and inserts initial Pakistan records for spots, transport, hotels,
        /// restaurants, resorts, packages, sample orders, feedback, and the default administrator account.
        /// </summary>
        public static async Task InitializeAsync(ApplicationDbContext context)
        {
            await context.Database.EnsureCreatedAsync();

            // If an older worldwide seed exists in the database, replace catalog items with the Pakistan dataset.
            bool hasLegacyGlobalSeed = await context.TouristSpots
                .AnyAsync(s => s.Country != "Pakistan" && s.Name == "Santorini Caldera & Oia Cliffs");

            if (hasLegacyGlobalSeed)
            {
                context.TouristSpots.RemoveRange(context.TouristSpots);
                context.TravelOptions.RemoveRange(context.TravelOptions);
                context.Hotels.RemoveRange(context.Hotels);
                context.Restaurants.RemoveRange(context.Restaurants);
                context.Resorts.RemoveRange(context.Resorts);
                context.TravelPackages.RemoveRange(context.TravelPackages);
                await context.SaveChangesAsync();
            }

            // Seed default Admin user if none exists.
            if (!await context.AdminUsers.AnyAsync())
            {
                context.AdminUsers.Add(new AdminUser
                {
                    Username = "admin",
                    PasswordHash = SecurityHelper.HashPassword("Karnel@2026"),
                    FullName = "Karnel Operations Manager",
                    Role = "Administrator"
                });
                await context.SaveChangesAsync();
            }

            // Seed Pakistan Tourist Spots across Beaches, Monuments, Mountains, Islands, and Cultural Heritage.
            if (!await context.TouristSpots.AnyAsync())
            {
                context.TouristSpots.AddRange(
                    new TouristSpot
                    {
                        Name = "Hunza Valley & Baltit",
                        Location = "Hunza",
                        Country = "Pakistan",
                        Category = "Mountains",
                        BestSeason = "April - October",
                        EntryFee = 35.00m,
                        QualityStars = 5,
                        GroupCapacity = 40,
                        IsAvailable = true,
                        IsFeatured = true,
                        Description = "Scenic Karakoram valley known for terraced apricot orchards, Rakaposhi views, and historic Baltit Fort.",
                        Highlights = "Baltit Fort, Attabad Lake, Eagle's Nest viewpoint",
                        ImageUrl = "https://loremflickr.com/800/500/hunza,pakistan?lock=1"
                    },
                    new TouristSpot
                    {
                        Name = "Badshahi Mosque & Fort",
                        Location = "Lahore",
                        Country = "Pakistan",
                        Category = "Monuments",
                        BestSeason = "October - March",
                        EntryFee = 20.00m,
                        QualityStars = 5,
                        GroupCapacity = 50,
                        IsAvailable = true,
                        IsFeatured = true,
                        Description = "Grand Mughal-era red sandstone mosque and neighboring Lahore Fort showcasing centuries of royal architecture.",
                        Highlights = "Mughal courtyard, Sheesh Mahal, Walled City food street",
                        ImageUrl = "https://loremflickr.com/800/500/badshahi,lahore?lock=2"
                    },
                    new TouristSpot
                    {
                        Name = "Clifton & Manora Coast",
                        Location = "Karachi",
                        Country = "Pakistan",
                        Category = "Beaches",
                        BestSeason = "November - March",
                        EntryFee = 25.00m,
                        QualityStars = 4,
                        GroupCapacity = 45,
                        IsAvailable = true,
                        IsFeatured = true,
                        Description = "Breezy Arabian Sea coastline featuring golden sands, boat rides to Manora Lighthouse, and evening promenades.",
                        Highlights = "Manora boat ride, coastal promenade, sunset viewpoint",
                        ImageUrl = "https://loremflickr.com/800/500/beach,karachi?lock=3"
                    },
                    new TouristSpot
                    {
                        Name = "Skardu & Shangrila Lake",
                        Location = "Skardu",
                        Country = "Pakistan",
                        Category = "Mountains",
                        BestSeason = "May - October",
                        EntryFee = 45.00m,
                        QualityStars = 5,
                        GroupCapacity = 35,
                        IsAvailable = true,
                        IsFeatured = true,
                        Description = "Gateway to K2 and Baltoro Glacier surrounded by turquoise alpine lakes, cold deserts, and granite peaks.",
                        Highlights = "Upper Kachura Lake, Katpana Desert, Shigar Fort",
                        ImageUrl = "https://loremflickr.com/800/500/skardu,pakistan?lock=4"
                    },
                    new TouristSpot
                    {
                        Name = "Astola Island Marine",
                        Location = "Pasni",
                        Country = "Pakistan",
                        Category = "Islands",
                        BestSeason = "October - April",
                        EntryFee = 65.00m,
                        QualityStars = 5,
                        GroupCapacity = 24,
                        IsAvailable = true,
                        IsFeatured = false,
                        Description = "Pakistan's largest offshore island along the Makran Coast with clear emerald waters, coral reefs, and cliffs.",
                        Highlights = "Boat charter from Pasni, snorkeling cove, cliff views",
                        ImageUrl = "https://loremflickr.com/800/500/island,sea?lock=5"
                    },
                    new TouristSpot
                    {
                        Name = "Mohenjo-daro Ruins",
                        Location = "Larkana",
                        Country = "Pakistan",
                        Category = "Cultural Heritage",
                        BestSeason = "November - February",
                        EntryFee = 18.00m,
                        QualityStars = 5,
                        GroupCapacity = 60,
                        IsAvailable = true,
                        IsFeatured = false,
                        Description = "UNESCO World Heritage bronze-age city of the Indus Valley Civilization featuring the Great Bath and brick streets.",
                        Highlights = "The Great Bath, Stupa Mound, Archaeological Museum",
                        ImageUrl = "https://loremflickr.com/800/500/ruins,pakistan?lock=6"
                    },
                    new TouristSpot
                    {
                        Name = "Swat & Malam Jabba",
                        Location = "Swat",
                        Country = "Pakistan",
                        Category = "Mountains",
                        BestSeason = "March - October & Dec - Feb",
                        EntryFee = 30.00m,
                        QualityStars = 5,
                        GroupCapacity = 40,
                        IsAvailable = true,
                        IsFeatured = false,
                        Description = "Lush northern valley with pine forests, emerald rivers, chairlifts, and scenic winter ski slopes.",
                        Highlights = "Malam Jabba chairlift, Mingora bazaar, Fizagat Park",
                        ImageUrl = "https://loremflickr.com/800/500/swat,pakistan?lock=7"
                    },
                    new TouristSpot
                    {
                        Name = "Kund Malir & Hingol",
                        Location = "Gwadar",
                        Country = "Pakistan",
                        Category = "Beaches",
                        BestSeason = "October - March",
                        EntryFee = 40.00m,
                        QualityStars = 5,
                        GroupCapacity = 30,
                        IsAvailable = false,
                        IsFeatured = false,
                        Description = "Dramatic Makran Coastal Highway desert beach flanked by Princess of Hope rock formations and Arabian Sea waves.",
                        Highlights = "Makran Coastal Highway, Princess of Hope, Buzi Pass",
                        ImageUrl = "https://loremflickr.com/800/500/coast,pakistan?lock=8"
                    }
                );
            }

            // Seed Pakistan Transportation Facilities (Travel Options).
            if (!await context.TravelOptions.AnyAsync())
            {
                context.TravelOptions.AddRange(
                    new TravelOption
                    {
                        Title = "Islamabad to Skardu Air",
                        TransportType = "Flight",
                        OriginCity = "Islamabad",
                        DestinationCity = "Skardu",
                        Duration = "1h 05m",
                        Price = 120.00m,
                        QualityStars = 5,
                        QualityTier = "Business",
                        SeatQuantity = 24,
                        IsAvailable = true,
                        IsNew = true,
                        ScheduleInfo = "Daily morning mountain flights",
                        Description = "Scenic northern flight over Nanga Parbat and Karakoram ridges connecting Islamabad directly to Skardu Airport.",
                        ImageUrl = "https://loremflickr.com/800/500/airplane,mountains?lock=11"
                    },
                    new TravelOption
                    {
                        Title = "Green Line Express Rail",
                        TransportType = "High-Speed Rail",
                        OriginCity = "Karachi",
                        DestinationCity = "Islamabad",
                        Duration = "21h 30m",
                        Price = 65.00m,
                        QualityStars = 5,
                        QualityTier = "First Class",
                        SeatQuantity = 54,
                        IsAvailable = true,
                        IsNew = false,
                        ScheduleInfo = "Daily 22:00 departure",
                        Description = "Pakistan Railways flagship air-conditioned parlour and sleeper train with onboard dining and Wi-Fi.",
                        ImageUrl = "https://loremflickr.com/800/500/train,railway?lock=12"
                    },
                    new TravelOption
                    {
                        Title = "Karakoram Executive Coach",
                        TransportType = "Luxury Coach",
                        OriginCity = "Islamabad",
                        DestinationCity = "Hunza",
                        Duration = "13h 00m",
                        Price = 48.00m,
                        QualityStars = 4,
                        QualityTier = "Luxury",
                        SeatQuantity = 32,
                        IsAvailable = true,
                        IsNew = true,
                        ScheduleInfo = "Daily 08:00 & 20:00 departures",
                        Description = "Reclining sleeper coach traveling along the scenic Karakoram Highway with refreshment stops at Besham and Chilas.",
                        ImageUrl = "https://loremflickr.com/800/500/bus,highway?lock=13"
                    },
                    new TravelOption
                    {
                        Title = "Lahore–Islamabad Motorway",
                        TransportType = "Luxury Coach",
                        OriginCity = "Lahore",
                        DestinationCity = "Islamabad",
                        Duration = "4h 15m",
                        Price = 22.00m,
                        QualityStars = 5,
                        QualityTier = "Business",
                        SeatQuantity = 40,
                        IsAvailable = true,
                        IsNew = false,
                        ScheduleInfo = "Every 60 minutes on M-2",
                        Description = "Express M-2 Motorway luxury coach with onboard entertainment, refreshments, and terminal lounge access.",
                        ImageUrl = "https://loremflickr.com/800/500/coach,road?lock=14"
                    },
                    new TravelOption
                    {
                        Title = "Karachi–Lahore SkyLink",
                        TransportType = "Flight",
                        OriginCity = "Karachi",
                        DestinationCity = "Lahore",
                        Duration = "1h 45m",
                        Price = 110.00m,
                        QualityStars = 5,
                        QualityTier = "Business",
                        SeatQuantity = 28,
                        IsAvailable = true,
                        IsNew = false,
                        ScheduleInfo = "6 flights daily",
                        Description = "Direct domestic air shuttle linking Jinnah International Karachi with Allama Iqbal International Lahore.",
                        ImageUrl = "https://loremflickr.com/800/500/flight,aircraft?lock=15"
                    },
                    new TravelOption
                    {
                        Title = "Gwadar & Astola Boat",
                        TransportType = "Cruise & Ferry",
                        OriginCity = "Pasni",
                        DestinationCity = "Astola Island",
                        Duration = "2h 30m",
                        Price = 75.00m,
                        QualityStars = 4,
                        QualityTier = "Luxury",
                        SeatQuantity = 16,
                        IsAvailable = false,
                        IsNew = false,
                        ScheduleInfo = "Weekend coastal charters",
                        Description = "Guided Arabian Sea boat transfer from Pasni jetty to Astola Island with life jackets and coastal crew.",
                        ImageUrl = "https://loremflickr.com/800/500/boat,sea?lock=16"
                    }
                );
            }

            // Seed Pakistan Hotels.
            if (!await context.Hotels.AnyAsync())
            {
                context.Hotels.AddRange(
                    new Hotel
                    {
                        Name = "Serena Hotel Islamabad",
                        Location = "Islamabad",
                        Country = "Pakistan",
                        PricePerNight = 220.00m,
                        QualityStars = 5,
                        QualityLabel = "5-Star Luxury",
                        RoomQuantity = 18,
                        IsAvailable = true,
                        IsNew = true,
                        DiscountPercent = 15,
                        Amenities = "Pool, Margalla Views, Airport Shuttle, Spa",
                        Description = "Flagship luxury hotel inspired by Islamic and Mughal heritage set against the Margalla Hills.",
                        ImageUrl = "https://loremflickr.com/800/500/hotel,luxury?lock=21"
                    },
                    new Hotel
                    {
                        Name = "Pearl Continental Lahore",
                        Location = "Lahore",
                        Country = "Pakistan",
                        PricePerNight = 165.00m,
                        QualityStars = 5,
                        QualityLabel = "5-Star Heritage",
                        RoomQuantity = 24,
                        IsAvailable = true,
                        IsNew = true,
                        DiscountPercent = 10,
                        Amenities = "Outdoor Pool, Fitness Club, Concierge, Fine Dining",
                        Description = "Landmark Mall Road hotel offering spacious executive suites, pools, and proximity to Lahore's heritage sites.",
                        ImageUrl = "https://loremflickr.com/800/500/hotel,suite?lock=22"
                    },
                    new Hotel
                    {
                        Name = "Hunza Serena Inn",
                        Location = "Hunza",
                        Country = "Pakistan",
                        PricePerNight = 140.00m,
                        QualityStars = 4,
                        QualityLabel = "4-Star Mountain",
                        RoomQuantity = 12,
                        IsAvailable = true,
                        IsNew = false,
                        DiscountPercent = 0,
                        Amenities = "Rakaposhi Terrace, Organic Garden, Guided Tours",
                        Description = "Peaceful stone-and-timber mountain lodge in Karimabad overlooking Rakaposhi and Ultar peaks.",
                        ImageUrl = "https://loremflickr.com/800/500/mountain,hotel?lock=23"
                    },
                    new Hotel
                    {
                        Name = "Avari Towers Karachi",
                        Location = "Karachi",
                        Country = "Pakistan",
                        PricePerNight = 155.00m,
                        QualityStars = 5,
                        QualityLabel = "5-Star City",
                        RoomQuantity = 20,
                        IsAvailable = true,
                        IsNew = false,
                        DiscountPercent = 12,
                        Amenities = "Executive Lounge, Pool, Airport Transfer, Wi-Fi",
                        Description = "Upscale downtown Karachi high-rise hotel with panoramic city views and coastal excursion desk.",
                        ImageUrl = "https://loremflickr.com/800/500/city,hotel?lock=24"
                    },
                    new Hotel
                    {
                        Name = "Swat Serena Hotel",
                        Location = "Swat",
                        Country = "Pakistan",
                        PricePerNight = 130.00m,
                        QualityStars = 4,
                        QualityLabel = "4-Star Heritage",
                        RoomQuantity = 0,
                        IsAvailable = false,
                        IsNew = false,
                        DiscountPercent = 0,
                        Amenities = "Lawn Gardens, Breakfast Included, Valley View",
                        Description = "Historic royal guest house in Saidu Sharif surrounded by manicured rose gardens and pine hills.",
                        ImageUrl = "https://loremflickr.com/800/500/garden,hotel?lock=25"
                    }
                );
            }

            // Seed Pakistan Restaurants.
            if (!await context.Restaurants.AnyAsync())
            {
                context.Restaurants.AddRange(
                    new Restaurant
                    {
                        Name = "Monal Margalla Dining",
                        Location = "Islamabad",
                        Country = "Pakistan",
                        Cuisine = "Pakistani & BBQ",
                        AveragePrice = 28.00m,
                        QualityStars = 5,
                        QualityLabel = "5-Star Hilltop",
                        SeatingQuantity = 45,
                        IsAvailable = true,
                        IsNew = true,
                        DiscountPercent = 10,
                        SignatureDishes = "Peshawari Karahi, Seekh Kabab, Kashmiri Chai",
                        Description = "Hilltop terrace overlooking Islamabad's Margalla Hills serving smoky live BBQ and traditional karahi.",
                        ImageUrl = "https://loremflickr.com/800/500/pakistan,food?lock=31"
                    },
                    new Restaurant
                    {
                        Name = "Haveli Walled City",
                        Location = "Lahore",
                        Country = "Pakistan",
                        Cuisine = "Lahori & Mughlai",
                        AveragePrice = 24.00m,
                        QualityStars = 5,
                        QualityLabel = "5-Star Rooftop",
                        SeatingQuantity = 38,
                        IsAvailable = true,
                        IsNew = true,
                        DiscountPercent = 0,
                        SignatureDishes = "Mutton Kunna, Lahori Chargha, Shahi Tukray",
                        Description = "Restored heritage haveli rooftop facing the illuminated domes of Badshahi Mosque on Food Street.",
                        ImageUrl = "https://loremflickr.com/800/500/lahore,food?lock=32"
                    },
                    new Restaurant
                    {
                        Name = "Kolachi Do Darya",
                        Location = "Karachi",
                        Country = "Pakistan",
                        Cuisine = "Coastal & Sajji",
                        AveragePrice = 22.00m,
                        QualityStars = 4,
                        QualityLabel = "4-Star Seafront",
                        SeatingQuantity = 60,
                        IsAvailable = true,
                        IsNew = false,
                        DiscountPercent = 15,
                        SignatureDishes = "Balochi Sajji, Grilled Red Snapper, Malai Boti",
                        Description = "Open-air Arabian Sea deck at Do Darya famous for fresh coastal seafood and Balochi-style roasts.",
                        ImageUrl = "https://loremflickr.com/800/500/seafood,restaurant?lock=33"
                    },
                    new Restaurant
                    {
                        Name = "Cafe De Hunza",
                        Location = "Hunza",
                        Country = "Pakistan",
                        Cuisine = "Northern & Cafe",
                        AveragePrice = 15.00m,
                        QualityStars = 4,
                        QualityLabel = "4-Star Mountain",
                        SeatingQuantity = 30,
                        IsAvailable = true,
                        IsNew = false,
                        DiscountPercent = 0,
                        SignatureDishes = "Walnut Cake, Yak Burger, Apricot Tart",
                        Description = "Cozy Karimabad mountain cafe celebrated for freshly baked walnut cake and glacier valley vistas.",
                        ImageUrl = "https://loremflickr.com/800/500/cafe,mountains?lock=34"
                    },
                    new Restaurant
                    {
                        Name = "Nisar Charsi Tikka",
                        Location = "Peshawar",
                        Country = "Pakistan",
                        Cuisine = "Peshawari Grill",
                        AveragePrice = 18.00m,
                        QualityStars = 4,
                        QualityLabel = "4-Star Traditional",
                        SeatingQuantity = 0,
                        IsAvailable = false,
                        IsNew = false,
                        DiscountPercent = 0,
                        SignatureDishes = "Dumba Karahi, Namkeen Tikka, Kabuli Pulao",
                        Description = "Iconic Namak Mandi grill house renowned across Pakistan for traditional charcoal-seared mutton tikka.",
                        ImageUrl = "https://loremflickr.com/800/500/kebab,bbq?lock=35"
                    }
                );
            }

            // Seed Pakistan Resorts.
            if (!await context.Resorts.AnyAsync())
            {
                context.Resorts.AddRange(
                    new Resort
                    {
                        Name = "Shangrila Resort Skardu",
                        Location = "Skardu",
                        Country = "Pakistan",
                        ResortType = "Lakefront Villa",
                        PricePerNight = 240.00m,
                        QualityStars = 5,
                        QualityLabel = "5-Star Lake Resort",
                        VillaQuantity = 10,
                        IsAvailable = true,
                        IsNew = true,
                        DiscountPercent = 20,
                        Facilities = "Lakefront Cottages, Boating, Orchard Lawn, Dining",
                        Description = "Iconic red-roofed cottages encircling Lower Kachura Lake beneath towering Karakoram peaks.",
                        ImageUrl = "https://loremflickr.com/800/500/lake,resort?lock=41"
                    },
                    new Resort
                    {
                        Name = "Pearl Continental Bhurban",
                        Location = "Murree",
                        Country = "Pakistan",
                        ResortType = "Mountain Resort",
                        PricePerNight = 260.00m,
                        QualityStars = 5,
                        QualityLabel = "5-Star Pine Retreat",
                        VillaQuantity = 14,
                        IsAvailable = true,
                        IsNew = true,
                        DiscountPercent = 10,
                        Facilities = "Heated Pool, Pine Trail, Wellness Spa, Valley Terrace",
                        Description = "High-elevation hillside resort nestled in Murree pine forests with Kashmir valley panoramas.",
                        ImageUrl = "https://loremflickr.com/800/500/mountain,resort?lock=42"
                    },
                    new Resort
                    {
                        Name = "Malam Jabba Ski Resort",
                        Location = "Swat",
                        Country = "Pakistan",
                        ResortType = "Mountain Spa",
                        PricePerNight = 210.00m,
                        QualityStars = 5,
                        QualityLabel = "5-Star Hill Resort",
                        VillaQuantity = 12,
                        IsAvailable = true,
                        IsNew = false,
                        DiscountPercent = 15,
                        Facilities = "Ski Slopes, Chairlift, Zipline, Bonfire Lounge",
                        Description = "Pakistan's premier mountain adventure resort featuring chairlifts, winter ski runs, and valley lodges.",
                        ImageUrl = "https://loremflickr.com/800/500/ski,resort?lock=43"
                    },
                    new Resort
                    {
                        Name = "Fairy Meadows Cottages",
                        Location = "Diamer",
                        Country = "Pakistan",
                        ResortType = "Eco-Retreat",
                        PricePerNight = 145.00m,
                        QualityStars = 4,
                        QualityLabel = "4-Star Eco-Lodge",
                        VillaQuantity = 16,
                        IsAvailable = true,
                        IsNew = false,
                        DiscountPercent = 0,
                        Facilities = "Timber Huts, Nanga Parbat Trail, Bonfire, Guided Treks",
                        Description = "Handcrafted wooden eco-cabins sitting on lush alpine meadows facing Nanga Parbat's snowy wall.",
                        ImageUrl = "https://loremflickr.com/800/500/cabin,mountains?lock=44"
                    }
                );
            }

            // Seed Pakistan Travel Packages & Discounts.
            if (!await context.TravelPackages.AnyAsync())
            {
                context.TravelPackages.AddRange(
                    new TravelPackage
                    {
                        Title = "Hunza & Attabad Escape",
                        Destination = "Islamabad to Hunza",
                        DurationDays = 6,
                        IncludesSummary = "Coach + Hunza Serena Inn + Baltit Fort + Breakfast",
                        OriginalPrice = 680.00m,
                        DiscountedPrice = 544.00m,
                        DiscountPercent = 20,
                        AvailableSlots = 12,
                        IsAvailable = true,
                        IsNew = true,
                        Description = "Six-day Karakoram journey pairing Attabad Lake boating, Baltit Fort heritage walks, and mountain stays.",
                        ImageUrl = "https://loremflickr.com/800/500/hunza,lake?lock=51"
                    },
                    new TravelPackage
                    {
                        Title = "Skardu & Shangrila Tour",
                        Destination = "Islamabad to Skardu",
                        DurationDays = 5,
                        IncludesSummary = "Mountain Flight + Shangrila Resort + Lake Boating",
                        OriginalPrice = 820.00m,
                        DiscountedPrice = 697.00m,
                        DiscountPercent = 15,
                        AvailableSlots = 14,
                        IsAvailable = true,
                        IsNew = true,
                        Description = "Direct Islamabad–Skardu flight with lakefront cottages at Shangrila and guided visits to Shigar & Katpana.",
                        ImageUrl = "https://loremflickr.com/800/500/skardu,lake?lock=52"
                    },
                    new TravelPackage
                    {
                        Title = "Swat & Malam Jabba Plan",
                        Destination = "Lahore to Swat Valley",
                        DurationDays = 4,
                        IncludesSummary = "Motorway Coach + Ski Resort + Chairlift Pass",
                        OriginalPrice = 460.00m,
                        DiscountedPrice = 368.00m,
                        DiscountPercent = 20,
                        AvailableSlots = 10,
                        IsAvailable = true,
                        IsNew = false,
                        Description = "Scenic Swat River valley retreat with chairlift passes, pine hikes, and evening bonfires at Malam Jabba.",
                        ImageUrl = "https://loremflickr.com/800/500/swat,valley?lock=53"
                    },
                    new TravelPackage
                    {
                        Title = "Lahore Heritage & Food",
                        Destination = "Karachi to Lahore",
                        DurationDays = 4,
                        IncludesSummary = "Return Flight + PC Lahore + Fort Tour + Haveli Dinner",
                        OriginalPrice = 520.00m,
                        DiscountedPrice = 442.00m,
                        DiscountPercent = 15,
                        AvailableSlots = 16,
                        IsAvailable = true,
                        IsNew = false,
                        Description = "Cultural getaway exploring Badshahi Mosque, Lahore Fort, and rooftop Mughlai dining in the Walled City.",
                        ImageUrl = "https://loremflickr.com/800/500/lahore,mosque?lock=54"
                    }
                );
            }

            await context.SaveChangesAsync();

            // Refresh sample orders & feedbacks if legacy global items were replaced or tables are empty.
            if (hasLegacyGlobalSeed)
            {
                context.BookingOrders.RemoveRange(context.BookingOrders);
                context.CustomerFeedbacks.RemoveRange(context.CustomerFeedbacks);
                await context.SaveChangesAsync();
            }

            // Seed sample Booking Orders and Customer Feedbacks for demonstration.
            if (!await context.BookingOrders.AnyAsync())
            {
                context.BookingOrders.AddRange(
                    new BookingOrder
                    {
                        OrderReference = "KTG-20261120-1001",
                        CustomerName = "Ayesha Khan",
                        CustomerEmail = "ayesha.khan@example.com",
                        CustomerPhone = "+92-300-5550142",
                        OrderCategory = "Tour Package",
                        ItemName = "Hunza & Attabad Escape",
                        TravelDate = DateTime.Today.AddDays(30),
                        Quantity = 2,
                        EstimatedTotal = 1088.00m,
                        SpecialRequests = "Rakaposhi-facing room preferred.",
                        Status = "Confirmed",
                        CreatedAt = DateTime.UtcNow.AddDays(-5)
                    },
                    new BookingOrder
                    {
                        OrderReference = "KTG-20261124-1002",
                        CustomerName = "Hamza Siddiqui",
                        CustomerEmail = "hamza.siddiqui@example.com",
                        CustomerPhone = "+92-321-5550192",
                        OrderCategory = "Transportation",
                        ItemName = "Islamabad to Skardu Air",
                        TravelDate = DateTime.Today.AddDays(18),
                        Quantity = 3,
                        EstimatedTotal = 360.00m,
                        SpecialRequests = "Window seats together on morning flight.",
                        Status = "Pending",
                        CreatedAt = DateTime.UtcNow.AddDays(-1)
                    }
                );
            }

            if (!await context.CustomerFeedbacks.AnyAsync())
            {
                context.CustomerFeedbacks.AddRange(
                    new CustomerFeedback
                    {
                        VisitorName = "Zainab Tariq",
                        Email = "zainab.tariq@example.com",
                        Rating = 5,
                        Category = "Tour Packages",
                        Comments = "Karnel Travels organized our Skardu flight and Shangrila Resort stay effortlessly. Everything matched the guide!",
                        SubmittedAt = DateTime.UtcNow.AddDays(-10)
                    },
                    new CustomerFeedback
                    {
                        VisitorName = "Bilal Ahmed",
                        Email = "bilal.ahmed@example.com",
                        Rating = 5,
                        Category = "Website Experience",
                        Comments = "The advanced search made filtering 5-star hotels in Islamabad and Lahore by room availability super fast.",
                        SubmittedAt = DateTime.UtcNow.AddDays(-4)
                    },
                    new CustomerFeedback
                    {
                        VisitorName = "Sanaullah Malik",
                        Email = "sanaullah.malik@example.com",
                        Rating = 4,
                        Category = "Transportation",
                        Comments = "Smooth Karakoram coach booking from Islamabad to Hunza. Clear schedules and helpful support.",
                        SubmittedAt = DateTime.UtcNow.AddDays(-2)
                    }
                );
            }

            await context.SaveChangesAsync();
        }
    }
}