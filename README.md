<div align="center">
	<img src="./Media/hamstra.png" alt="" />
	<h1>Hamstra</h1>
	<p>The furriest place to buy, sell and browse merchandise!</p>
	<i>Aka: "Finalboss - Timmy Öhman" / Slutprojekt OOP 1 + DB.</i>
</div>

![Hamstra Ad](Media/hamstra_ad.svg)

## How to connect

Create a `.env` file at the repo root and fill it with the following required parameters:

```env
Server = AAA
Port = BBB
User = CCC
Password = DDD
Database = EEE
```

Note that this is originally a school project, and that no server will be provided for testing.  
Though a full set of queries to create your own server with test data exists under the `SQL` directory.

TODO: Create SQL directory with queries to get the MariaDB server up and running.  
Stretch goal: Add a separate project, or launch argument that nukes the DB and creates a new one automatically.

## Notes to self

UI / Test -> Service -> Repository  
The Service handles the business logic, like "PlaceBid" and uses DI for the Repo, which is just a state.  
Using a separate DB for testing is called integration testing - which is another dicipline entirely.

## Core mechanics and interfaces

Note, this may change during development. This is a prediction, not a set rule at this time.

**`IAuditable`**  
Contains _CreatedAt_, _UpdatedAt_ and _IsOriginal_ properties.  
Used to check how fresh the data is for the row.

**`IRemoveable`**  
Contains _RemovedAt_ and _IsRemoved_ properties.  
Used to see **if** and **when** a row was soft-removed.

**`IAuctionRepository`, `IBidRepository`, `IUserRepository`**  
Agnostic application state on the business layer.  
Used to fetch applicsation data from both SQL and RAM-based test lists.

## Flows / User stories

> I want to create an account.

Enter -> Register -> Fill form -> Done.

> I want to create an auction.

Enter -> Login -> Auctions -> Create auction -> Fill form -> Done.

> I want to see all auctions.

Enter -> Auctions -> Done.

> I want to place a bid on an auction.

Enter -> Login -> Auctions -> Select Auction -> Place bid -> Fill form -> Done.
Enter -> Auctions -> Select Auction -> Place bid -> Login -> Fill form -> Done.

> I want to change password

Enter -> Login -> My account -> Settings -> Change password -> Fill form -> Done.

> I want to see all items I've sold

Enter -> Login -> My account -> Auction history -> Created auctions -> Done.

> I want to see all items I've bought

Enter -> Login -> My account -> Auction history -> Won auctions -> Done.

## User statistics (Gamified spending)

- Bids placed
- Highest bid placed
- Most expensive item bought
- Auctions won
- Auctions lost
- W/L rate
- Items sold
- Money made from selling

## Auction system - planning

### User

- Register
- Login
- Unique email / username
- A user can get barred
-   - Barred users have a reason
- Auction history
-   - Won auctions
-   - Created auctions

### Auctions

- Any user can place a bid on any auction that isn't their own
- Each user must always place a **unique** amount
- Each bid must be higher than the leading bid
- Users can start an auction at any time
-   - Start date
-   - End date
-   - Buyout price (Optional)
- Bid history

### Notifications

- A higher bid has been placed on an auction the current user leads
-   - This happens after auto-bidding
- New bids on watched auction
- Watched auction ends

### Stretchgoals

- Auctions
-   - Can be reported
-   - Can be locked
-   - Can be removed
-   - Can have messages between winners and sellers

- Users
-   - Can be removed
-   - Can be barred
