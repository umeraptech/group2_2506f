# Karnel Travel Guide — Complete eProject Report

**Official Website URL:** `http://www.Karneltravelguide.com`  
**Technology Stack:** ASP.NET Core 8.0 MVC (C#), Entity Framework Core 8, SQL Server 2019 LocalDB (`(localdb)\MSSQLLocalDB`), Bootstrap 5, HTML5/CSS3/JavaScript  
**Submission Deliverables Included:** Source Code, SQL Server Schema & Seed Script (`Database/KarnelTravelGuide.sql`), SQL Server Database Backup (`Database/KarnelTravelGuide.bak`), and Complete Documentation.

---

## 1. Certificate of Completion

This is to certify that the eProject titled **"Karnel Travel Guide"** (`http://www.Karneltravelguide.com`) has been designed, developed, tested, and documented in partial fulfillment of the eProject curriculum requirements. All functional requirements, coding standards, database backups, and verification checklists have been completed.

- **Project Title:** Karnel Travel Guide  
- **Client:** Karnel Travels (Tours and Travels Company)  
- **Completion Date:** November 26, 2026  

---

## 2. Table of Contents

1. Certificate of Completion  
2. Table of Contents  
3. Problem Definition  
4. Customer Requirement Specification  
5. Project Plan  
6. E-R Diagrams  
7. Algorithms  
8. GUI Standards Document  
9. Interface Design Document  
10. Task Sheet  
11. Project Review and Monitoring Report  
12. Unit Testing Check List  
13. Final Check List  
14. Login Credentials & Deployment Guide  

---

## 3. Problem Definition

Karnel Travels is a Tours and Travels Company offering transportation facilities between cities and tourist destinations, curated tour packages, hotel/resort accommodations, and restaurant recommendations. Previously lacking a centralized digital portal, Karnel Travels required a URL-specific web application (`http://www.Karneltravelguide.com`) where customers can:
- Discover tourist spots, intercity travel routes, hotels, restaurants, and resorts;
- Search and filter listings by location, price, quality rating, capacity quantity, and real-time availability;
- View newly launched properties and promotional package discounts;
- Place tour, transport, and accommodation orders online;
- Submit visitor feedback and ratings;
- Enable administrators to manage booking orders, customer feedback, and catalog inventory.

---

## 4. Customer Requirement Specification

| Req ID | Requirement Description | Implemented Module / Route |
|---|---|---|
| CRS-01 | URL-specific branding for `http://www.Karneltravelguide.com` | `_Layout.cshtml`, `Home/Index`, Footer & Metadata |
| CRS-02 | Navigation menu with Home, About Us, Search, Information (5 sub-links), Contact Us | `_Layout.cshtml` sticky responsive navbar |
| CRS-03 | About Us page detailing company background, transportation, packages, and transport + accommodation bundles | `HomeController.About` (`/About`) |
| CRS-04 | Search page for tourist spots (beaches, monuments, mountains, etc.) and hotels, restaurants, resorts by location, price, quality, quantity, availability + link to Advanced Search | `SearchController.Index` (`/Search`) & `SearchController.Advanced` (`/Search/Advanced`) |
| CRS-05 | Information Hub containing 5 links (Tourist Spots, Travel Information, Hotel Information, Restaurant Information, Resorts Information) + new hotels/restaurants/resorts + packages & discounts | `InformationController` (`/Information`, `/Information/TouristSpots`, `/Information/Travel`, `/Information/Hotels`, `/Information/Restaurants`, `/Information/Resorts`) |
| CRS-06 | Contact Us page supporting both online order placement and user feedback collection | `ContactController` (`/Contact`, `PlaceOrder`, `SubmitFeedback`) |
| CRS-07 | Code comments explaining program logic and regular database backup | Commented C#/Razor/SQL files + `Database/KarnelTravelGuide.bak` |

---

## 5. Project Plan

| Phase | Milestone | Duration | Deliverables |
|---|---|---|---|
| Phase 1 | Requirement Analysis & Architecture | Days 1–3 | Problem Definition, CRS, E-R Schema |
| Phase 2 | Database & Entity Layer | Days 4–6 | `ApplicationDbContext`, 9 EF Core Entities, `DbInitializer`, SQL Server DB |
| Phase 3 | Business Logic & Controllers | Days 7–11 | `TravelSearchService`, Home/Search/Information/Contact/Admin Controllers |
| Phase 4 | UI Design & Responsive Views | Days 12–16 | Razor Views, CSS Design System, 25 Custom SVG Illustrations |
| Phase 5 | Testing, Backup & Documentation | Days 17–20 | Build & HTTP verification, `.bak` & `.sql` export, Project Report |

---

## 6. E-R Diagrams

```mermaid
erDiagram
    TOURIST_SPOTS {
        int Id PK
        string Name
        string Location
        string Country
        string Category
        decimal EntryFee
        int QualityStars
        int GroupCapacity
        bool IsAvailable
        bool IsFeatured
    }
    TRAVEL_OPTIONS {
        int Id PK
        string Title
        string TransportType
        string OriginCity
        string DestinationCity
        string Duration
        decimal Price
        int QualityStars
        string QualityTier
        int SeatQuantity
        bool IsAvailable
        bool IsNew
    }
    HOTELS {
        int Id PK
        string Name
        string Location
        string Country
        decimal PricePerNight
        int QualityStars
        int RoomQuantity
        bool IsAvailable
        bool IsNew
        int DiscountPercent
    }
    RESTAURANTS {
        int Id PK
        string Name
        string Location
        string Country
        string Cuisine
        decimal AveragePrice
        int QualityStars
        int SeatingQuantity
        bool IsAvailable
        bool IsNew
        int DiscountPercent
    }
    RESORTS {
        int Id PK
        string Name
        string Location
        string Country
        string ResortType
        decimal PricePerNight
        int QualityStars
        int VillaQuantity
        bool IsAvailable
        bool IsNew
        int DiscountPercent
    }
    TRAVEL_PACKAGES {
        int Id PK
        string Title
        string Destination
        int DurationDays
        decimal OriginalPrice
        decimal DiscountedPrice
        int DiscountPercent
        int AvailableSlots
        bool IsAvailable
    }
    BOOKING_ORDERS {
        int Id PK
        string OrderReference UK
        string CustomerName
        string CustomerEmail
        string OrderCategory
        string ItemName
        date TravelDate
        int Quantity
        decimal EstimatedTotal
        string Status
    }
    CUSTOMER_FEEDBACKS {
        int Id PK
        string VisitorName
        string Email
        int Rating
        string Category
        string Comments
        datetime SubmittedAt
    }
    ADMIN_USERS {
        int Id PK
        string Username UK
        string PasswordHash
        string FullName
        string Role
    }
```

---

## 7. Algorithms

### Algorithm 1: Multi-Criteria Search & Advanced Search (`TravelSearchService.ExecuteSearchAsync`)
1. Receive `SearchViewModel` parameters (`Query`, `Category`, `Location`, `SpotCategory`, `MinPrice`, `MaxPrice`, `MinQuality`, `MinQuantity`, `OnlyAvailable`, `SortBy`).
2. Populate distinct `AvailableLocations` and `AvailableSpotCategories` from SQL Server.
3. Normalize `Query` and `Location` to lowercase trimmed strings.
4. Determine target entity sets (`All` or a specific category: `TouristSpots`, `Hotels`, `Restaurants`, `Resorts`, `Travel`).
5. For each active entity set, compose parameterized `IQueryable` predicates:
   - Keyword match across Name/Title, Location, Country, Category/Cuisine, and Description.
   - Location match against `Location` / `Country` (or `OriginCity` / `DestinationCity` for Transport).
   - Price bounds (`>= MinPrice` and `<= MaxPrice`).
   - Quality star threshold (`>= MinQuality`).
   - Capacity threshold (`GroupCapacity` / `RoomQuantity` / `SeatingQuantity` / `VillaQuantity` / `SeatQuantity >= MinQuantity`).
   - Availability predicate (`IsAvailable == true` and quantity > 0).
6. Apply selected sort order (`relevance`, `price_asc`, `price_desc`, `quality_desc`) and execute asynchronously.

### Algorithm 2: Online Order Placement (`ContactController.PlaceOrder`)
1. Validate customer fields (`CustomerName`, `CustomerEmail`, `CustomerPhone`, `ItemName`, `TravelDate`, `Quantity`) using Data Annotations and anti-forgery token verification.
2. Call `ResolveUnitPriceAsync(ItemName)` to look up the current price (including hotel/resort discounts or package discounted prices) from SQL Server.
3. Compute `EstimatedTotal = unitPrice * Quantity`.
4. Generate a unique order reference `KTG-YYYYMMDD-XXXX` and set initial `Status = "Pending"`.
5. Insert into `BookingOrders`, commit transaction, and display confirmation banner with reference ID.

### Algorithm 3: Administrator Authentication (`AdminController.Login`)
1. Query `AdminUsers` by normalized `Username`.
2. Verify password using `SecurityHelper.VerifyPassword` (PBKDF2-HMAC-SHA256, 100,000 iterations, constant-time byte comparison).
3. On success, issue encrypted Cookie Authentication principal and redirect to `/Admin/Dashboard`.

---

## 8. GUI Standards Document

- **Color Palette:** Deep Navy (`#0f2942`), Dark Navy (`#091a2b`), Coastal Teal (`#0d9488`), Sunlit Gold (`#f59e0b`), Neutral Slate Background (`#f8fafc`).
- **Typography:** Clean sans-serif stack (`"Segoe UI", system-ui, -apple-system, sans-serif`) with bold headings and high-contrast readable body text.
- **Navigation Consistency:** Sticky top navigation bar containing Home, About Us, Search, Information (dropdown with Hub + 5 sub-guides), Contact Us, and Admin portal button.
- **Badges & Indicators:** `NEW` teal pills for recently added properties, red discount badges (`SAVE 20%`), amber 5-star quality glyphs, and green/red availability statuses.
- **Responsiveness:** Bootstrap 5 responsive grid (`col-md-*`, `col-lg-*`, `row-cols-*`) adapting seamlessly across desktop, tablet, and mobile viewports.

---

## 9. Interface Design Document

| View / Screen | Route | Primary Components |
|---|---|---|
| Home Page | `/` | Hero banner, Quick Search form, 5-guide shortcut strip, Featured Spots, Discount Packages, Testimonials |
| About Us | `/About` | Company overview, 4 facility cards (Transit, Packages, Combined Bundles, Hospitality Guide) |
| Search Page | `/Search` | Basic search bar (Keyword, Category, Location, Max Price, Min Quality, Min Quantity, Available Only) + Advanced Search button + Unified Results |
| Advanced Search | `/Search/Advanced` | Full range filters (Spot Category, Min/Max Price, Quality, Quantity, Availability, Sort Order) + Unified Results |
| Information Hub | `/Information` | 5 required category cards, Special Packages & Discounts, Newly Added Hotels/Restaurants/Resorts |
| Directory Pages | `/Information/{Action}` | Filtered card grids with direct "Book/Order" links pre-filling Contact Us |
| Contact Us | `/Contact` | Place Order form (with auto-complete catalog items), Feedback form (1–5 rating + topic), Recent Feedback |
| Admin Login & Dashboard | `/Admin/Login`, `/Admin/Dashboard` | Cookie-protected login, Orders status manager, Add Spot/Hotel/Route forms, Feedback log |

---

## 10. Task Sheet

| Task ID | Task Description | Assigned Role | Status |
|---|---|---|---|
| T-01 | Project setup & SQL Server LocalDB configuration | Lead Developer | Completed |
| T-02 | Entity models, DbContext & sample data seeding | Database Architect | Completed |
| T-03 | Shared `TravelSearchService` & MVC Controllers | Backend Developer | Completed |
| T-04 | Responsive Razor Views, CSS & SVG Travel Artwork | UI/UX Developer | Completed |
| T-05 | Admin Authentication & Order/Catalog Management | Security & Admin Dev | Completed |
| T-06 | SQL Schema Script, `.bak` Backup & Project Report | QA & Documentation | Completed |

---

## 11. Project Review and Monitoring Report

- **Review 1 (Mid-Project Check):** Verified database schema creation (`KarnelTravelGuideDb`), seed data population across all 9 tables, and navigation menu alignment with CRS-02.
- **Review 2 (Pre-Final Verification):** Verified `Search` and `Advanced Search` parity across all 5 entity types, `Contact Us` order persistence + feedback submission, Admin login/authorization, and zero build warnings/errors.

---

## 12. Unit Testing Check List

| Test Case ID | Scenario | Expected Result | Verified |
|---|---|---|---|
| UT-01 | Load Home Page (`/`) | Returns HTTP 200; renders featured spots, packages, and stats | Yes |
| UT-02 | Load About Us (`/About`) | Returns HTTP 200; displays Karnel Travels & 4 facility cards | Yes |
| UT-03 | Search by Location & Max Price (`/Search?Location=Hunza&MaxPrice=500`) | Filters matching spots, hotels, restaurants, resorts, transport | Yes |
| UT-04 | Advanced Search with Quality & Availability (`/Search/Advanced?MinQuality=5&OnlyAvailable=true`) | Returns only 5-star available records sorted as chosen | Yes |
| UT-05 | Information Hub & 5 sub-pages (`/Information/*`) | All 6 routes return HTTP 200 with accurate data | Yes |
| UT-06 | Place Order on Contact Us (`POST /Contact/PlaceOrder`) | Saves `BookingOrder` with generated `KTG-*` reference & calculated total | Yes |
| UT-07 | Submit Feedback on Contact Us (`POST /Contact/SubmitFeedback`) | Persists `CustomerFeedback` to SQL Server and displays confirmation | Yes |
| UT-08 | Admin Login & Order Status Update (`/Admin/Login`, `/Admin/Dashboard`) | Rejects invalid credentials; allows authenticated admin to update order status | Yes |

---

## 13. Final Check List

- [x] URL branding (`http://www.Karneltravelguide.com`) displayed across layout and documentation  
- [x] Menu includes Home, About Us, Search, Information (all 5 sub-links), and Contact Us  
- [x] Search page supports tourist spots & hospitality filters + link to Advanced Search  
- [x] Information page shows 5 links, new hotels/restaurants/resorts, and packages/discounts  
- [x] Contact Us page supports placing orders and collecting visitor feedback  
- [x] Code blocks commented with clear logic explanations  
- [x] SQL Server schema script (`Database/KarnelTravelGuide.sql`) and backup (`Database/KarnelTravelGuide.bak`) generated  

---

## 14. Login Credentials & Deployment Guide

### Administrator Portal Credentials
- **Admin URL:** `/Admin/Login`
- **Username:** `admin`
- **Password:** `Karnel@2026`

### Database Connection
- **Server:** `(localdb)\MSSQLLocalDB`
- **Database Name:** `KarnelTravelGuideDb`
- **Authentication:** Windows Integrated (`Trusted_Connection=True`)
- **Backup File:** `Database/KarnelTravelGuide.bak`
- **SQL Script:** `Database/KarnelTravelGuide.sql`

### How to Run Locally
```powershell
cd "Project\zamair KarnelTravelGuide E PROJECT 3RD Semester"
dotnet run
```
Then open the displayed `http://localhost:<port>` URL in your browser.
