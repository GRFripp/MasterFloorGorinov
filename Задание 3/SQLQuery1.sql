CREATE TABLE Partners
( Partner_ID int Primary key,
partnerName VARCHAR(30) NOT NULL UNIQUE,
legalAdress VARCHAR(50) NOT NULL,
email VARCHAR(30),
phone VARCHAR(12),
rating INT DEFAULT 0,
discount FLOAT DEFAULT 0,
productRealized INT DEFAULT 0
)
CREATE TABLE WORKPOSITIONS(
WorkPositionID INT PRIMARY KEY,
WorkPositionName VARCHAR(30) UNIQUE,
salary DECIMAL DEFAULT 0
)
CREATE TABLE EMPLOYEES(
Employee_ID INT PRIMARY KEY,
fullName VARCHAR(50) UNIQUE,
birthDate DATE,
passportSeries VARCHAR(4),
passportNumber VARCHAR(6),
passportIssueDate DATE,
bankAccount VARCHAR(16),
haveFamily BIT DEFAULT 0,
workPosition VARCHAR(30)
Foreign key (workPosition) references WORKPOSITIONS(WorkPositionName)
)
CREATE TABLE SUPPLIERS(
Supplier_ID INT PRIMARY KEY,
supplierName VARCHAR(30) UNIQUE,
INN VARCHAR(12) UNIQUE
)

CREATE TABLE MATERIALS(
Material_ID INT PRIMARY KEY,
materialType VARCHAR(20),
materialName VARCHAR(30) UNIQUE,
supplierName VARCHAR(30),
amountInPackage INT default 1,
materialDescription VARCHAR(300),
price DECIMAL default 1,
unit VARCHAR(6) default 'רע',
minAmount INT default 1,
amount INT default 0
foreign key (supplierName) references SUPPLIERS(supplierName)
)

CREATE TABLE SUPPLIES(
Supply_ID INT PRIMARY KEY,
supplierName VARCHAR(30),
recieverID INT
foreign key (supplierName) references SUPPLIERS(supplierName),
foreign key (recieverID) references EMPLOYEES(Employee_ID)
)

CREATE TABLE PRODUCTS(
Product_ID INT PRIMARY KEY,
productType VARCHAR(30),
productName VARCHAR(30),
productDescription VARCHAR(300),
minimalPrice DECIMAL,
packageHeight FLOAT,
packageWidth FLOAT,
packageLength FLOAT,
weightNoPackage FLOAT,
weightWithPackage FLOAT,
standart VARCHAR(10),
selfValue DECIMAL,
productionTime TIME,
peopleAmount INT
)
CREATE TABLE REQUESTS(
Request_ID INT PRIMARY KEY,
partner_ID int,
requestDate DATE,
deadline DATE,
requestStatus VARCHAR(10),
managerID INT,
price DECIMAL
foreign key (managerID) references EMPLOYEES(Employee_ID)
)
CREATE TABLE PRODUCTSFORREQUESTS(
Request_ID INT,
Product_ID INT,
productAmount INT,
Primary key (Request_ID, Product_ID),
foreign key (Request_ID) references REQUESTS(Request_ID),
foreign key (Product_ID) references PRODUCTS(Product_ID)
)
CREATE TABLE PRODUCTSMATERIALS(
Product_ID INT,
Material_ID INT,
materialAmount INT,
Primary key (Material_ID, Product_ID),
foreign key (Material_ID) references MATERIALS(Material_ID),
foreign key (Product_ID) references PRODUCTS(Product_ID)
)
CREATE TABLE DELIVEREDMATERIALS(
Material_ID INT,
Supply_ID INT,
materialAmount INT,
Primary key (Material_ID, Supply_ID),
foreign key (Material_ID) references MATERIALS(Material_ID),
foreign key (Supply_ID) references SUPPLIES(Supply_ID)
)
