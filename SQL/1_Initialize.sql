-- MariaDB

DROP TABLE IF EXISTS AuctionWatchlist;
DROP TABLE IF EXISTS AuctionNotification;
DROP TABLE IF EXISTS AutoBid;
DROP TABLE IF EXISTS Bid;
DROP TABLE IF EXISTS Payment;
DROP TABLE IF EXISTS AuctionImage;
DROP TABLE IF EXISTS Auction;
DROP TABLE IF EXISTS AuctionStatus;
DROP TABLE IF EXISTS Category;
DROP TABLE IF EXISTS BarredUser;
DROP TABLE IF EXISTS User;

CREATE TABLE User (
  Id           INT NOT NULL AUTO_INCREMENT,
  Username     VARCHAR(64) NULL,
  PasswordHash VARCHAR(255) NULL,
  FirstName    VARCHAR(64) NOT NULL,
  LastName     VARCHAR(64) NOT NULL,
  Address      VARCHAR(255) NOT NULL,
  Email        VARCHAR(255) NULL,
  SSN          CHAR(12) NULL,
  CreatedAt    DATETIME NOT NULL,
  UpdatedAt    DATETIME NOT NULL,
  RemovedAt    DATETIME NULL,
  PRIMARY KEY (Id),
  CONSTRAINT UQ_User_Username UNIQUE (Username),
  CONSTRAINT UQ_User_Email UNIQUE (Email),
  CONSTRAINT UQ_User_SSN UNIQUE (SSN),
  INDEX IX_User_Username (Username),
  INDEX IX_User_Email (Email)
);

CREATE TABLE BarredUser (
  Id        INT NOT NULL AUTO_INCREMENT,
  UserId    INT NOT NULL,
  Reason    VARCHAR(512) NOT NULL,
  CreatedAt DATETIME NOT NULL,
  RemovedAt DATETIME NULL,
  PRIMARY KEY (Id),
  INDEX IX_BarredUser_UserId_RemovedAt (UserId, RemovedAt),
  CONSTRAINT FK_BarredUser_UserId FOREIGN KEY (UserId) REFERENCES User(Id)
);

CREATE TABLE Category (
  Id       INT NOT NULL AUTO_INCREMENT,
  ParentId INT NULL,
  Name     VARCHAR(32) NOT NULL,
  PRIMARY KEY (Id),
  CONSTRAINT UQ_Category_Name UNIQUE (Name),
  CONSTRAINT FK_Category_ParentId FOREIGN KEY (ParentId) REFERENCES Category(Id)
);

CREATE TABLE AuctionStatus (
  Id   INT NOT NULL AUTO_INCREMENT,
  Name VARCHAR(32) NOT NULL,
  PRIMARY KEY (Id),
  CONSTRAINT UQ_AuctionStatus_Name UNIQUE (Name)
);

CREATE TABLE Auction (
  Id          INT NOT NULL AUTO_INCREMENT,
  SellerId    INT NOT NULL,
  StatusId    INT NOT NULL,
  CategoryId  INT NOT NULL,
  Name        VARCHAR(128) NOT NULL,
  Description VARCHAR(2048) NOT NULL,
  StartBid    DECIMAL(10,2) NOT NULL,
  BuyoutPrice DECIMAL(10,2) NULL,
  StartDate   DATETIME NOT NULL,
  EndDate     DATETIME NOT NULL,
  CreatedAt   DATETIME NOT NULL,
  UpdatedAt   DATETIME NOT NULL,
  PRIMARY KEY (Id),
  CONSTRAINT FK_Auction_SellerId FOREIGN KEY (SellerId) REFERENCES User(Id),
  CONSTRAINT FK_Auction_StatusId FOREIGN KEY (StatusId) REFERENCES AuctionStatus(Id),
  CONSTRAINT FK_Auction_CategoryId FOREIGN KEY (CategoryId) REFERENCES Category(Id)
);

CREATE TABLE AuctionImage (
  Id        INT NOT NULL AUTO_INCREMENT,
  AuctionId INT NOT NULL,
  Url       VARCHAR(512) NOT NULL,
  Priority  INT NOT NULL,
  PRIMARY KEY (Id),
  CONSTRAINT UQ_AuctionImage_AuctionId_Priority UNIQUE (AuctionId, Priority),
  CONSTRAINT FK_AuctionImage_AuctionId FOREIGN KEY (AuctionId) REFERENCES Auction(Id)
);

CREATE TABLE Payment (
  Id        INT NOT NULL AUTO_INCREMENT,
  AuctionId INT NOT NULL,
  UserId    INT NOT NULL,
  Amount    DECIMAL(10,2) NOT NULL,
  CreatedAt DATETIME NOT NULL,
  PRIMARY KEY (Id),
  CONSTRAINT UQ_Payment_AuctionId UNIQUE (AuctionId),
  CONSTRAINT FK_Payment_AuctionId FOREIGN KEY (AuctionId) REFERENCES Auction(Id),
  CONSTRAINT FK_Payment_UserId FOREIGN KEY (UserId) REFERENCES User(Id)
);

CREATE TABLE Bid (
  Id        INT NOT NULL AUTO_INCREMENT,
  AuctionId INT NOT NULL,
  UserId    INT NOT NULL,
  Amount    DECIMAL(10,2) NOT NULL,
  CreatedAt DATETIME NOT NULL,
  PRIMARY KEY (Id),
  CONSTRAINT UQ_Bid_Amount_AuctionId UNIQUE (Amount, AuctionId),
  CONSTRAINT FK_Bid_AuctionId FOREIGN KEY (AuctionId) REFERENCES Auction(Id),
  CONSTRAINT FK_Bid_UserId FOREIGN KEY (UserId) REFERENCES User(Id)
);

CREATE TABLE AutoBid (
  Id        INT NOT NULL AUTO_INCREMENT,
  AuctionId INT NOT NULL,
  UserId    INT NOT NULL,
  MaxAmount DECIMAL(10,2) NOT NULL,
  CreatedAt DATETIME NOT NULL,
  RemovedAt DATETIME NULL,
  PRIMARY KEY (Id),
  CONSTRAINT UQ_AutoBid_AuctionId_UserId UNIQUE (AuctionId, UserId),
  CONSTRAINT FK_AutoBid_AuctionId FOREIGN KEY (AuctionId) REFERENCES Auction(Id),
  CONSTRAINT FK_AutoBid_UserId FOREIGN KEY (UserId) REFERENCES User(Id)
);

CREATE TABLE AuctionNotification (
  Id        INT NOT NULL AUTO_INCREMENT,
  UserId    INT NOT NULL,
  AuctionId INT NOT NULL,
  Message   VARCHAR(512) NOT NULL,
  IsRead    BIT NOT NULL,
  CreatedAt DATETIME NOT NULL,
  PRIMARY KEY (Id),
  CONSTRAINT FK_AuctionNotification_UserId FOREIGN KEY (UserId) REFERENCES User(Id),
  CONSTRAINT FK_AuctionNotification_AuctionId FOREIGN KEY (AuctionId) REFERENCES Auction(Id)
);

CREATE TABLE AuctionWatchlist (
  UserId    INT NOT NULL,
  AuctionId INT NOT NULL,
  CreatedAt DATETIME NOT NULL,
  PRIMARY KEY (UserId, AuctionId),
  CONSTRAINT FK_AuctionWatchlist_UserId FOREIGN KEY (UserId) REFERENCES User(Id),
  CONSTRAINT FK_AuctionWatchlist_AuctionId FOREIGN KEY (AuctionId) REFERENCES Auction(Id)
);
