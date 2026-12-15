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

## Why is the code so unprotected?

My main focus has been on separation of concerns, DRY and the overarching archietecture of the project.  
In order to fully focus on this and make actual progress in my learning, I opted for 2 shortcuts:

- Use AI for the entire frontend part of the application (menus)
- Make no actual validation before the structure is "done"

Where validation WOULD fit, I have left explicit and detailed comments on how I would've tackled those issues.

## Code review (SE)

- Vad var den viktigaste feedbacken du fick?

Koma ihåg att kontrollera koden riktigt efter copy-paste. Många kvarlevor från tester och kodflytt.

Fixa edge case där en borttagen användares bud kan påverka aktiva aktioner (lägga bud, ta bort konto).

> Jag vet inte riktigt vad jag ska säga, för jag förstår ju allt som händer.
> \- Markus

- Vad såg du i den andras kod som du vill ta med dig?

Bra menyflöde, god variation av concerns.  
Skriver ibland medvetet kod som inte följer SOC, men resonerar kring det istället för att tvinga sig själv skriva 10000 olika abstraktionsfiler. Moget sätt att se på koden.

- Vad var svårt med att granska någon annans kod?

Att vara respektfull och inte låta sina egna preferenser påverka sitt tycke om vad som är fungerande kod. Att sätta sig in i vad den andre personen vill ådstakomma med sin kod innan man bildar uppfattningar.

- Vad skulle du ändra först i ditt eget projekt, och varför?

Jag skulle nedabstrahera projektet en del för att göra det snabbare och lättare att jobba i. Tyvärr räcker inte tiden till för det, men det hade varit smart / roligt att byta ut komplexitet för hastighet.

- Vad har varit svårast med projektet och vad har du lärt dig?

Det har varit svårt att "hålla tillbaka". Att säga till sig själv "jag vet att detta inte är konvention, men det är okej.". Jag har svårt att säga nej till mig själv.

## Notes to self

**IMPORTANT**  
Validation is a **SERVICE JOB**. The Repository is a dum-dum and will just register whatever is received.  
The Services will actually validate that the object is eligable before sending it on!  
The repos will probably be internalized using the `ìnternal` keyword so that we don't mess that one up by accident.

UI / Test -> Service -> Repository  
The Service handles the business logic, like "PlaceBid" and uses DI for the Repo, which is just a state.  
Using a separate DB for testing is called integration testing - which is another dicipline entirely.

We must split connection from business. The core needs credidentials to the mariadb server, but shouldn't KNOW about the server...?  
Spitball solution: Make a DB object that is created by the running application (terminal / tests) this object can create connections on the fly, but isn't itself a connection.  
All repositories then DI this object on creation and call something like `_db.GetConnection()`, eg:

```csharp
using var db = _database.GetConnection();
int userCount = db.ExecuteScalar<int>("SELECT COUNT(*) FROM User;");
// . . .
```

A singleton or pure static class would be a lot simpler here, but this would allow us to replace the entire database with a test database.  
It also decouples the Core from the actual connections, since the core just knows that it can connect to something, rather than keeping an explicit connection.  
TL;DR: The DB representation inside Core becomes more of a router.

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

> I want to create an account. ✅

Enter -> Register -> Fill form -> Done.

> I want to create an auction. ✅

Enter -> Login -> Auctions -> Create auction -> Fill form -> Done.

> I want to see all auctions. ✅

Enter -> Auctions -> Done.

> I want to place a bid on an auction.

Enter -> Login -> Auctions -> Select Auction -> Place bid -> Fill form -> Done.
Enter -> Auctions -> Select Auction -> Place bid -> Login -> Fill form -> Done.

> I want to change password ✅

Enter -> Login -> My account -> Settings -> Change password -> Fill form -> Done.

> I want to see all items I've sold ✅

Enter -> Login -> My account -> Auction history -> Created auctions -> Done.

> I want to see all items I've bidded on ✅

Enter -> Login -> My account -> Auction history -> Participated auctions -> Done.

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

- Register ✅
- Login ✅
- Unique email / username ✅
- A user can get barred
-   - Barred users have a reason
- Auction history ✅
-   - Participated auctions ✅
-   - Created auctions ✅

### Auctions

- Any user can place a bid on any auction that isn't their own
- Each user must always place a **unique** amount
- Each bid must be higher than the leading bid
- Users can start an auction at any time ✅
-   - Start date ✅
-   - End date ✅
-   - Buyout price (Optional) ✅
- Bid history ✅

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

## A note on AI usage (Requirement)

Since this is the user-facing side of the application I will be using a lot of AI generated throwaway code for the menus.  
This is because the project grades my ability to connect the database, service and business layer - not my ability to create nice looking user flows.  
I will be feeding the AI my homebrew scene framework "RiverScenes" and just let it go ham with the menus.

Please note that generative AI will only be used in the presentation layer of the project.  
Everything else is man-made, which will also be apparent during our examination-interview.
