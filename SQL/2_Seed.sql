-- Transparency note
-- This seed has been AI generated using Google Gemini for convenience.

-- Users (1-7 active, 8 currently barred, 9 previously barred, 10 soft-deleted)
-- TODO: Replace all password hashes with a real hash so that we can actually login to the accounts...
INSERT INTO User (Id, Username, PasswordHash, FirstName, LastName, Address, Email, SSN, CreatedAt, UpdatedAt, RemovedAt) VALUES
(1,  'erik_lind',    '$2b$12$KIXQ1a2b3c4d5e6f7g8h9uJ8K9L0M1N2O3P4Q5R6S7T8U9V0W1X2Y', 'Erik',    'Lindqvist', 'Storgatan 14, 503 32 Boras',          'erik_lindqvist88@e.mail',    '198804121234', '2025-01-10 09:15:00', '2026-11-01 12:00:00', NULL),
(2,  'sara_berg',    '$2b$12$A1B2C3D4E5F6G7H8I9J0KuL1M2N3O4P5Q6R7S8T9U0V1W2X3Y4Z5A', 'Sara',    'Bergstrom', 'Kungsgatan 42, 411 19 Goteborg',      'sara_bergstrom92@e.mail',    '199209234567', '2025-02-14 14:30:00', '2026-10-15 16:45:00', NULL),
(3,  'johan_ek',     '$2b$12$B2C3D4E5F6G7H8I9J0K1LuM2N3O4P5Q6R7S8T9U0V1W2X3Y4Z5A6B', 'Johan',   'Ekman',     'Vasagatan 8, 111 20 Stockholm',       'johan_ekman81@e.mail',       '198107058912', '2025-03-01 11:00:00', '2026-09-20 08:20:00', NULL),
(4,  'maja_holm',    '$2b$12$C3D4E5F6G7H8I9J0K1L2MuN3O4P5Q6R7S8T9U0V1W2X3Y4Z5A6B7C', 'Maja',    'Holm',      'Sodra Forstadsgatan 22, Malmo',       'maja_holm95@e.mail',         '199511183456', '2025-04-22 18:10:00', '2026-11-18 19:05:00', NULL),
(5,  'oskar_ny',     '$2b$12$D4E5F6G7H8I9J0K1L2M3NuO4P5Q6R7S8T9U0V1W2X3Y4Z5A6B7C8D', 'Oskar',   'Nystrom',   'Drottninggatan 5, 753 10 Uppsala',    'oskar_nystrom90@e.mail',     '199002287654', '2025-05-30 07:45:00', '2026-11-25 10:30:00', NULL),
(6,  'linnea_s',     '$2b$12$E5F6G7H8I9J0K1L2M3N4OuP5Q6R7S8T9U0V1W2X3Y4Z5A6B7C8D9E', 'Linnea',  'Soderberg', 'Nygatan 31, 582 19 Linkoping',        'linnea_soderberg97@e.mail',  '199706142345', '2025-07-11 13:20:00', '2026-11-28 14:15:00', NULL),
(7,  'viktor_a',     '$2b$12$F6G7H8I9J0K1L2M3N4O5PuQ6R7S8T9U0V1W2X3Y4Z5A6B7C8D9E0F', 'Viktor',  'Andersson', 'Hamngatan 9, 252 24 Helsingborg',     'viktor_andersson84@e.mail',  '198412036789', '2025-08-19 16:00:00', '2026-11-10 09:50:00', NULL),
(8,  'marcus_flaky', '$2b$12$G7H8I9J0K1L2M3N4O5P6QuR7S8T9U0V1W2X3Y4Z5A6B7C8D9E0F1G', 'Marcus',  'Falk',      'Industrivagen 3, 602 23 Norrkoping',  'marcus_falk93@e.mail',       '199303159876', '2025-09-05 20:00:00', '2026-11-22 11:00:00', NULL),
(9,  'astrid_k',     '$2b$12$H8I9J0K1L2M3N4O5P6Q7RuS8T9U0V1W2X3Y4Z5A6B7C8D9E0F1G2H', 'Astrid',  'Karlsson',  'Torggatan 17, 903 26 Umea',           'astrid_karlsson89@e.mail',   '198908275432', '2025-10-12 10:30:00', '2026-08-01 15:00:00', NULL),
(10, NULL,           NULL,                                                          'REMOVED', 'USER',      '',                                    NULL,                         NULL,           '2025-01-05 08:00:00', '2026-06-15 12:00:00', '2026-06-15 12:00:00');
-- Barred Users (User 8 is actively barred; User 9 served a temporary ban)
INSERT INTO BarredUser (Id, UserId, Reason, CreatedAt, RemovedAt) VALUES
(1, 9, 'Repeatedly posted off-platform contact details in auction descriptions.', '2026-04-01 10:00:00', '2026-05-01 10:00:00'),
(2, 8, 'Failed to pay for won auction #9 (Gaming PC RTX 4080) within 7 days.',   '2026-11-22 11:00:00', NULL);

-- Categories (4 parents, 8 children)
INSERT INTO Category (Id, ParentId, Name) VALUES
(1, NULL, 'Electronics'),
(2, NULL, 'Collectibles'),
(3, NULL, 'Home & Garden'),
(4, NULL, 'Vehicles & Parts'),
(5,  1,   'Laptops'),
(6,  1,   'Audio & Hi-Fi'),
(7,  2,   'Vintage Watches'),
(8,  2,   'Trading Cards'),
(9,  3,   'Furniture'),
(10, 3,   'Kitchen Appliances'),
(11, 4,   'Bicycles'),
(12, 4,   'Car Accessories');

-- Auction Statuses
INSERT INTO AuctionStatus (Id, Name) VALUES
(1, 'Draft'),
(2, 'Active'),
(3, 'Ended'),
(4, 'Sold'),
(5, 'Cancelled');

-- Auctions (Mix of Sold, Active, Ended/Unsold, Ended/Unpaid, Draft, Cancelled)
INSERT INTO Auction (Id, SellerId, StatusId, CategoryId, Name, Description, StartBid, BuyoutPrice, StartDate, EndDate, CreatedAt, UpdatedAt) VALUES
(1,  1, 4, 5,  'ThinkPad X1 Carbon Gen 11',       '32GB RAM, 1TB NVMe SSD, i7-1365U. Mint condition with original charger.',                  6500.00, 11000.00, '2026-11-01 10:00:00', '2026-11-10 20:00:00', '2026-10-31 18:00:00', '2026-11-10 20:01:00'),
(2,  3, 4, 7,  'Omega Speedmaster Reduced 1998',  'Classic 39mm automatic chronograph. Recently serviced, includes box and papers.',         18000.00, 26500.00, '2026-11-05 12:00:00', '2026-11-15 20:00:00', '2026-11-04 15:30:00', '2026-11-12 14:22:00'),
(3,  2, 4, 6,  'Sony WH-1000XM5 Headphones',      'Black, barely used. Comes with carrying case and USB-C cable.',                            1800.00,  3200.00, '2026-11-12 09:00:00', '2026-11-19 21:00:00', '2026-11-11 20:00:00', '2026-11-19 21:01:00'),
(4,  4, 2, 8,  'PSA 8 Base Set Charizard Holo',   '1999 Pokemon Base Set Unlimited Charizard, graded PSA 8 NM-MT. Clean holo.',               3500.00,     NULL, '2026-12-01 12:00:00', '2026-12-10 21:00:00', '2026-11-30 19:00:00', '2026-12-01 12:00:00'),
(5,  5, 2, 9,  'Herman Miller Aeron Size B',      'Remastered graphite mesh, fully loaded with PostureFit SL and adjustable arms.',           5000.00,  9500.00, '2026-12-02 08:00:00', '2026-12-12 20:00:00', '2026-12-01 22:00:00', '2026-12-02 08:00:00'),
(6,  6, 2, 10, 'Sage Barista Express Espresso',   'Brushed stainless steel. Includes bottomless portafilter and tamper. Descaled monthly.',    3200.00,  5200.00, '2026-12-04 10:00:00', '2026-12-14 19:00:00', '2026-12-03 17:45:00', '2026-12-04 10:00:00'),
(7,  1, 2, 11, 'Bianchi Oltre XR3 Road Bike 55cm','Full carbon frame, Shimano Ultegra 11-speed, Mavic Cosmic wheels. Stored indoors.',       14000.00, 22000.00, '2026-12-03 15:00:00', '2026-12-15 20:00:00', '2026-12-02 14:00:00', '2026-12-03 15:00:00'),
(8,  7, 3, 6,  'Technics SL-1200MK2 Turntable',   'Direct-drive classic. Needs a new stylus/cartridge, otherwise spins accurately.',          4500.00,     NULL, '2026-11-10 10:00:00', '2026-11-20 18:00:00', '2026-11-09 16:00:00', '2026-11-20 18:01:00'),
(9,  3, 3, 5,  'Custom Gaming PC RTX 4080',       'Ryzen 7 7800X3D, 32GB DDR5, RTX 4080 16GB, 2TB SSD. Pickup preferred.',                   15000.00, 21000.00, '2026-11-08 10:00:00', '2026-11-15 20:00:00', '2026-11-07 12:00:00', '2026-11-22 11:05:00'),
(10, 2, 1, 12, 'Thule Motion XT XL Roof Box',     'Glossy black, 500L capacity. Dual-side opening with keys included.',                       4000.00,  6500.00, '2026-12-15 10:00:00', '2026-12-25 20:00:00', '2026-12-06 11:00:00', '2026-12-06 11:00:00');

-- Auction Images
INSERT INTO AuctionImage (Id, AuctionId, Url, Priority) VALUES
(1,  1,  'https://ex.ample/auctions/1/front.jpg',      1),
(2,  1,  'https://ex.ample/auctions/1/keyboard.jpg',   2),
(3,  2,  'https://ex.ample/auctions/2/dial.jpg',       1),
(4,  2,  'https://ex.ample/auctions/2/caseback.jpg',   2),
(5,  2,  'https://ex.ample/auctions/2/box_papers.jpg', 3),
(6,  3,  'https://ex.ample/auctions/3/main.jpg',       1),
(7,  4,  'https://ex.ample/auctions/4/slab_front.jpg', 1),
(8,  4,  'https://ex.ample/auctions/4/slab_back.jpg',  2),
(9,  5,  'https://ex.ample/auctions/5/chair_side.jpg', 1),
(10, 5,  'https://ex.ample/auctions/5/mesh_close.jpg', 2),
(11, 6,  'https://ex.ample/auctions/6/espresso.jpg',   1),
(12, 7,  'https://ex.ample/auctions/7/bike_drive.jpg', 1),
(13, 7,  'https://ex.ample/auctions/7/cockpit.jpg',    2),
(14, 8,  'https://ex.ample/auctions/8/turntable.jpg',  1),
(15, 9,  'https://ex.ample/auctions/9/pc_case.jpg',    1),
(16, 10, 'https://ex.ample/auctions/10/roofbox.jpg',   1);

-- Bids (Chronological, unique (Amount, AuctionId), no self-bidding)
INSERT INTO Bid (Id, AuctionId, UserId, Amount, CreatedAt) VALUES
-- Auction 1: ThinkPad (Sold to User 2 for 8200.00)
(1,  1, 5,  6500.00, '2026-11-02 11:15:00'),
(2,  1, 2,  7000.00, '2026-11-04 16:40:00'),
(3,  1, 5,  7500.00, '2026-11-07 09:20:00'),
(4,  1, 6,  7800.00, '2026-11-09 19:50:00'),
(5,  1, 2,  8200.00, '2026-11-10 19:55:00'),

-- Auction 2: Omega Watch (Bought out by User 4 for 26500.00)
(6,  2, 7, 18500.00, '2026-11-06 14:10:00'),
(7,  2, 1, 20000.00, '2026-11-08 18:30:00'),
(8,  2, 4, 26500.00, '2026-11-12 14:21:00'),

-- Auction 3: Sony Headphones (Sold to User 5 for 2450.00)
(9,  3, 6,  1800.00, '2026-11-13 10:05:00'),
(10, 3, 5,  2100.00, '2026-11-16 20:12:00'),
(11, 3, 6,  2300.00, '2026-11-19 20:45:00'),
(12, 3, 5,  2450.00, '2026-11-19 20:58:00'),

-- Auction 4: Charizard (Active bidding war between Users 1, 2, 7, 9)
(13, 4, 7,  3500.00, '2026-12-01 12:30:00'),
(14, 4, 1,  4000.00, '2026-12-02 09:15:00'),
(15, 4, 9,  4500.00, '2026-12-03 17:00:00'),
(16, 4, 1,  4750.00, '2026-12-03 17:00:05'),
(17, 4, 2,  5200.00, '2026-12-05 11:45:00'),
(18, 4, 1,  5500.00, '2026-12-05 11:45:03'),
(19, 4, 2,  6000.00, '2026-12-06 15:20:00'),

-- Auction 5: Herman Miller Aeron (Active)
(20, 5, 3,  5000.00, '2026-12-03 13:00:00'),
(21, 5, 6,  5500.00, '2026-12-05 18:30:00'),

-- Auction 7: Bianchi Road Bike (Active)
(22, 7, 4, 14000.00, '2026-12-04 20:10:00'),
(23, 7, 7, 15000.00, '2026-12-06 09:40:00'),

-- Auction 9: Gaming PC (Ended, won by User 8 who never paid and got barred)
(24, 9, 5, 15000.00, '2026-11-09 14:00:00'),
(25, 9, 8, 16500.00, '2026-11-12 22:15:00'),
(26, 9, 5, 17000.00, '2026-11-14 19:00:00'),
(27, 9, 8, 17500.00, '2026-11-15 19:59:00');

-- AutoBids
INSERT INTO AutoBid (Id, AuctionId, UserId, MaxAmount, CreatedAt, RemovedAt) VALUES
(1, 1, 2,  9000.00, '2026-11-04 16:40:00', NULL),
(2, 4, 1,  5500.00, '2026-12-02 09:15:00', NULL),
(3, 4, 2,  7500.00, '2026-12-06 15:20:00', NULL),
(4, 5, 6,  7000.00, '2026-12-05 18:30:00', NULL),
(5, 7, 4, 16000.00, '2026-12-04 20:10:00', '2026-12-05 10:00:00');

-- Payments (Only for Sold auctions #1, #2, #3; matches winning bid & winner)
INSERT INTO Payment (Id, AuctionId, UserId, Amount, CreatedAt) VALUES
(1, 1, 2,  8200.00, '2026-11-11 08:30:00'),
(2, 2, 4, 26500.00, '2026-11-12 14:25:00'),
(3, 3, 5,  2450.00, '2026-11-20 09:15:00');

-- Auction Notifications
INSERT INTO AuctionNotification (Id, UserId, AuctionId, Message, IsRead, CreatedAt) VALUES
(1,  2, 1, 'Congratulations! You won "ThinkPad X1 Carbon Gen 11" for 8200.00.',          b'1', '2026-11-10 20:00:05'),
(2,  1, 1, 'Payment of 8200.00 received from sara_berg for "ThinkPad X1 Carbon Gen 11".',b'1', '2026-11-11 08:30:05'),
(3,  4, 2, 'Buyout confirmed! You purchased "Omega Speedmaster Reduced 1998".',          b'1', '2026-11-12 14:22:00'),
(4,  5, 3, 'Congratulations! You won "Sony WH-1000XM5 Headphones" for 2450.00.',         b'1', '2026-11-19 21:00:05'),
(5,  1, 4, 'You have been outbid on "PSA 8 Base Set Charizard Holo". Current bid: 6000.00.', b'0', '2026-12-06 15:20:02'),
(6,  7, 4, 'You have been outbid on "PSA 8 Base Set Charizard Holo". Current bid: 4000.00.', b'1', '2026-12-02 09:15:02'),
(7,  3, 5, 'You have been outbid on "Herman Miller Aeron Size B". Current bid: 5500.00.',    b'0', '2026-12-05 18:30:02'),
(8,  4, 7, 'You have been outbid on "Bianchi Oltre XR3 Road Bike 55cm". Current bid: 15000.00.', b'0', '2026-12-06 09:40:02'),
(9,  7, 8, 'Your auction "Technics SL-1200MK2 Turntable" ended with no bids.',           b'1', '2026-11-20 18:00:05'),
(10, 3, 9, 'Winner marcus_flaky failed to pay for "Custom Gaming PC RTX 4080".',         b'0', '2026-11-22 11:00:05');

-- Auction Watchlist
INSERT INTO AuctionWatchlist (UserId, AuctionId, CreatedAt) VALUES
(1, 4, '2026-12-01 13:00:00'),
(2, 4, '2026-12-04 10:00:00'),
(2, 6, '2026-12-05 08:15:00'),
(3, 5, '2026-12-02 12:30:00'),
(4, 7, '2026-12-03 18:00:00'),
(5, 4, '2026-12-02 21:00:00'),
(5, 6, '2026-12-05 19:45:00'),
(6, 5, '2026-12-04 14:20:00'),
(7, 4, '2026-12-01 12:10:00'),
(7, 7, '2026-12-05 22:00:00'),
(9, 4, '2026-12-03 16:50:00'),
(9, 6, '2026-12-06 10:05:00');