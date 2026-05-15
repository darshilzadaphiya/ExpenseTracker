-- =========================================================================
-- ExpenseTracker - sample data for demo purposes
-- =========================================================================
-- Run this AFTER:
--   1. The schema has been created (either via `dotnet ef database update`
--      or by running schema.sql).
--   2. You have registered a user through the app.
--
-- This script:
--   * picks the first registered user
--   * makes sure they have the 12 default categories (the app does this
--     automatically on first login, so this is usually a no-op)
--   * inserts 20 realistic sample transactions across the current month
-- =========================================================================

USE ExpenseTrackerDb;
GO

DECLARE @UserId nvarchar(450);
SELECT TOP 1 @UserId = [Id] FROM [AspNetUsers] ORDER BY [CreatedAt];

IF @UserId IS NULL
BEGIN
    PRINT 'No registered users found. Register through the app first, then re-run this script.';
    RETURN;
END

PRINT 'Seeding sample data for user: ' + @UserId;

-- -----------------------------------------------------------
-- Insert default categories if missing
-- -----------------------------------------------------------
MERGE INTO [Categories] AS target
USING (VALUES
    ('Food & Dining',     N'🍔', 1),
    ('Transportation',    N'🚗', 1),
    ('Shopping',          N'🛍️', 1),
    ('Bills & Utilities', N'💡', 1),
    ('Entertainment',     N'🎬', 1),
    ('Health',            N'🏥', 1),
    ('Education',         N'📚', 1),
    ('Other Expense',     N'📦', 1),
    ('Salary',            N'💼', 2),
    ('Freelance',         N'💻', 2),
    ('Investment',        N'📈', 2),
    ('Other Income',      N'💰', 2)
) AS source ([Name], [Icon], [Type])
ON target.[UserId] = @UserId AND target.[Name] = source.[Name]
WHEN NOT MATCHED THEN
    INSERT ([Name], [Icon], [Type], [UserId])
    VALUES (source.[Name], source.[Icon], source.[Type], @UserId);

-- -----------------------------------------------------------
-- Insert sample transactions across the current month
-- -----------------------------------------------------------
DECLARE @Today date = CAST(GETDATE() AS date);
DECLARE @MonthStart date = DATEFROMPARTS(YEAR(@Today), MONTH(@Today), 1);

DECLARE @CatSalary int       = (SELECT Id FROM [Categories] WHERE UserId = @UserId AND Name = 'Salary');
DECLARE @CatFreelance int    = (SELECT Id FROM [Categories] WHERE UserId = @UserId AND Name = 'Freelance');
DECLARE @CatFood int         = (SELECT Id FROM [Categories] WHERE UserId = @UserId AND Name = 'Food & Dining');
DECLARE @CatTransport int    = (SELECT Id FROM [Categories] WHERE UserId = @UserId AND Name = 'Transportation');
DECLARE @CatShopping int     = (SELECT Id FROM [Categories] WHERE UserId = @UserId AND Name = 'Shopping');
DECLARE @CatBills int        = (SELECT Id FROM [Categories] WHERE UserId = @UserId AND Name = 'Bills & Utilities');
DECLARE @CatEntertain int    = (SELECT Id FROM [Categories] WHERE UserId = @UserId AND Name = 'Entertainment');
DECLARE @CatHealth int       = (SELECT Id FROM [Categories] WHERE UserId = @UserId AND Name = 'Health');

INSERT INTO [Transactions] ([Amount], [CategoryId], [Note], [Date], [UserId], [CreatedAt]) VALUES
    (50000.00, @CatSalary,    'Monthly salary',          DATEADD(day,  0, @MonthStart), @UserId, SYSUTCDATETIME()),
    ( 8500.00, @CatFreelance, 'Logo design project',     DATEADD(day,  6, @MonthStart), @UserId, SYSUTCDATETIME()),
    (  450.00, @CatFood,      'Groceries - DMart',        DATEADD(day,  1, @MonthStart), @UserId, SYSUTCDATETIME()),
    (  220.00, @CatFood,      'Lunch with team',          DATEADD(day,  2, @MonthStart), @UserId, SYSUTCDATETIME()),
    (  180.00, @CatTransport, 'Uber to airport',          DATEADD(day,  2, @MonthStart), @UserId, SYSUTCDATETIME()),
    ( 2400.00, @CatBills,     'Electricity bill',         DATEADD(day,  3, @MonthStart), @UserId, SYSUTCDATETIME()),
    (  799.00, @CatBills,     'Internet plan',            DATEADD(day,  3, @MonthStart), @UserId, SYSUTCDATETIME()),
    ( 1250.00, @CatShopping,  'New running shoes',        DATEADD(day,  5, @MonthStart), @UserId, SYSUTCDATETIME()),
    (  349.00, @CatEntertain, 'Netflix subscription',     DATEADD(day,  7, @MonthStart), @UserId, SYSUTCDATETIME()),
    (  600.00, @CatEntertain, 'Movie tickets',            DATEADD(day,  8, @MonthStart), @UserId, SYSUTCDATETIME()),
    (  140.00, @CatFood,      'Coffee shop',              DATEADD(day,  9, @MonthStart), @UserId, SYSUTCDATETIME()),
    (  850.00, @CatHealth,    'Pharmacy',                 DATEADD(day, 10, @MonthStart), @UserId, SYSUTCDATETIME()),
    (  320.00, @CatTransport, 'Petrol refill',            DATEADD(day, 11, @MonthStart), @UserId, SYSUTCDATETIME()),
    (  675.00, @CatFood,      'Weekend brunch',           DATEADD(day, 12, @MonthStart), @UserId, SYSUTCDATETIME()),
    ( 4500.00, @CatShopping,  'Headphones',               DATEADD(day, 13, @MonthStart), @UserId, SYSUTCDATETIME()),
    (  280.00, @CatFood,      'Dinner takeaway',          DATEADD(day, 14, @MonthStart), @UserId, SYSUTCDATETIME()),
    (  150.00, @CatTransport, 'Auto fare',                DATEADD(day, 15, @MonthStart), @UserId, SYSUTCDATETIME()),
    (  399.00, @CatEntertain, 'Concert ticket',           DATEADD(day, 16, @MonthStart), @UserId, SYSUTCDATETIME()),
    (  220.00, @CatFood,      'Snacks',                   DATEADD(day, 17, @MonthStart), @UserId, SYSUTCDATETIME()),
    ( 1100.00, @CatHealth,    'Doctor consultation',      DATEADD(day, 18, @MonthStart), @UserId, SYSUTCDATETIME());

PRINT 'Inserted sample transactions. Refresh the dashboard to see them.';
GO
