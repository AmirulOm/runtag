# view pages documentation
This document provides an overview of the various view pages available in runtag.ai application. Each view page is designed to present specific information and functionalities to the user.

The pages would be developed by Dotnet 9 Razor 

## Styles and Layouts
- Colors:
    - #5EABD6 rgb(94, 171, 214)
    - #FEFBC7 rgb(254, 251, 199)
    - #FFB4B4 rgb(255, 180, 180)
    - #E14434 rgb(225, 68, 52)
- link to color scheme : https://colorhunt.co/palette/5eabd6fefbc7ffb4b4e14434
- Fonts:
    - Primary Font: 'Manrope'
    - Secondary Font: 'Roboto'
- Layouts:
    - The layouts would be optimized for mobile use for participants user, while for the admin and photograper users, the layouts would be optimized for desktop use (dashboard style).
    - The mobile layouts would be focus on scrollable views with larger touch targets/options/buttons.
    - The desktop layouts would be a left side navigation bar with top header bar for notifications/profile/settings.

---

## Razor Pages & Folder Structure (Tree View)

The application will use ASP.NET Core 9 Razor Pages. Views are grouped by **area / role** and by **feature**, to keep models and page models cohesive.

> Naming alignment:
> - Database `users.role` uses `Runner`, `Photographer`, `Admin`.
> - In UI we call them **Runner / Participant** (front-facing term) but the enum value is `Runner`.
> - View models should use `Runner` for anything that maps directly to the DB role, and free text `Participant` for UI labels.

### 1. Overall Pages Folder Tree

```text
/Pages
  /Shared
    _Layout.cshtml
    _Layout.Participant.cshtml
    _Layout.Photographer.cshtml
    _Layout.Admin.cshtml
    _ValidationScriptsPartial.cshtml
    _PagerPartial.cshtml
    _PhotoCardPartial.cshtml
    _EventCardPartial.cshtml
  /Account
    Login.cshtml
    Register.cshtml
    ForgotPassword.cshtml
    ResetPassword.cshtml
    ManageProfile.cshtml
  /Home
    Index.cshtml           // Landing page
    About.cshtml
    Terms.cshtml
    Privacy.cshtml
  /Events
    Index.cshtml           // List all/published events
    Details.cshtml         // Event landing page (uses event_pages table)
  /Participant
    Index.cshtml           // Participant (Runner) dashboard
    /Selfie
      Upload.cshtml
      Results.cshtml
    /BibSearch
      Index.cshtml
      Results.cshtml
    /Gallery
      Index.cshtml         // All matched photos
      Details.cshtml       // Single photo details / download link
    /Cart
      Index.cshtml
      Checkout.cshtml
      Payment.cshtml
      Success.cshtml
      Failed.cshtml
    /Orders
      Index.cshtml         // Past purchases
      Details.cshtml
  /Photographer
    Index.cshtml           // Photographer dashboard
    /Events
      Index.cshtml
      Details.cshtml
    /Upload
      Index.cshtml         // Bulk upload
      Completed.cshtml
    /Photos
      Index.cshtml         // List/filter uploaded photos
      Edit.cshtml          // Edit metadata/pricing
    /Orders
      Index.cshtml
      Details.cshtml
    /Payouts
      Index.cshtml
      Request.cshtml
  /Admin
    Index.cshtml           // Admin dashboard
    /Users
      Index.cshtml
      Edit.cshtml
      CreatePhotographer.cshtml
    /Events
      Index.cshtml
      Create.cshtml
      Edit.cshtml
      Details.cshtml
    /Photos
      Index.cshtml         // Global search/moderation
    /Withdrawals
      Index.cshtml
      Details.cshtml
```

> Note: Each `.cshtml` page will have a corresponding `PageModel` class (e.g. `Index.cshtml.cs`) in the same folder.

---

## 1. Landing / Home Page

**File(s):**
- `/Pages/Home/Index.cshtml`
- `/Pages/Home/Index.cshtml.cs` (PageModel)

Style :
- a welcome page with max width container of 1200px
- Multiple sections with a fix top navigation bar at the top ( scrobll down to see more sections)
- A footer at the bottom with links to social media, contact information, and other relevant links.

### Sections:
- Hero Section: A large banner with a catchy headline, subheadline, and a call-to-action button (e.g., "Get Started", "Learn More").
- Search by Image/Bib number Section: Allow users to search for photos using an image upload or by entering their bib number ( Would be pointing to login/sign up page for participants).
- About Section: Briefly describe the purpose of the application and its benefits.
- Features Section: Highlight key features of the application with icons and brief descriptions.
- Recent Events Section: Showcase upcoming events or recent activities (backed by `events` and `event_pages`).
- Testimonials Section: Display user testimonials or reviews. (These can be static content for now, no DB schema required.)
- Footer Section: Include links to social media, contact information, and other relevant links.

### View Model: `HomeIndexViewModel`

This model is purely a read model; only some parts are backed by the DB schema.

Key properties (DB-backed):
- `IEnumerable<EventSummaryDto> RecentEvents`
  - `Guid EventId`            // maps to events.id
  - `string Name`             // events.name
  - `DateTime? StartDate`     // events.start_date
  - `string? Location`        // events.location
  - `string? HeroImageUrl`    // event_pages.hero_image_url (if exists)
  - `string? Slug`            // event_pages.slug

Key properties (static/derived, no DB dependency):
- `IEnumerable<FeatureDto> Features`
  - `string IconCss`
  - `string Title`
  - `string Description`
- `IEnumerable<TestimonialDto> Testimonials`
  - `string Name`
  - `string RoleLabel` (Runner / Photographer) // Note: UI label, not DB `role`
  - `string Quote`
  - `string AvatarUrl`
- `bool IsAuthenticated`
- `string? UserRole` (Runner/Photographer/Admin) // maps to users.role

Hero search section (posts to search pages, does not persist data):
- `IFormFile? SelfieFile`
- `string? BibNumber`
- `Guid? SelectedEventId`

---

## Login page

**File(s):**
- `/Pages/Account/Login.cshtml`
- `/Pages/Account/Login.cshtml.cs`

- Simple and clean design with fields for username/email and password.
- Option for "Forgot Password" and "Sign Up" for new users.
- Google Sign-In option for quick access.

### View Model: `LoginInputModel`
- `string EmailOrUserName`
- `string Password`
- `bool RememberMe`
- `string? ReturnUrl`

Additional (external logins, identity-based, no custom DB table needed):
- `IEnumerable<ExternalLoginProviderDto> ExternalProviders`
  - `string DisplayName`
  - `string AuthenticationScheme`

---

## Sign Up Page

**File(s):**
- `/Pages/Account/Register.cshtml`
- `/Pages/Account/Register.cshtml.cs`

- Fields for username, email, password, and confirm password.

### View Model: `RegisterInputModel`
- `string UserName`              // maps to users.user_name
- `string Email`                 // users.email
- `string Password`
- `string ConfirmPassword`
- `string Role`                  // must be one of: Runner, Photographer (matches users.role CHECK)
- `bool AcceptTerms`

---

## 2. Participant User View Pages

**Layout**
- Uses `/Pages/Shared/_Layout.Participant.cshtml`
- Mobile-first, scrollable, top fixed nav:
  - Left: logo
  - Right: cart icon, profile menu

**Main entry:**
- `/Pages/Participant/Index.cshtml` (Dashboard)

- Dasboard Page style
- If user haven't uploaded selfie photo yet, show a banner at the top prompting them to upload their selfie for better photo matching.
- the layout is optimized for mobile use which focused on scrollable views.
- It has a top fix navigation bar with logo at left and checkout cart icon at right.
- Main content area with the following sections:
    - Photo Gallery Section: A grid layout displaying the user's photos with options to filter by event, date, or tags. A checkbox to select multiple photos for purchase.

### Participant Dashboard View Model: `ParticipantDashboardViewModel`

Backed mainly by `users`, `photos`, `orders`, `events`, `participant_faces` and `face_embeddings`.

- `bool HasUploadedSelfie`          // from users.selfie_image_url / participant_faces
- `string? SelfieThumbnailUrl`      // from users.selfie_image_url or a photo
- `IEnumerable<ParticipantEventSummaryDto> RecentEvents`
  - `Guid EventId`                  // events.id
  - `string EventName`              // events.name
  - `DateTime? Date`                // events.start_date
  - `int MatchedPhotoCount`         // count(photos) related to user for that event
- `IEnumerable<PhotoCardDto> RecommendedPhotos`
  - `Guid PhotoId`                  // photos.id
  - `string ThumbnailUrl`           // photos.thumbnail_url
  - `Guid EventId`                  // photos.event_id
  - `string EventName`              // events.name
  - `int PriceCents`                // photos.price_cents
  - `string Currency`               // photos.currency
  - `bool IsInCart`                 // derived from pending order/cart in memory

### Photo Gallery Page

**File(s):**
- `/Pages/Participant/Gallery/Index.cshtml`
- `/Pages/Participant/Gallery/Index.cshtml.cs`

Displays photos related to current user (matched by face or bib) with filters.

#### View Model: `ParticipantGalleryFilterModel`
- `Guid? EventId`                  // filter by events.id
- `DateTime? FromDate`             // filter by photos.created_at or shoot_time
- `DateTime? ToDate`
- `string? Tag`                    // logical tag, can be implemented via future tag table or ignored initially
- `string? BibNumber`              // search via bibs + photo_bibs
- Pagination:
  - `int PageNumber`
  - `int PageSize`

#### View Model: `ParticipantGalleryViewModel`
- `ParticipantGalleryFilterModel Filters`
- `PagedList<PhotoCardDto> Photos`
- `IEnumerable<EventFilterOptionDto> EventOptions`
  - `Guid EventId`
  - `string EventName`

Each `PhotoCardDto`:
- `Guid PhotoId`                   // photos.id
- `string ThumbnailUrl`            // photos.thumbnail_url
- `int PriceCents`                 // photos.price_cents
- `string Currency`                // photos.currency
- `IEnumerable<string> BibNumbers` // from bibs joined via photo_bibs
- `bool IsInCart`                  // from current cart
- `Guid EventId`                   // photos.event_id
- `string EventName`
- `bool IsFavorited`               // optional, can be stored later via favorites table; for now, this can be derived as false or omitted from DB

Photo selection:
- `ICollection<Guid> SelectedPhotoIds` bound to form post.

---

## Checkout Page (Participant User)

**File(s):**
- `/Pages/Participant/Cart/Index.cshtml`       (Cart overview)
- `/Pages/Participant/Cart/Checkout.cshtml`    (Confirm order, enter details)
- `/Pages/Participant/Cart/Payment.cshtml`     (Redirect / payment status)
- `/Pages/Participant/Cart/Success.cshtml`
- `/Pages/Participant/Cart/Failed.cshtml`

Backed by `orders`, `order_items`, `payments`.

### Cart View Model: `CartViewModel`
- `IEnumerable<CartItemViewModel> Items`
  - `Guid PhotoId`                 // photos.id
  - `string ThumbnailUrl`          // photos.thumbnail_url
  - `int UnitPriceCents`           // from photos.price_cents
  - `string Currency`              // photos.currency
  - `int Quantity`                 // maps to order_items.quantity
  - `string LicenseType`           // maps to order_items.license_type
  - `string ResolutionType`        // maps to order_items.resolution_type
- `int SubtotalCents`
- `int FeesCents`
- `int TotalCents`
- `string Currency`
- `bool CanCheckout`

### Checkout View Model: `CheckoutViewModel`
- `CartViewModel Cart`
- `BillingDetailsModel Billing`   // not persisted directly; used for payment provider payload
  - `string FullName`
  - `string Email`
  - `string Country`
- `string PaymentProvider`        // 'BillPlz'
- `string? RedirectUrl`           // BillPlz URL generated after creating payment
- `Guid? OrderId`                 // created orders.id

---

## Payment Page

**File(s):**
- `/Pages/Participant/Cart/Payment.cshtml` (shows “processing payment …”)

Backed by `orders` and `payments`.

### Payment View Model: `PaymentStatusViewModel`
- `Guid OrderId`                  // orders.id
- `Guid PaymentId`                // payments.id
- `string ExternalPaymentId`      // payments.external_payment_id
- `string Status`                 // payments.status / orders.status
- `DateTime CreatedAt`            // payments.created_at
- `DateTime? PaidAt`              // payments.paid_at
- `int AmountCents`               // payments.amount_cents
- `string Currency`               // payments.currency
- Call-to-action buttons:
  - “View Order Details”
  - “Back to My Photos”

---

## Selfie Search Pages (Participant)

**File(s):**
- `/Pages/Participant/Selfie/Upload.cshtml`
- `/Pages/Participant/Selfie/Upload.cshtml.cs`
- `/Pages/Participant/Selfie/Results.cshtml`
- `/Pages/Participant/Selfie/Results.cshtml.cs`

Backed by `photos`, `face_embeddings`, `participant_faces`, and Qdrant.

### Upload View Model: `SelfieUploadModel`
- `IFormFile SelfieFile` (required)
- `Guid? EventId`                  // limit search to events.id
- `bool RememberFaceForFutureSearches` // if true, create participant_faces row linked to face_embeddings

### Results View Model: `SelfieSearchResultsViewModel`
- `Guid SearchId`                  // transient; can be in memory or a job id, no dedicated DB table required
- `Guid? EventId`
- `IEnumerable<FaceMatchPhotoDto> Matches`
  - `Guid PhotoId`                 // photos.id
  - `string ThumbnailUrl`          // photos.thumbnail_url
  - `int PriceCents`               // photos.price_cents
  - `string Currency`              // photos.currency
  - `double Confidence`            // similarity score from Qdrant, not stored
  - `Guid EventId`                 // photos.event_id
  - `string EventName`

---

## Bib Search Pages (Participant)

**File(s):**
- `/Pages/Participant/BibSearch/Index.cshtml`
- `/Pages/Participant/BibSearch/Results.cshtml`

Backed by `bibs`, `photo_bibs`, `photos`, `events`.

### Bib Search Input Model: `BibSearchInputModel`
- `string BibNumber`
- `Guid? EventId`

### Bib Search Results View Model: `BibSearchResultsViewModel`
- `string BibNumber`
- `Guid? EventId`
- `IEnumerable<PhotoCardDto> Photos`    // same DTO as gallery
- Pagination information.

---

## Participant Orders Pages

**File(s):**
- `/Pages/Participant/Orders/Index.cshtml`
- `/Pages/Participant/Orders/Details.cshtml`

Backed by `orders`, `order_items`, `photos`.

### Orders List View Model: `ParticipantOrdersListViewModel`
- `PagedList<OrderSummaryDto> Orders`
  - `Guid OrderId`                 // orders.id
  - `DateTime CreatedAt`           // orders.created_at
  - `int TotalAmountCents`         // orders.total_amount_cents
  - `string Currency`              // orders.currency
  - `string Status`                // orders.status
  - `int PhotoCount`               // count(order_items.photo_id)

### Order Details View Model: `ParticipantOrderDetailsViewModel`
- `OrderSummaryDto Order`
- `IEnumerable<OrderPhotoDto> Photos`
  - `Guid PhotoId`                 // photos.id
  - `string ThumbnailUrl`          // photos.thumbnail_url
  - `string DownloadUrl`           // secure URL generated based on purchased order_items
  - `string LicenseType`           // order_items.license_type
  - `string ResolutionType`        // order_items.resolution_type

---

## Events Public Pages

**File(s):**
- `/Pages/Events/Index.cshtml`
- `/Pages/Events/Details.cshtml`

Backed by `events` and `event_pages`.

### Events List View Model: `EventsIndexViewModel`
- `IEnumerable<EventSummaryDto> Events`
  - `Guid EventId`
  - `string Name`
  - `DateTime? StartDate`
  - `string? Location`
  - `string Status`            // events.status
  - `bool IsPublished`         // from event_pages.is_published

### Event Details View Model: `EventDetailsViewModel`
- `Guid EventId`
- `string Name`
- `string? Location`
- `DateTime? StartDate`
- `DateTime? EndDate`
- `string? HeroImageUrl`       // event_pages.hero_image_url
- `string? Title`                  // event_pages.title
- `string? Subtitle`               // event_pages.subtitle
- `string? ContentHtml`            // event_pages.content_html
- `bool IsPublished`           // event_pages.is_published`

---

## 3. Photographer User View Pages

- Dashboard Page style
- the layout is optimized for desktop use which focused on dashboard style with left side navigation bar and
- No top fix navigation bar.
- left side navigation bar with links to Dashboard, Upload Photos, Settings, and Logout.

**Layout:**
- `/Pages/Shared/_Layout.Photographer.cshtml`
  - Left sidebar: Dashboard, Events, Upload, Photos, Orders, Payouts, Settings, Logout.
  - Top header: current event selector, notifications, profile.

### Photographer Dashboard

**File(s):**
- `/Pages/Photographer/Index.cshtml`

This page would
    - Allow photographers to upload photos for specific events.
    - View the status of their uploaded photos (e.g., pending, approved, processed ...).
    - Manage their profile and payment information.
    - View statistics related to their uploaded photos (e.g., number of views, purchases, etc. – note: `views` would require an additional table later; for now focus on orders and revenue from `photographer_earnings` / `order_items`).

#### View Model: `PhotographerDashboardViewModel`
- `IEnumerable<PhotographerEventSummaryDto> ActiveEvents`
  - `Guid EventId`                 // events.id
  - `string Name`                  // events.name
  - `DateTime? Date`               // events.start_date
  - `int PhotoCount`               // count(photos) per event
  - `int PendingProcessingCount`   // count(photos) where processing_status in ('pending','in_progress')
- `PhotoStatsSummaryDto PhotoStats`
  - `int TotalPhotos`              // photos for this photographer
  - `int ProcessedPhotos`          // processing_status = 'completed'
  - `int FailedPhotos`             // processing_status = 'failed'
- `SalesSummaryDto Sales`
  - `int TotalRevenueCents`        // sum(photographer_earnings.amount_cents) or derived from order_items
  - `int PendingPayoutCents`       // sum(photographer_earnings.amount_cents where withdrawal_id is null)
  - `int TotalOrders`              // count(distinct orders containing their photos)
- `IEnumerable<RecentOrderSummaryDto> RecentOrders`
  - `Guid OrderId`
  - `DateTime CreatedAt`
  - `int PhotographerShareCents`
  - `string Currency`

---

### Photographer Upload Pages

**File(s):**
- `/Pages/Photographer/Upload/Index.cshtml`
- `/Pages/Photographer/Upload/Completed.cshtml`

Backed by `photos` and S3.

#### Upload View Model: `PhotoUploadViewModel`
- `Guid SelectedEventId`           // events.id
- `IEnumerable<EventOptionDto> EventOptions`
  - `Guid EventId`
  - `string EventName`
- `int? DefaultPriceCents`         // default for photos.price_cents
- `string Currency`                // photos.currency (default MYR)
- `bool MakePhotosPublic`          // initial visibility_status: visible/hidden
- Client-side will send file list via JS to an upload endpoint using pre-signed URLs.

#### Completed View Model: `UploadCompletedViewModel`
- `Guid EventId`
- `int UploadedCount`
- `int FailedCount`
- `IEnumerable<string> FailedFileNames`

---

### Photographer Photos Management

**File(s):**
- `/Pages/Photographer/Photos/Index.cshtml`
- `/Pages/Photographer/Photos/Edit.cshtml`

Backed by `photos`, `bibs`, `photo_bibs`.

#### Photos List View Model: `PhotographerPhotosListViewModel`
- Filter model:
  - `Guid? EventId`
  - `string? Status` (Pending/Processed/Hidden)  
    - maps to photos.processing_status + photos.visibility_status
  - `string? BibNumber` // filter via joins on bibs + photo_bibs
- `PagedList<PhotographerPhotoRowDto> Photos`
  - `Guid PhotoId`                 // photos.id
  - `string ThumbnailUrl`          // photos.thumbnail_url
  - `Guid EventId`                 // photos.event_id
  - `string EventName`
  - `string ProcessingStatus`      // photos.processing_status
  - `string VisibilityStatus`      // photos.visibility_status
  - `int PriceCents`               // photos.price_cents
  - `string Currency`              // photos.currency

#### Photo Edit View Model: `PhotographerPhotoEditViewModel`
- `Guid PhotoId`
- `string ThumbnailUrl`
- `Guid EventId`
- `int PriceCents`
- `string Currency`
- `string VisibilityStatus`        // 'visible' / 'hidden'
- `IEnumerable<string> BibNumbers` // from bibs/photo_bibs
- Buttons:
  - Save changes (update `photos` and `photo_bibs`)
  - Re-run OCR / face detection (if allowed; triggers background jobs, no schema change)

> Note: generic free-form tags are not defined in `database.md`, so we drop `Tags` for now to stay consistent.

---

### Photographer Orders Page

**File(s):**
- `/Pages/Photographer/Orders/Index.cshtml`
- `/Pages/Photographer/Orders/Details.cshtml`

Backed by `orders`, `order_items`, `photos`, and optionally `photographer_earnings`.

#### Orders List View Model: `PhotographerOrdersListViewModel`
- Filters: `Guid? EventId`, `DateTime? FromDate`, `DateTime? ToDate`, `string? Status`
- `PagedList<PhotographerOrderSummaryDto> Orders`
  - `Guid OrderId`                 // orders.id
  - `DateTime CreatedAt`           // orders.created_at
  - `int TotalAmountCents`         // orders.total_amount_cents
  - `int PhotographerShareCents`   // from photographer_earnings or computed split
  - `string Currency`              // orders.currency
  - `string Status`                // orders.status

#### Order Details View Model: `PhotographerOrderDetailsViewModel`
- `PhotographerOrderSummaryDto Order`
- `IEnumerable<OrderPhotoDto> Photos`
  - `Guid PhotoId`
  - `string ThumbnailUrl`
  - `Guid EventId`
  - `string EventName`
  - `int PhotographerShareCents`
  - `string Currency`

---

### Photographer Payouts Page

**File(s):**
- `/Pages/Photographer/Payouts/Index.cshtml`
- `/Pages/Photographer/Payouts/Request.cshtml`

Backed by `withdrawals` and (optionally) `photographer_earnings`.

#### Payouts View Model: `PhotographerPayoutsViewModel`
- `int AvailableBalanceCents`      // derived from photographer_earnings minus withdrawals
- `int PendingPayoutCents`         // withdrawals where status in ('requested','approved')
- `PagedList<PayoutSummaryDto> Payouts`
  - `Guid PayoutId`                // withdrawals.id
  - `int AmountCents`              // withdrawals.amount_cents
  - `string Currency`              // withdrawals.currency
  - `string Status`                // withdrawals.status
  - `DateTime RequestedAt`         // withdrawals.requested_at
  - `DateTime? ProcessedAt`        // withdrawals.processed_at

#### Request Payout View Model: `PayoutRequestViewModel`
- `int AvailableBalanceCents`
- `int RequestedAmountCents`
- `string Method`                  // withdrawals.method (e.g. bank_transfer)
- `string? PayoutReference`        // withdrawals.payout_reference (read-only after creation)

---

## 4. Admin User View Pages

- Dashboard Page style
- the layout is optimized for desktop use which focused on dashboard style with left side navigation bar 
- Menu bar item
    - Dashboard
        - Total Active Users
        - Total purchases
        - Total Events
        - Total image ( group by event)
        - etc
    - Manage Users ( Create Photographer)
    - Manage Events ( Create Event ( with date/time/location/description .. ), Delete Event, publish/unpublish event)

**Layout:**
- `/Pages/Shared/_Layout.Admin.cshtml`
  - Left nav: Dashboard, Users, Events, Photos, Withdrawals, Settings.

### Admin Dashboard

**File(s):**
- `/Pages/Admin/Index.cshtml`

Backed by `users`, `orders`, `events`, `photos`, `withdrawals`, and potentially `audit_logs`.

#### View Model: `AdminDashboardViewModel`
- `int TotalActiveUsers`           // count(users where is_deleted = false)
- `int TotalRunners`
- `int TotalPhotographers`
- `int TotalAdmins`
- `int TotalPurchases`             // count(orders where status in ('paid','refunded'))
- `int TotalRevenueCents`          // sum(payments.amount_cents where status='paid')
- `int TotalEvents`
- `IEnumerable<EventImageCountDto> EventImageCounts`
  - `Guid EventId`
  - `string EventName`
  - `int PhotoCount`               // count(photos) per event
- `IEnumerable<QueueMetricDto> QueueMetrics` (optional, not directly in DB)
  - `string QueueName`
  - `int PendingJobs`
  - `int FailedJobs`

---

### Admin - Manage Users

**File(s):**
- `/Pages/Admin/Users/Index.cshtml`
- `/Pages/Admin/Users/Edit.cshtml`
- `/Pages/Admin/Users/CreatePhotographer.cshtml`

Backed by `users`, `roles`, `user_roles`.

#### Users List View Model: `AdminUsersListViewModel`
- Filters: `string? Search`, `string? Role`
- `PagedList<UserRowDto> Users`
  - `Guid UserId`                  // users.id
  - `string Email`                 // users.email
  - `string UserName`              // users.user_name
  - `string Role`                  // users.role
  - `bool IsActive`                // !users.is_deleted

#### Edit User View Model: `AdminUserEditViewModel`
- `Guid UserId`
- `string Email`
- `string UserName`
- `string Role`
- `bool IsActive`

#### Create Photographer View Model: `CreatePhotographerViewModel`
- `string Email`
- `string UserName`
- `bool SendInvitationEmail`

---

### Admin - Manage Events

**File(s):**
- `/Pages/Admin/Events/Index.cshtml`
- `/Pages/Admin/Events/Create.cshtml`
- `/Pages/Admin/Events/Edit.cshtml`
- `/Pages/Admin/Events/Details.cshtml`

Backed by `events` and `event_pages`.

#### Event List View Model: `AdminEventsListViewModel`
- Filters: `string? Status` (Upcoming/Active/Archived/Cancelled)
- `PagedList<EventRowDto> Events`
  - `Guid EventId`                 // events.id
  - `string Name`                  // events.name
  - `DateTime? StartDate`          // events.start_date
  - `string Location`
  - `string Status`                // events.status
  - `int PhotoCount`               // count(photos) per event
  - `bool IsPublished`             // event_pages.is_published

#### Event Edit/Create View Model: `AdminEventEditViewModel`
- `Guid? EventId`
- `string Name`
- `DateTime? StartDate`
- `DateTime? EndDate`
- `string Location`
- `string? Description`
- `string Status`
- `Guid? OrganizerUserId`          // events.organizer_user_id
- `bool IsPublished`               // event_pages.is_published
- `string? Slug`                   // event_pages.slug
- `string? Title`                  // event_pages.title
- `string? Subtitle`               // event_pages.subtitle
- `string? HeroImageUrl`           // event_pages.hero_image_url
- `string? ContentHtml`            // event_pages.content_html
- `string? SeoMetaTitle`           // event_pages.seo_meta_title
- `string? SeoMetaDescription`     // event_pages.seo_meta_description

---

### Admin - Photos Moderation

**File(s):**
- `/Pages/Admin/Photos/Index.cshtml`

Backed by `photos`, `events`, `users`, `bibs`, `photo_bibs`.

#### View Model: `AdminPhotosListViewModel`
- Filters: `Guid? EventId`, `Guid? PhotographerId`, `string? ProcessingStatus`, `string? VisibilityStatus`, `string? BibNumber`
- `PagedList<AdminPhotoRowDto> Photos`
  - `Guid PhotoId`                 // photos.id
  - `string ThumbnailUrl`          // photos.thumbnail_url
  - `Guid EventId`
  - `string EventName`
  - `Guid PhotographerId`
  - `string PhotographerName`
  - `string ProcessingStatus`      // photos.processing_status
  - `string VisibilityStatus`      // photos.visibility_status
  - `int FacesDetectedCount`       // photos.faces_detected_count
  - `int BibsDetectedCount`        // photos.bibs_detected_count

---

### Admin - Withdrawals Management

**File(s):**
- `/Pages/Admin/Withdrawals/Index.cshtml`
- `/Pages/Admin/Withdrawals/Details.cshtml`

Backed by `withdrawals`, `users`, and optionally `photographer_earnings`.

#### Withdrawals List View Model: `AdminWithdrawalsListViewModel`
- Filters: `string? Status`, `Guid? PhotographerId`
- `PagedList<WithdrawalRowDto> Withdrawals`
  - `Guid WithdrawalId`            // withdrawals.id
  - `Guid UserId`
  - `string PhotographerName`
  - `int AmountCents`              // withdrawals.amount_cents
  - `string Currency`              // withdrawals.currency
  - `string Status`                // withdrawals.status
  - `DateTime RequestedAt`         // withdrawals.requested_at
  - `DateTime? ProcessedAt`        // withdrawals.processed_at

#### Withdrawal Details View Model: `AdminWithdrawalDetailsViewModel`
- `WithdrawalRowDto Withdrawal`
- `IEnumerable<WithdrawalEventContributionDto> EventBreakdown`  
  (derived from `photographer_earnings` + `order_items` + `events` if implemented)
  - `Guid EventId`
  - `string EventName`
  - `int AmountCents`
  - `string Currency`

---

## Shared Components / Partials (View Models)

Common partials to standardize look & feel:

- `_PhotoCardPartial.cshtml`
  - Model: `PhotoCardDto`
- `_EventCardPartial.cshtml`
  - Model: `EventSummaryDto`
- `_PagerPartial.cshtml`
  - Model: `PaginationModel`

These should be reused across Participant, Photographer, and Admin list pages to keep a consistent UI and match the underlying schema (`events`, `photos`, `orders`, etc.).

