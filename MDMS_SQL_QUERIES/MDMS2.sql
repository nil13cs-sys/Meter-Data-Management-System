create database mdms2

use mdms2



---------Create Table  ->Users ->Consumers -> Tariff -> (SP) ->TariffList -> TariffSlab

 CREATE TABLE Users (
    UserId NVARCHAR(128) PRIMARY KEY,
	UserName NVARCHAR(128) NOT NULL,
    Password NVARCHAR(255) NOT NULL,
    Role NVARCHAR(20) NOT NULL 
        CHECK (Role IN ('Admin', 'Consumer'))
);



CREATE TABLE Consumers ( 
  ConsumerId BIGINT IDENTITY PRIMARY KEY, 
  Name NVARCHAR(200) NOT NULL, 
  UserID NVARCHAR(128) NOT NULL UNIQUE REFERENCES Users(UserId) ON DELETE CASCADE,
  Address NVARCHAR(500) NOT NULL, 
  Phone NVARCHAR(30) NULL UNIQUE, 
  Email NVARCHAR(200) NULL UNIQUE,  
  Status VARCHAR(20) NOT NULL DEFAULT 'Active' CHECK (Status IN ('Active','Inactive')), 
  CreatedAt DATE NOT NULL , 
  CreatedBy NVARCHAR(100) NOT NULL DEFAULT 'system', 
  UpdatedAt DATE NOT NULL, 
  UpdatedBy NVARCHAR(100) NULL DEFAULT 'Admin' 
);





CREATE TABLE Tariff ( 
  TariffId INT IDENTITY(1,1) PRIMARY KEY,
  Name NVARCHAR(100) NOT NULL UNIQUE
  );



CREATE TABLE TariffList ( 
  TariffListId INT IDENTITY(1,1) PRIMARY KEY, 
  TariffType INT REFERENCES Tariff(TariffId) ON DELETE CASCADE,
  Name NVARCHAR(100) NOT NULL, 
  EffectiveFrom DATE NOT NULL, 
  EffectiveTo DATE NOT NULL, 
  BaseRate DECIMAL(18,4) NOT NULL, 
  TaxRate DECIMAL(18,4) NOT NULL DEFAULT 0,
  CONSTRAINT CHK_EffectiveDates CHECK (EffectiveTo > EffectiveFrom),
  CONSTRAINT CHK_BaseRate CHECK (BaseRate >= 0),
  CONSTRAINT CHK_TaxRate CHECK (TaxRate >= 0 AND TaxRate <= 1),
  CONSTRAINT CHK_NoOverlappingTariffDates 
  CHECK (dbo.CheckTariffOverlap(Name, EffectiveFrom, EffectiveTo, TariffListId) = 0)
);



CREATE TABLE TariffSlab ( 
  TariffSlabId   INT IDENTITY PRIMARY KEY, 
  TariffId       INT NOT NULL REFERENCES Tariff(TariffId) ON DELETE CASCADE, 
  FromKwh        DECIMAL(18,6) NOT NULL, 
  ToKwh          DECIMAL(18,6) NOT NULL, 
  RatePerKwh     DECIMAL(18,6) NOT NULL, 
  CONSTRAINT CK_TariffSlab_Range CHECK (FromKwh >= 0 AND ToKwh > FromKwh),
  CONSTRAINT CK_TariffSlab_Rate CHECK (RatePerKwh >= 0),
  CONSTRAINT UQ_TariffSlab_Ranges UNIQUE (TariffId, FromKwh, ToKwh)
);


drop table SmartMeters
select * from SmartMeters

CREATE TABLE SmartMeters ( 
  MeterSerialNo NVARCHAR(50) NOT NULL PRIMARY KEY, 
  IpAddress NVARCHAR(45) NOT NULL UNIQUE, 
  ICCID NVARCHAR(30) NOT NULL UNIQUE, 
  IMSI NVARCHAR(30) NOT NULL UNIQUE,
  DTR NVARCHAR(50) NOT NULL REFERENCES DTR (DTR),
  Manufacturer NVARCHAR(100) NOT NULL, 
  Firmware NVARCHAR(50) NULL, 
  Category NVARCHAR(50) NOT NULL, 
  TariffId INT REFERENCES Tariff(TariffId),
  InstallDate DATE NOT NULL, 
  Status VARCHAR(20) NOT NULL DEFAULT 'Active' 
           CHECK (Status IN ('Active','Inactive','Decommissioned')), 
  ConsumerId BIGINT NULL REFERENCES Consumers(ConsumerId) ON DELETE CASCADE
);



CREATE TABLE Zone(
Zone NVARCHAR(50) PRIMARY KEY
);

CREATE TABLE Substation(
Substation NVARCHAR(50) PRIMARY KEY,
Zone NVARCHAR(50) REFERENCES Zone(Zone) ON DELETE CASCADE
);

CREATE TABLE Feeder(
Feeder NVARCHAR(50) PRIMARY KEY,
Substation NVARCHAR(50) REFERENCES Substation(Substation) ON DELETE CASCADE
);

CREATE TABLE DTR(
DTR NVARCHAR(50) PRIMARY KEY,
Feeder NVARCHAR(50) REFERENCES Feeder(Feeder) ON DELETE CASCADE
);

CREATE TABLE OrgUnit ( 
  OrgUnitId INT IDENTITY PRIMARY KEY, 
   MeterSerialNo NVARCHAR(50) NOT NULL UNIQUE REFERENCES SmartMeters(MeterSerialNo) ON DELETE CASCADE,
   DTR NVARCHAR (50) NOT NULL,
   Feeder NVARCHAR(50) NOT NULL,
   Substation NVARCHAR (50) NOT NULL,
   Zone NVARCHAR(50) NOT NULL
); 



CREATE TABLE ConsumerMeterData (
    SerialNo INT PRIMARY KEY,
    MeterSerialNo NVARCHAR(50) NOT NULL REFERENCES SmartMeters(MeterSerialNo) ON DELETE CASCADE,
	ConsumerId BIGINT not null REFERENCES Consumers(ConsumerId),
    Reading INT NOT NULL,
    DateOfReading DATE NOT NULL
);
---SerialNo, MeterSerialNo, ConsumerId, Reading, DateOfReading
select * from ConsumerMeterData;

select * from TariffList

CREATE TABLE Billing (
    BillNo BIGINT PRIMARY KEY IDENTITY(1,1),
    MeterSerialNo NVARCHAR(50) NOT NULL REFERENCES SmartMeters(MeterSerialNo) ON DELETE CASCADE,
	ConsumerId BIGINT not null REFERENCES Consumers(ConsumerId),
    BillingMonth CHAR(7) NOT NULL, -- Format YYYY-MM
    TotalReading INT NOT NULL,
    TypeOfMeter NVARCHAR(100) NOT NULL,
    BaseRate MONEY NOT NULL,
    TariffRate MONEY NOT NULL, -- The *effective* rate based on total usage falling into slabs
    TotalBill MONEY NOT NULL,
    Status VARCHAR(20) NOT NULL CHECK (Status IN ('Pending', 'Paid')) DEFAULT 'Pending'
);

ALTER TABLE Billing 
ADD PaidDate DATE NULL;



select * from Billing

CREATE TABLE Request (
    RequestId INT PRIMARY KEY Identity(1,1),
	ConsumerId BIGINT not null REFERENCES Consumers(ConsumerId) ON DELETE CASCADE,
	Name NVARCHAR(200) NOT NULL,
	UserID NVARCHAR(128) NOT NULL REFERENCES Users(UserId),
    Address NVARCHAR(500) NOT NULL,
	Status NVARCHAR(20) NOT NULL,
	Category NVARCHAR(50) NOT NULL,
	Zone NVARCHAR(50) NOT NULL REFERENCES Zone(Zone)
);


create table wallet(
	id int primary key identity(1,1),
	UserID NVARCHAR(128) NOT NULL UNIQUE REFERENCES Users(UserId) ON DELETE CASCADE,
	wallet money NOT NULL
);




-------------STORED PROCEDURE
---DATE OVERLAP TARIFF	
CREATE FUNCTION dbo.CheckTariffOverlap(
    @Name NVARCHAR(100),
    @EffectiveFrom DATE,
    @EffectiveTo DATE,
    @TariffListId INT
)
RETURNS INT
AS
BEGIN
    DECLARE @OverlapCount INT;
    
    SELECT @OverlapCount = COUNT(*)
    FROM TariffList
    WHERE Name = @Name
      AND TariffListId != @TariffListId  -- Exclude current record being checked
      AND EffectiveFrom <= @EffectiveTo
      AND EffectiveTo >= @EffectiveFrom;
    
    RETURN @OverlapCount;
END;





-----------------INSERT
INSERT INTO Users (UserId, UserName, Password, Role) VALUES
('amit03', 'Amit Patel', '5678', 'Consumer'),
('anjali06', 'Anjali Gupta', '5678', 'Consumer'),
('arun09', 'Arun Malhotra', '5678', 'Consumer'),
('meera08', 'Meera Iyer', '5678', 'Consumer'),
('nabi21', 'Nabivullah Syed', '1234', 'Admin'),
('nil13', 'Nilanjan Chakraborty', '1234', 'Admin'),
('pooja10', 'Pooja Desai', '5678', 'Consumer'),
('priya02', 'Priya Sharma', '5678', 'Consumer'),
('raj01', 'Rajesh Kumar', '5678', 'Consumer'),
('sanjay07', 'Sanjay Reddy', '5678', 'Consumer'),
('sneha04', 'Sneha Singh', '5678', 'Consumer'),
('vikram05', 'Vikram Joshi', '5678', 'Consumer');


select * from Users



INSERT INTO Consumers (Name, UserID, Address, Phone, Email, Status, CreatedAt, CreatedBy, UpdatedAt, UpdatedBy) VALUES
('Rajesh Kumar', 'raj01', 'No. 45, MG Road, Bangalore - 560001', '9876543210', 'rajesh.kumar@email.com', 'Active', '2024-01-15', 'system', '2025-11-14', 'Admin'),
('Priya Sharma', 'priya02', 'House No. 23, Connaught Place, Delhi - 110001', '9876543211', 'priya.sharma@email.com', 'Active', '2024-01-16', 'system', '2024-01-16', 'Admin'),
('Amit Patel', 'amit03', 'Flat 302, Park Street, Kolkata - 700016', '9876543212', 'amit.patel@email.com', 'Active', '2024-01-17', 'system', '2024-01-17', 'Admin'),
('Sneha Singh', 'sneha04', 'No. 78, Koramangala, Bangalore - 560034', '9876543213', 'sneha.singh@email.com', 'Active', '2024-01-18', 'system', '2024-01-18', 'Admin'),
('Vikram Joshi', 'vikram05', 'Plot No. 12, Saket, Delhi - 110017', '9876543214', 'vikram.joshi@email.com', 'Active', '2024-01-19', 'system', '2024-01-19', 'Admin'),
('Anjali Gupta', 'anjali06', 'Sector V, Salt Lake, Kolkata - 700091', '9876543215', 'anjali.gupta@email.com', 'Active', '2024-01-20', 'system', '2024-01-20', 'Admin'),
('Sanjay Reddy', 'sanjay07', 'No. 56, Whitefield, Bangalore - 560066', '9876543216', 'sanjay.reddy@email.com', 'Active', '2024-01-21', 'system', '2024-01-21', 'Admin'),
('Meera Iyer', 'meera08', 'House No. 34, Chanakyapuri, Delhi - 110021', '9876543217', 'meera.iyer@email.com', 'Active', '2024-01-22', 'system', '2024-01-22', 'Admin'),
('Arun Malhotra', 'arun09', 'Flat 105, Ballygunge, Kolkata - 700019', '9876543218', 'arun.malhotra@email.com', 'Active', '2024-01-23', 'system', '2024-01-23', 'Admin'),
('Pooja Desai', 'pooja10', 'No. 89, Indiranagar, Bangalore - 560038', '9876543219', 'pooja.desai@email.com', 'Active', '2024-01-24', 'system', '2024-01-24', 'Admin');




INSERT INTO Tariff (Name) VALUES
('Residential'),
('Industrial'),
('Agricultural');





INSERT INTO TariffList (TariffType, Name, EffectiveFrom, EffectiveTo, BaseRate, TaxRate) VALUES
(1, 'Residential', '2025-01-01', '2025-03-31', 5.7500, 0.0800),
(2, 'Industrial', '2025-01-01', '2025-03-31', 8.2500, 0.1200),
(3, 'Agricultural', '2025-01-01', '2025-03-31', 3.5000, 0.0500),
(1, 'Residential', '2025-04-01', '2025-08-31', 6.0000, 0.0800),
(2, 'Industrial', '2025-04-01', '2025-08-31', 8.5000, 0.1200),
(3, 'Agricultural', '2025-04-01', '2025-08-31', 3.7500, 0.0500);




INSERT INTO TariffSlab (TariffId, FromKwh, ToKwh, RatePerKwh) VALUES
(1, 0.00, 100.00, 4.50),
(1, 100.00, 300.00, 5.75),
(1, 300.00, 500.00, 7.25),
(1, 500.00, 999999.00, 8.50),
(2, 0.00, 500.00, 7.50),
(2, 500.00, 2000.00, 8.25),
(2, 2000.00, 5000.00, 9.00),
(2, 5000.00, 999999.00, 10.25),
(3, 0.00, 1000.00, 3.25),
(3, 1000.00, 5000.00, 3.50),
(3, 5000.00, 999999.00, 4.00);



INSERT INTO Zone (Zone) VALUES
('Bengaluru'),
('Delhi'),
('Kolkata');




INSERT INTO Substation (Substation, Zone) VALUES
-- Bengaluru Substations
('Whitefield', 'Bengaluru'),
('Electronic City', 'Bengaluru'),
('MG Road', 'Bengaluru'),
('Koramangala', 'Bengaluru'),
('Indiranagar', 'Bengaluru'),

-- Delhi Substations
('Connaught Place', 'Delhi'),
('Saket', 'Delhi'),
('Chanakyapuri', 'Delhi'),
('Rohini', 'Delhi'),
('Dwarka', 'Delhi'),

-- Kolkata Substations
('Park Street', 'Kolkata'),
('Salt Lake', 'Kolkata'),
('Ballygunge', 'Kolkata'),
('Howrah', 'Kolkata'),
('New Town', 'Kolkata');





INSERT INTO Feeder (Feeder, Substation) VALUES
-- Whitefield Feeders
('Whitefield Feeder 1', 'Whitefield'),
('Whitefield Feeder 2', 'Whitefield'),
('Whitefield Feeder 3', 'Whitefield'),

-- Electronic City Feeders
('Electronic City Feeder 1', 'Electronic City'),
('Electronic City Feeder 2', 'Electronic City'),

-- MG Road Feeders
('MG Road Feeder 1', 'MG Road'),
('MG Road Feeder 2', 'MG Road'),

-- Koramangala Feeders
('Koramangala Feeder 1', 'Koramangala'),
('Koramangala Feeder 2', 'Koramangala'),

-- Indiranagar Feeders
('Indiranagar Feeder 1', 'Indiranagar'),
('Indiranagar Feeder 2', 'Indiranagar'),

-- Connaught Place Feeders
('Connaught Place Feeder 1', 'Connaught Place'),
('Connaught Place Feeder 2', 'Connaught Place'),

-- Saket Feeders
('Saket Feeder 1', 'Saket'),
('Saket Feeder 2', 'Saket'),

-- Chanakyapuri Feeders
('Chanakyapuri Feeder 1', 'Chanakyapuri'),
('Chanakyapuri Feeder 2', 'Chanakyapuri'),

-- Rohini Feeders
('Rohini Feeder 1', 'Rohini'),
('Rohini Feeder 2', 'Rohini'),

-- Dwarka Feeders
('Dwarka Feeder 1', 'Dwarka'),
('Dwarka Feeder 2', 'Dwarka'),

-- Park Street Feeders
('Park Street Feeder 1', 'Park Street'),
('Park Street Feeder 2', 'Park Street'),

-- Salt Lake Feeders
('Salt Lake Feeder 1', 'Salt Lake'),
('Salt Lake Feeder 2', 'Salt Lake'),

-- Ballygunge Feeders
('Ballygunge Feeder 1', 'Ballygunge'),
('Ballygunge Feeder 2', 'Ballygunge'),

-- Howrah Feeders
('Howrah Feeder 1', 'Howrah'),
('Howrah Feeder 2', 'Howrah'),

-- New Town Feeders
('New Town Feeder 1', 'New Town'),
('New Town Feeder 2', 'New Town');




INSERT INTO DTR (DTR, Feeder) VALUES
-- Whitefield DTRs
('WFD-DTR-001', 'Whitefield Feeder 1'),
('WFD-DTR-002', 'Whitefield Feeder 1'),
('WFD-DTR-003', 'Whitefield Feeder 2'),
('WFD-DTR-004', 'Whitefield Feeder 3'),

-- Electronic City DTRs
('ECD-DTR-001', 'Electronic City Feeder 1'),
('ECD-DTR-002', 'Electronic City Feeder 2'),

-- MG Road DTRs
('MGD-DTR-001', 'MG Road Feeder 1'),
('MGD-DTR-002', 'MG Road Feeder 2'),

-- Koramangala DTRs
('KGD-DTR-001', 'Koramangala Feeder 1'),
('KGD-DTR-002', 'Koramangala Feeder 2'),

-- Indiranagar DTRs
('IGD-DTR-001', 'Indiranagar Feeder 1'),
('IGD-DTR-002', 'Indiranagar Feeder 2'),

-- Connaught Place DTRs
('CPD-DTR-001', 'Connaught Place Feeder 1'),
('CPD-DTR-002', 'Connaught Place Feeder 2'),

-- Saket DTRs
('SKD-DTR-001', 'Saket Feeder 1'),
('SKD-DTR-002', 'Saket Feeder 2'),

-- Chanakyapuri DTRs
('CKD-DTR-001', 'Chanakyapuri Feeder 1'),
('CKD-DTR-002', 'Chanakyapuri Feeder 2'),

-- Rohini DTRs
('RHD-DTR-001', 'Rohini Feeder 1'),
('RHD-DTR-002', 'Rohini Feeder 2'),

-- Dwarka DTRs
('DWD-DTR-001', 'Dwarka Feeder 1'),
('DWD-DTR-002', 'Dwarka Feeder 2'),

-- Park Street DTRs
('PSD-DTR-001', 'Park Street Feeder 1'),
('PSD-DTR-002', 'Park Street Feeder 2'),

-- Salt Lake DTRs
('SLD-DTR-001', 'Salt Lake Feeder 1'),
('SLD-DTR-002', 'Salt Lake Feeder 2'),

-- Ballygunge DTRs
('BGD-DTR-001', 'Ballygunge Feeder 1'),
('BGD-DTR-002', 'Ballygunge Feeder 2'),

-- Howrah DTRs
('HWD-DTR-001', 'Howrah Feeder 1'),
('HWD-DTR-002', 'Howrah Feeder 2'),

-- New Town DTRs
('NTD-DTR-001', 'New Town Feeder 1'),
('NTD-DTR-002', 'New Town Feeder 2');




INSERT INTO SmartMeters (MeterSerialNo, IpAddress, ICCID, IMSI, DTR, Manufacturer, Firmware, Category, TariffId, InstallDate, Status, ConsumerId) VALUES
-- Rajesh Kumar (ConsumerId: 1) - Multiple meters
('MTRB1001', '192.168.1.101', '894411001', '404011001', 'MGD-DTR-001', 'Esyasoft', '2.1.5', 'Residential', 1, '2024-01-20', 'Active', 1),
('MTRB1002', '192.168.1.102', '894411002', '404011002', 'MGD-DTR-002', 'Esyasoft', '2.1.5', 'Industrial', 2, '2024-02-01', 'Active', 1),

-- Priya Sharma (ConsumerId: 2) - Multiple meters
('MTRD1001', '192.168.2.101', '894411003', '404011003', 'CPD-DTR-001', 'Esyasoft', '2.1.5', 'Residential', 1, '2024-01-24', 'Active', 2),
('MTRD1002', '192.168.2.102', '894411004', '404011004', 'CPD-DTR-002', 'Esyasoft', '2.1.5', 'Agricultural', 3, '2024-02-05', 'Active', 2),

-- Amit Patel (ConsumerId: 3) - Multiple meters
('MTRK1001', '192.168.3.101', '894411005', '404011005', 'PSD-DTR-001', 'Esyasoft', '2.1.5', 'Residential', 1, '2024-01-27', 'Active', 3),
('MTRK1002', '192.168.3.102', '894411006', '404011006', 'PSD-DTR-002', 'Esyasoft', '2.1.5', 'Industrial', 2, '2024-02-03', 'Active', 3),

-- Sneha Singh (ConsumerId: 4) - Multiple meters
('MTRB1003', '192.168.1.103', '894411007', '404011007', 'KGD-DTR-001', 'Esyasoft', '2.1.5', 'Residential', 1, '2024-01-21', 'Active', 4),
('MTRB1004', '192.168.1.104', '894411008', '404011008', 'KGD-DTR-002', 'Esyasoft', '2.1.5', 'Agricultural', 3, '2024-02-04', 'Active', 4),

-- Vikram Joshi (ConsumerId: 5) - Multiple meters
('MTRD1003', '192.168.2.103', '894411009', '404011009', 'SKD-DTR-001', 'Esyasoft', '2.1.5', 'Residential', 1, '2024-01-25', 'Active', 5),
('MTRD1004', '192.168.2.104', '894411010', '404011010', 'SKD-DTR-002', 'Esyasoft', '2.1.5', 'Industrial', 2, '2024-02-02', 'Active', 5),

-- Anjali Gupta (ConsumerId: 6) - Multiple meters
('MTRK1003', '192.168.3.103', '894411011', '404011011', 'SLD-DTR-001', 'Esyasoft', '2.1.5', 'Residential', 1, '2024-01-28', 'Active', 6),
('MTRK1004', '192.168.3.104', '894411012', '404011012', 'SLD-DTR-002', 'Esyasoft', '2.1.5', 'Agricultural', 3, '2024-02-06', 'Active', 6),

-- Sanjay Reddy (ConsumerId: 7) - Multiple meters
('MTRB1005', '192.168.1.105', '894411013', '404011013', 'WFD-DTR-001', 'Esyasoft', '2.1.5', 'Residential', 1, '2024-01-22', 'Active', 7),
('MTRB1006', '192.168.1.106', '894411014', '404011014', 'WFD-DTR-002', 'Esyasoft', '2.1.5', 'Industrial', 2, '2024-02-01', 'Active', 7),

-- Meera Iyer (ConsumerId: 8) - Multiple meters
('MTRD1005', '192.168.2.105', '894411015', '404011015', 'CKD-DTR-001', 'Esyasoft', '2.1.5', 'Residential', 1, '2024-01-26', 'Active', 8),
('MTRD1006', '192.168.2.106', '894411016', '404011016', 'CKD-DTR-002', 'Esyasoft', '2.1.5', 'Agricultural', 3, '2024-02-05', 'Active', 8),

-- Arun Malhotra (ConsumerId: 9) - Multiple meters
('MTRK1005', '192.168.3.105', '894411017', '404011017', 'BGD-DTR-001', 'Esyasoft', '2.1.5', 'Residential', 1, '2024-01-29', 'Active', 9),
('MTRK1006', '192.168.3.106', '894411018', '404011018', 'BGD-DTR-002', 'Esyasoft', '2.1.5', 'Industrial', 2, '2024-02-03', 'Active', 9),

-- Pooja Desai (ConsumerId: 10) - Multiple meters
('MTRB1007', '192.168.1.107', '894411019', '404011019', 'IGD-DTR-001', 'Esyasoft', '2.1.5', 'Residential', 1, '2024-01-23', 'Active', 10),
('MTRB1008', '192.168.1.108', '894411020', '404011020', 'IGD-DTR-002', 'Esyasoft', '2.1.5', 'Agricultural', 3, '2024-02-04', 'Active', 10);





INSERT INTO OrgUnit (MeterSerialNo, DTR, Feeder, Substation, Zone) VALUES
-- Bengaluru Meters
('MTRB1001', 'MGD-DTR-001', 'MG Road Feeder 1', 'MG Road', 'Bengaluru'),
('MTRB1002', 'MGD-DTR-002', 'MG Road Feeder 2', 'MG Road', 'Bengaluru'),
('MTRB1003', 'KGD-DTR-001', 'Koramangala Feeder 1', 'Koramangala', 'Bengaluru'),
('MTRB1004', 'KGD-DTR-002', 'Koramangala Feeder 2', 'Koramangala', 'Bengaluru'),
('MTRB1005', 'WFD-DTR-001', 'Whitefield Feeder 1', 'Whitefield', 'Bengaluru'),
('MTRB1006', 'WFD-DTR-002', 'Whitefield Feeder 2', 'Whitefield', 'Bengaluru'),
('MTRB1007', 'IGD-DTR-001', 'Indiranagar Feeder 1', 'Indiranagar', 'Bengaluru'),
('MTRB1008', 'IGD-DTR-002', 'Indiranagar Feeder 2', 'Indiranagar', 'Bengaluru'),

-- Delhi Meters
('MTRD1001', 'CPD-DTR-001', 'Connaught Place Feeder 1', 'Connaught Place', 'Delhi'),
('MTRD1002', 'CPD-DTR-002', 'Connaught Place Feeder 2', 'Connaught Place', 'Delhi'),
('MTRD1003', 'SKD-DTR-001', 'Saket Feeder 1', 'Saket', 'Delhi'),
('MTRD1004', 'SKD-DTR-002', 'Saket Feeder 2', 'Saket', 'Delhi'),
('MTRD1005', 'CKD-DTR-001', 'Chanakyapuri Feeder 1', 'Chanakyapuri', 'Delhi'),
('MTRD1006', 'CKD-DTR-002', 'Chanakyapuri Feeder 2', 'Chanakyapuri', 'Delhi'),

-- Kolkata Meters
('MTRK1001', 'PSD-DTR-001', 'Park Street Feeder 1', 'Park Street', 'Kolkata'),
('MTRK1002', 'PSD-DTR-002', 'Park Street Feeder 2', 'Park Street', 'Kolkata'),
('MTRK1003', 'SLD-DTR-001', 'Salt Lake Feeder 1', 'Salt Lake', 'Kolkata'),
('MTRK1004', 'SLD-DTR-002', 'Salt Lake Feeder 2', 'Salt Lake', 'Kolkata'),
('MTRK1005', 'BGD-DTR-001', 'Ballygunge Feeder 1', 'Ballygunge', 'Kolkata'),
('MTRK1006', 'BGD-DTR-002', 'Ballygunge Feeder 2', 'Ballygunge', 'Kolkata');



-----command to insert data into ConsumerMeterData

truncate table ConsumerMeterData

--code to populate ConsumerMeterData

-- DECLARE variables for the date range
DECLARE @StartDate DATE = '2025-01-01';
DECLARE @EndDate DATE = '2025-03-31'; -- Approximately 3 months later

-- Use a Recursive CTE to generate all dates in the range
WITH DateSequence (DateOfReading) AS
(
    SELECT @StartDate AS DateOfReading
    UNION ALL
    SELECT DATEADD(DAY, 1, DateOfReading)
    FROM DateSequence
    WHERE DateOfReading < @EndDate
),
-- CTE to link meters to their category and assign a *reduced* random range
MeterUsageRanges AS (
    SELECT
        SM.MeterSerialNo,
        SM.ConsumerId,
        SM.Category,
        -- Define the minimum usage based on category (Reduced daily rates)
        CASE
            WHEN SM.Category = 'Residential' THEN 10
            --WHEN SM.Category = 'Agricultural' THEN 10
            --WHEN SM.Category = 'Industrial' THEN 15
            ELSE 10
        END AS MinUsage,
        -- Define the maximum usage based on category (Reduced daily rates)
        CASE
            WHEN SM.Category = 'Residential' THEN 25
            --WHEN SM.Category = 'Agricultural' THEN 25
            --WHEN SM.Category = 'Industrial' THEN 40
            ELSE 25
        END AS MaxUsage
    FROM
        SmartMeters SM
    WHERE
        SM.Status = 'Active'
)
-- Insert the generated data into the ConsumerMeterData table
INSERT INTO ConsumerMeterData (SerialNo, MeterSerialNo, ConsumerId, Reading, DateOfReading)
SELECT
    ROW_NUMBER() OVER (ORDER BY DS.DateOfReading, MUR.MeterSerialNo) + (SELECT COALESCE(MAX(SerialNo), 0) FROM ConsumerMeterData) AS SerialNo,
    MUR.MeterSerialNo,
    MUR.ConsumerId,
    -- Generate semi-random integer reading within the new, smaller daily ranges
    (ABS(CHECKSUM(NEWID())) % (MUR.MaxUsage - MUR.MinUsage + 1)) + MUR.MinUsage AS Reading,
    DS.DateOfReading
FROM
    DateSequence DS
CROSS JOIN
    MeterUsageRanges MUR
OPTION (MAXRECURSION 0);





select * from ConsumerMeterData

SELECT * FROM ConsumerMeterData 
WHERE DateOfReading = '2025-12-01' 
  AND MeterSerialNo = 'MTRB1001';


select * from SmartMeters

----------------------------------------------------------------

-----------------------------------------------------------------------------
CREATE PROCEDURE GenerateMonthlyBills (@TargetMonth CHAR(7)) -- e.g., '2025-01'
AS
BEGIN
    SET NOCOUNT ON;

    BEGIN TRY
        BEGIN TRANSACTION;

        -- Validate input parameter format
        IF @TargetMonth IS NULL OR LEN(@TargetMonth) != 7 OR @TargetMonth NOT LIKE '____-__'
        BEGIN
            RAISERROR('Invalid TargetMonth format. Use YYYY-MM format.', 16, 1);
            RETURN;
        END

        -- A temporary table to hold aggregated monthly data and intermediate results
        IF OBJECT_ID('tempdb..#MonthlyUsageSummary') IS NOT NULL 
            DROP TABLE #MonthlyUsageSummary;

        SELECT
            CMD.MeterSerialNo,
            SM.ConsumerId,
            SUM(CMD.Reading) AS TotalKWh,  -- This correctly sums ALL daily readings for the month
            SM.TariffId,  -- Get TariffId from SmartMeters, not Consumers
            T.Name AS TypeOfMeter,
            TL.BaseRate,
            TL.TaxRate,
            @TargetMonth AS BillingMonth
        INTO #MonthlyUsageSummary
        FROM
            ConsumerMeterData CMD
        JOIN SmartMeters SM ON CMD.MeterSerialNo = SM.MeterSerialNo
        JOIN Consumers C ON SM.ConsumerId = C.ConsumerId
        JOIN Tariff T ON SM.TariffId = T.TariffId  -- Join on SmartMeters.TariffId
        JOIN TariffList TL ON T.TariffId = TL.TariffType  -- Get BaseRate and TaxRate from TariffList
        WHERE
            FORMAT(CMD.DateOfReading, 'yyyy-MM') = @TargetMonth
            AND SM.Status = 'Active'
            AND C.Status = 'Active'
            AND @TargetMonth BETWEEN 
                CONVERT(CHAR(7), TL.EffectiveFrom, 120) AND 
                CONVERT(CHAR(7), TL.EffectiveTo, 120)
        GROUP BY
            CMD.MeterSerialNo, SM.ConsumerId, SM.TariffId, T.Name, TL.BaseRate, TL.TaxRate;

        -- Check if we have data for the target month
        IF NOT EXISTS (SELECT 1 FROM #MonthlyUsageSummary)
        BEGIN
            PRINT 'No valid meter data found for month: ' + @TargetMonth;
            RETURN;
        END

        -- Debug: Show what we're summing
        PRINT 'Monthly consumption totals:';
        SELECT MeterSerialNo, TotalKWh, TypeOfMeter 
        FROM #MonthlyUsageSummary 
        ORDER BY MeterSerialNo;

        -- Insert the final calculated bills into the main Billing table
        INSERT INTO Billing (
            MeterSerialNo, 
            ConsumerId,
            BillingMonth, 
            TotalReading, 
            TypeOfMeter, 
            BaseRate, 
            TariffRate, 
            TotalBill, 
            Status
        )
        SELECT 
            MUS.MeterSerialNo,
            MUS.ConsumerId,
            MUS.BillingMonth,
            MUS.TotalKWh AS TotalReading,
            MUS.TypeOfMeter,
            MUS.BaseRate,
            TS.RatePerKwh AS TariffRate,
            -- Calculate TotalBill using the correct formula: 
            -- ((TotalKWh * BaseRate) + (TotalKWh * TariffRate)) * (1 + TaxRate)
            ((MUS.TotalKWh * MUS.BaseRate) + 
             (MUS.TotalKWh * TS.RatePerKwh)) * (1 + MUS.TaxRate) AS TotalBill,
            'Pending' AS Status
        FROM 
            #MonthlyUsageSummary MUS
        JOIN 
            TariffSlab TS ON MUS.TariffId = TS.TariffId
        WHERE 
            -- Find the correct slab based on total monthly consumption
            MUS.TotalKWh >= TS.FromKwh 
            AND MUS.TotalKWh <= TS.ToKwh
            -- Ensure we don't insert duplicate bills
            AND NOT EXISTS (
                SELECT 1 
                FROM Billing B
                WHERE B.MeterSerialNo = MUS.MeterSerialNo
                AND B.BillingMonth = MUS.BillingMonth
            );

        -- Check for meters that didn't match any tariff slab
        DECLARE @UnmatchedMeters INT;
        SELECT @UnmatchedMeters = COUNT(*)
        FROM #MonthlyUsageSummary MUS
        WHERE NOT EXISTS (
            SELECT 1 FROM TariffSlab TS 
            WHERE TS.TariffId = MUS.TariffId 
            AND MUS.TotalKWh >= TS.FromKwh 
            AND MUS.TotalKWh <= TS.ToKwh
        );

        IF @UnmatchedMeters > 0
        BEGIN
            PRINT 'Warning: ' + CAST(@UnmatchedMeters AS NVARCHAR(10)) + 
                  ' meters consumption did not match any tariff slab for month: ' + @TargetMonth;
        END

        -- Clean up
        IF OBJECT_ID('tempdb..#MonthlyUsageSummary') IS NOT NULL 
            DROP TABLE #MonthlyUsageSummary;

        COMMIT TRANSACTION;

        PRINT 'Bills generated successfully for month: ' + @TargetMonth;
        PRINT 'Total bills generated: ' + CAST(@@ROWCOUNT AS NVARCHAR(10));

    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0
            ROLLBACK TRANSACTION;
        
        DECLARE @ErrorMessage NVARCHAR(4000) = ERROR_MESSAGE();
        DECLARE @ErrorSeverity INT = ERROR_SEVERITY();
        DECLARE @ErrorState INT = ERROR_STATE();
        
        RAISERROR(@ErrorMessage, @ErrorSeverity, @ErrorState);
    END CATCH
END;
GO


drop procedure GenerateMonthlyBills

EXEC GenerateMonthlyBills @TargetMonth = '2025-01';
EXEC GenerateMonthlyBills @TargetMonth = '2025-02';
EXEC GenerateMonthlyBills @TargetMonth = '2025-03';

EXEC GenerateMonthlyBills @TargetMonth = '2025-05';
EXEC GenerateMonthlyBills @TargetMonth = '2025-06';
EXEC GenerateMonthlyBills @TargetMonth = '2025-07';

EXEC GenerateMonthlyBills @TargetMonth = '2025-04';

select * from Billing where BillingMonth = '2025-04';

select * from ConsumerMeterData

truncate table Billing




select * from TariffList

DELETE FROM Tariff WHERE TariffId = 5;




UPDATE Billing
SET Status = 'Pending' 
WHERE ConsumerId = 3;


select * from Billing where ConsumerId = 3;







select * from wallet
truncate table wallet

-- Insert consumer users into wallet table with initial balance of 0
INSERT INTO wallet (UserID, wallet)
VALUES 
('amit03', 0.00),
('anjali06', 0.00),
('arun09', 0.00),
('meera08', 0.00),
('pooja10', 0.00),
('priya02', 0.00),
('raj01', 0.00),
('sanjay07', 0.00),
('sneha04', 0.00),
('vikram05', 0.00);

select * from Users

select * from wallet 


drop table wallet 


--getbyuserID
--updateByUserID



select * from Billing
UPDATE Billing 
SET PaidDate= NULL ;



select * from Wallet


select * from SmartMeter