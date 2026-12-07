# 10 Queries

> Du visar upp 10 SQL-queries som du kommer att behöva i ditt projekt. Skicka på Discord. Det ska finnas minst två stycken som använder JOIN.

## 1: Get all users

`Hamstra.Core/Data/SqlUserRepository.cs`

```c#
public User[] GetAll()
{
	using var db = _database.CreateConnection();
	return [.. db.Query<User>("SELECT * FROM User;")];
}
```

Used in the admin panel to list all users before selecting them.

## 2: Get user by Id

`Hamstra.Core/Data/SqlUserRepository.cs`

```csharp
public User? GetById(int id)
{
	using var db = _database.CreateConnection();
	return db.QuerySingleOrDefault<User>("SELECT * FROM User WHERE Id = @id;", new { id });
}
```

Used commonly in the project when needing to pass a user as reference.  
It is also meant to be used in the admin panel for selecting a user.

## 3: Get user by Email

`Hamstra.Core/Data/SqlUserRepository.cs`

```csharp
public User? GetByEmail(string email)
{
	using var db = _database.CreateConnection();
	return db.QuerySingleOrDefault<User>("SELECT * FROM User WHERE Email = @email;", new { email });
}
```

Used to login.  
_Note: This is indexed for faster lookup speed._

## 4: Get user by Username

`Hamstra.Core/Data/SqlUserRepository.cs`

```csharp
public User? GetByUsername(string username)
{
	using var db = _database.CreateConnection();
	return db.QuerySingleOrDefault<User>("SELECT * FROM User WHERE Username = @username;", new { username });
}
```

Used to login.  
_Note: This is indexed for faster lookup speed._

## 5: Add user

`Hamstra.Core/Data/SqlUserRepository.cs`

```csharp
// . . .

int id = db.ExecuteScalar<int>(
"""
INSERT INTO User (Username, PasswordHash, FirstName, LastName, Address, Email, SSN, CreatedAt, UpdatedAt, RemovedAt)
VALUES (@Username, @PasswordHash, @FirstName, @LastName, @Address, @Email, @SSN, @CreatedAt, @UpdatedAt, @RemovedAt)
RETURNING Id;
""", user);

// . . .
```

Used by the UserService to add newly registered users to the database.  
It's simple by design, as the service manages the validation before sending it to the sql-repository.

## 6: Change user password

`Hamstra.Core/Data/SqlUserRepository.cs`

```csharp
// . . .

int rows = db.Execute("""
UPDATE User
SET PasswordHash = @newPasswordHash, UpdatedAt = @updatedAt
WHERE Id = @id;
""", new { id, newPasswordHash, updatedAt = DateTime.UtcNow });

// . . .
```

Used by the currently logged in user to change their own password.  
It's simple by design as there are checks both in the UI-layer (type new password twice) and in the Service layer (must enter old password).

## 7 (JOIN): Get all auctions

`Hamstra.Core/Data/SqlAuctionRepository.cs`

```csharp
// . . .

const string query = """
    SELECT a.*, su.*, c.*, b.*, bu.*
    FROM Auction a
    JOIN User su ON su.Id = a.SellerId
    JOIN Category c ON c.Id = a.CategoryId
    LEFT JOIN Bid b ON b.AuctionId = a.Id
    LEFT JOIN User bu ON bu.Id = b.UserId
    ORDER BY a.EndDate ASC;
""";

// . . .
```

Used in the main auctions listing view.  
This query is combined with a mapping method where a dictionary is used to re-hydrate existing auctions instead of creating new ones. This was necessary due to the usage of `LEFT JOIN` as that creates duplicate rows in the return table.

Note: This returns a `LightAuction` rather than a fully fledged `Auction` item.

## 8 (JOIN): Get Auction by Id

`Hamstra.Core/Data/SqlAuctionRepository.cs`

```csharp
// . . .

const string query = """
    SELECT a.*, u.*, c.*, b.*, bu.*
    FROM Auction a
    JOIN User u ON u.Id = a.SellerId
    JOIN Category c ON c.Id = a.CategoryId
    LEFT JOIN Bid b ON b.AuctionId = a.Id
    LEFT JOIN User bu ON bu.Id = b.UserId
    WHERE a.Id = @id
    ORDER BY b.Amount DESC;
""";

// . . .
```

Used in many places, such as when selecting an auction from the main listings view, or when looking up specific auctions on the current user profile. This also uses a similar mapping approach, but it just stores all relevant bids in a HashSet.

Note: This returns a full `Auction` object.

## 9: Add Auction

`Hamstra.Core/Data/SqlAuctionRepository.cs`

```csharp
// . . .

const string sql = """
	INSERT INTO Auction (SellerId, StatusId, CategoryId, Name, Description, StartBid, BuyoutPrice, StartDate, EndDate, CreatedAt, UpdatedAt)
	VALUES (@SellerId, @StatusId, @CategoryId, @Name, @Description, @StartBid, @BuyoutPrice, @StartDate, @EndDate, @CreatedAt, @UpdatedAt)
	RETURNING Id;
""";

// . . .
```

Used when a logged in user wants to create an auction.  
It is dumb by design as all validation should come from the service (though no validation exists right now).

## 10 (JOIN): Get auctions by Seller

`Hamstra.Core/Data/SqlAuctionRepository.cs`

```csharp
// . . .

const string query = """
	SELECT a.*, su.*, c.*, b.*, bu.*
	FROM Auction a
	JOIN User su ON su.Id = a.SellerId
	JOIN Category c ON c.Id = a.CategoryId
	LEFT JOIN Bid b ON b.AuctionId = a.Id
	LEFT JOIN User bu ON bu.Id = b.UserId
	WHERE a.SellerId = @userId
	ORDER BY a.EndDate ASC;
""";

// . . .
```

Used in the user profile for the currently logged in user when they want to see their own auctions. This has the potential to be used to find more from a favored seller later on.

Due to the `LEFT JOIN`s present we use the dictionary mapping method here aswell.
