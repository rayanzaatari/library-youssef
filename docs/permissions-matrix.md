# Authorization and Permissions Matrix

## 1. Application Roles

The application defines three roles:

- **Admin**
- **Librarian**
- **Borrower**

Guest means a user who is not authenticated.

## 2. Permission Matrix

| Module / Page | Action | Admin | Librarian | Borrower | Guest |
|---|---|---|---|---|---|
| Home | View Home | Yes | Yes | Yes | Yes |
| Home | View Privacy | Yes | Yes | Yes | Yes |
| Books | Browse Books (Index) | Yes | Yes | Yes | No |
| Books | View Book Details | Yes | Yes | Yes | Yes |
| Books | Create Book | Yes | Yes | No | No |
| Books | Edit Book | Yes | Yes | No | No |
| Books | Delete Book | Yes | Yes | No | No |
| Books | Adjust Stock | Yes | Yes | No | No |
| Authors | View Authors | Yes | Yes | No | No |
| Authors | Create Author | Yes | Yes | No | No |
| Authors | Edit Author | Yes | Yes | No | No |
| Authors | Delete Author | Yes | Yes | No | No |
| Categories | View Categories | Yes | Yes | No | No |
| Categories | Create Category | Yes | Yes | No | No |
| Categories | Edit Category | Yes | Yes | No | No |
| Categories | Delete Category | Yes | Yes | No | No |
| Loans | View All Loans | Yes | Yes | No | No |
| Loans | Issue Loan | Yes | Yes | No | No |
| Loans | Return Loan | Yes | Yes | No | No |
| Loans | View My Loans | No | No | Yes | No |
| Admin Users | Manage Users | Yes | No | No | No |
| Admin Users | Change User Roles | Yes | No | No | No |
| Account | Login | Yes | Yes | Yes | Yes |
| Account | Register | Yes | Yes | Yes | Yes |
| Culture | Change Language | Yes | Yes | Yes | Yes |

## 3. Authorization Implementation

- Controllers use `[Authorize]` and role-based `[Authorize(Roles = ...)]` attributes.
- `AppRoles` defines the application's role names.
- The Books Details action uses `[AllowAnonymous]`, allowing guests to view book details.
- Borrowers can access only their own loan history through `MyLoans/Index`.
- The Borrower ID is obtained from the authenticated user rather than a user-supplied request parameter.
- Admin Users management is restricted to Admin.
- Authors and Categories management is restricted to Admin and Librarian.
- Loan management actions are restricted to Admin and Librarian.
- The My Loans controller is restricted to Borrower.

## 4. Antiforgery Protection

All 19 POST actions have `[ValidateAntiForgeryToken]` attributes, as verified through code inspection.

The Razor views use the ASP.NET Core MVC Form Tag Helper:

`@addTagHelper *, Microsoft.AspNetCore.Mvc.TagHelpers`

POST forms using the Form Tag Helper automatically generate antiforgery tokens.

The Books Index search form uses GET and does not require an antiforgery token.

**Verification limitation:** The attributes and form configuration were inspected in the source code. Actual POST submissions, including successful and rejected submissions, were not separately tested in the browser.

## 5. Navigation Visibility

| Navigation Link | Admin | Librarian | Borrower |
|---|---|---|---|
| Admin Users | Visible | Hidden | Hidden |
| Books | Visible | Visible | Visible |
| All Loans | Visible | Visible | Hidden |
| Authors | Visible | Visible | Hidden |
| Categories | Visible | Visible | Hidden |
| My Loans | Hidden | Hidden | Visible |

## 6. Verification Status

| Verification | Status |
|---|---|
| Role names checked against AppRoles | Completed |
| Authors authorization corrected | Completed |
| Categories authorization corrected | Completed |
| Loans role restrictions configured | Completed |
| Borrower My Loans page configured | Completed |
| Navigation links organized by role | Completed |
| POST antiforgery attributes inspected | Code inspection completed |
| Razor Form Tag Helper inspected | Code inspection completed |
| Admin browser authorization testing | Partially tested |
| Librarian browser authorization testing | Selected routes tested |
| Borrower browser authorization testing | Selected routes tested |
| Guest browser authorization testing | Selected routes tested |

### Manual Browser Testing Results

The following results reflect the routes actually tested. They do not represent a complete browser test of every permission in the matrix.

**Admin**

- Successfully logged in.
- Accessed User Management.

**Librarian**

- Accessed Books, Authors, Categories, and All Loans.
- Was denied access to Admin Users and My Loans.

**Borrower**

- Accessed Books and My Loans.
- Was denied access to Authors, Categories, All Loans, Admin Users, Create Book, and Adjust Stock.

**Guest**

- Accessed Home, Privacy, and Book Details.
- Was redirected to the login page when attempting to access Books, Admin Users, and All Loans.

### Antiforgery Verification

- The 19 POST actions were inspected for `ValidateAntiForgeryToken` attributes.
- The corresponding Razor forms were inspected for MVC Form Tag Helper antiforgery token support.
- These checks were code inspections, not runtime POST submission tests.
- Actual POST submissions, including successful and rejected submissions, have not been separately tested.

### Testing Limitations

- Individual Edit and Delete operations have not been separately tested in the browser.
- Actual POST submission behavior has not been separately tested.
- Not every role/action combination in the permissions matrix has been verified through browser testing.
- Authorization attributes and navigation visibility were inspected separately from browser testing.

Therefore, the browser results above should be treated as selected manual checks, not complete authorization test coverage.