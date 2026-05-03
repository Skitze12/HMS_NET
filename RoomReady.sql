-- ==========================================
-- 1. CLEANUP (The Reset Button)
-- ==========================================
IF OBJECT_ID('Feedback', 'U') IS NOT NULL DROP TABLE Feedback;
IF OBJECT_ID('Payments', 'U') IS NOT NULL DROP TABLE Payments;
IF OBJECT_ID('ServiceOrders', 'U') IS NOT NULL DROP TABLE ServiceOrders;
IF OBJECT_ID('Bookings', 'U') IS NOT NULL DROP TABLE Bookings;
IF OBJECT_ID('Guests', 'U') IS NOT NULL DROP TABLE Guests;
IF OBJECT_ID('RoomAmenities', 'U') IS NOT NULL DROP TABLE RoomAmenities;
IF OBJECT_ID('Rooms', 'U') IS NOT NULL DROP TABLE Rooms;
IF OBJECT_ID('Users', 'U') IS NOT NULL DROP TABLE Users;
IF OBJECT_ID('Services', 'U') IS NOT NULL DROP TABLE Services;
IF OBJECT_ID('Amenities', 'U') IS NOT NULL DROP TABLE Amenities;
IF OBJECT_ID('RoomTypes', 'U') IS NOT NULL DROP TABLE RoomTypes;
IF OBJECT_ID('RoomStatus', 'U') IS NOT NULL DROP TABLE RoomStatus;
IF OBJECT_ID('Roles', 'U') IS NOT NULL DROP TABLE Roles;

-- ==========================================
-- 2. LOOKUP TABLES
-- ==========================================
CREATE TABLE Roles (
    Id INT PRIMARY KEY IDENTITY(1,1), 
    Name NVARCHAR(50) NOT NULL UNIQUE
);

CREATE TABLE RoomStatus (
    Id INT PRIMARY KEY IDENTITY(1,1), 
    StatusName NVARCHAR(50) NOT NULL UNIQUE
);

CREATE TABLE RoomTypes (
    Id INT PRIMARY KEY IDENTITY(1,1), 
    Title NVARCHAR(100) NOT NULL, 
    BasePrice DECIMAL(10,2) NOT NULL CHECK (BasePrice >= 0), 
    Capacity INT NOT NULL CHECK (Capacity > 0)
);

CREATE TABLE Amenities (
    Id INT PRIMARY KEY IDENTITY(1,1), 
    Name NVARCHAR(100) NOT NULL UNIQUE,
    IconClass NVARCHAR(50) -- To store FontAwesome/Bootstrap icons
);

CREATE TABLE Services (
    Id INT PRIMARY KEY IDENTITY(1,1), 
    ServiceName NVARCHAR(100) NOT NULL, 
    Price DECIMAL(10,2) NOT NULL CHECK (Price >= 0)
);

-- ==========================================
-- 3. CORE IDENTITY & INVENTORY
-- ==========================================
CREATE TABLE Users (
    Id INT PRIMARY KEY IDENTITY(1,1), 
    RoleId INT NOT NULL FOREIGN KEY REFERENCES Roles(Id), 
    Email NVARCHAR(255) UNIQUE NOT NULL, 
    PasswordHash NVARCHAR(MAX) NOT NULL,
    CreatedAt DATETIME DEFAULT GETDATE()
);

CREATE TABLE Rooms (
    Id INT PRIMARY KEY IDENTITY(1,1), 
    RoomNum NVARCHAR(20) UNIQUE NOT NULL, 
    TypeId INT NOT NULL FOREIGN KEY REFERENCES RoomTypes(Id), 
    StatusId INT NOT NULL DEFAULT 1 FOREIGN KEY REFERENCES RoomStatus(Id)
);

-- Many-to-Many Bridge
CREATE TABLE RoomAmenities (
    RoomId INT NOT NULL REFERENCES Rooms(Id) ON DELETE CASCADE, 
    AmenityId INT NOT NULL REFERENCES Amenities(Id) ON DELETE CASCADE, 
    PRIMARY KEY (RoomId, AmenityId)
);

-- ==========================================
-- 4. TRANSACTIONS & PROFILES
-- ==========================================
CREATE TABLE Guests (
    Id INT PRIMARY KEY IDENTITY(1,1), 
    UserId INT NOT NULL FOREIGN KEY REFERENCES Users(Id) ON DELETE CASCADE, 
    FullName NVARCHAR(150) NOT NULL, 
    CNIC_Passport NVARCHAR(50) UNIQUE NOT NULL,
    Phone NVARCHAR(20)
);

CREATE TABLE Bookings (
    Id INT PRIMARY KEY IDENTITY(1,1), 
    GuestId INT NOT NULL FOREIGN KEY REFERENCES Guests(Id) ON DELETE CASCADE, 
    RoomId INT NOT NULL FOREIGN KEY REFERENCES Rooms(Id), 
    CheckIn DATE NOT NULL, 
    CheckOut DATE NOT NULL,
    TotalAmount DECIMAL(10,2) DEFAULT 0,
    BookingStatus NVARCHAR(20) DEFAULT 'Pending', -- Pending, Confirmed, Cancelled
    -- LOGIC CHECK: Prevents impossible dates
    CONSTRAINT CHK_CheckOutDate CHECK (CheckOut > CheckIn)
);

-- ==========================================
-- 5. BILLING & FEEDBACK
-- ==========================================
CREATE TABLE ServiceOrders (
    Id INT PRIMARY KEY IDENTITY(1,1), 
    BookingId INT NOT NULL FOREIGN KEY REFERENCES Bookings(Id) ON DELETE CASCADE, 
    ServiceId INT NOT NULL FOREIGN KEY REFERENCES Services(Id), 
    Quantity INT DEFAULT 1 CHECK (Quantity > 0),
    OrderDate DATETIME DEFAULT GETDATE()
);

CREATE TABLE Payments (
    Id INT PRIMARY KEY IDENTITY(1,1), 
    BookingId INT NOT NULL FOREIGN KEY REFERENCES Bookings(Id) ON DELETE CASCADE, 
    Amount DECIMAL(10,2) NOT NULL CHECK (Amount > 0), 
    PaymentMethod NVARCHAR(50) NOT NULL, -- Cash, Card, Online
    PaymentDate DATETIME DEFAULT GETDATE()
);

CREATE TABLE Feedback (
    Id INT PRIMARY KEY IDENTITY(1,1), 
    BookingId INT UNIQUE NOT NULL FOREIGN KEY REFERENCES Bookings(Id) ON DELETE CASCADE, 
    Rating INT NOT NULL CHECK (Rating BETWEEN 1 AND 5), 
    Comments NVARCHAR(1000),
    CreatedAt DATETIME DEFAULT GETDATE()
);