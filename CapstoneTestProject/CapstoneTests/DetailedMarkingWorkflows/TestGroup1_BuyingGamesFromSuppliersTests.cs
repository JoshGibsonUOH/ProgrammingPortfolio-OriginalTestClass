
namespace CapstoneTestProject.CapstoneTests.DetailedMarkingWorkflows
{
	[TestFixture]
	[NonParallelizable]
	internal class TestGroup1_BuyingGamesFromSuppliersTests
	{ 
		[Test]
		// In this test from the empty shop check the stock has 0 games
		public void Test01_UsingTheEmptyShopCheckShopHasNoStock()
		{
			new TestHelper("In this test from the empty shop check the stock has 0 games")
				.CheckOutputContains([
				"Capstone Start Menu",
				"1. Exit Menu",
				"2. Tutorial Menu",
				"3. Capstone Menu",
				"Please enter a number between 1 and 3 inclusive."
				])
				.ThenInput("3\n")
				.CheckOutputContains([
				"Capstone Menu",
				"Empty Shop",
				"1. Exit Menu",
				"2. Empty Shop",
				"3. Default Shop",
				"4. Load Shop From SavedShop.txt",
				"Please enter a number between 1 and 4 inclusive."
				])
				.ThenInput("2\n")
				.CheckOutputContains([
				"Go to Empty Shop",
				"Welcome to Empty Shop",
				"1. Exit Menu",
				"2. Set Prices of Games in Stock",
				"3. Order Games From Supplier",
				"4. Sell Games To Customer",
				"5. Membership Management",
				"6. Cafe Table Management",
				"7. View Business Reports",
				"8. Save Shop",
				"Please enter a number between 1 and 8 inclusive."
				])
				.ThenInput("2\n")
				.CheckOutputContains([
				"Set Prices of Games in Stock",
				"0 Games in Stock.",
				"1. Exit Menu",
				"Please enter a number between 1 and 1 inclusive."
				])
				.ThenInput("1\n")
				.CheckOutputContains([
				"Go to Empty Shop",
				"Welcome to Empty Shop",
				"1. Exit Menu",
				"2. Set Prices of Games in Stock",
				"3. Order Games From Supplier",
				"4. Sell Games To Customer",
				"5. Membership Management",
				"6. Cafe Table Management",
				"7. View Business Reports",
				"8. Save Shop",
				"Please enter a number between 1 and 8 inclusive."
				])
				.ThenInput("1\n")
				.CheckOutputContains([
				"Capstone Menu",
				"Empty Shop",
				"1. Exit Menu",
				"2. Empty Shop",
				"3. Default Shop",
				"4. Load Shop From SavedShop.txt",
				"Please enter a number between 1 and 4 inclusive."
				])
				.ThenInput("1\n")
				.CheckOutputContains([
				"Capstone Start Menu",
				"1. Exit Menu",
				"2. Tutorial Menu",
				"3. Capstone Menu",
				"Please enter a number between 1 and 3 inclusive."
				])
				.ThenInput("1\n")
				.ThenCheckFinished();
		}

		[Test]
        // In this test from the empty shop check the stock has 0 games, then order 1 copy of chess from the default supplier, then check the stock has 1 copy of chess.
        public void Test02_UsingTheEmptyShopCheckUserCanOrderOneCopyOfChessFromTheDefaultSupplier()
        {
            new TestHelper("In this test from the empty shop check the stock has 0 games, then order 1 copy of chess from the default supplier, then check the stock has 1 copy of chess.")
                .CheckOutputContains([
				"Capstone Start Menu",
				"1. Exit Menu",
				"2. Tutorial Menu",
				"3. Capstone Menu",
				"Please enter a number between 1 and 3 inclusive."
				])
                .ThenInput("3\n")
                .CheckOutputContains([
				"Capstone Menu",
				"Empty Shop",
				"1. Exit Menu",
				"2. Empty Shop",
				"3. Default Shop",
				"4. Load Shop From SavedShop.txt",
				"Please enter a number between 1 and 4 inclusive."
				])
                .ThenInput("2\n")
                .CheckOutputContains([
				"Go to Empty Shop",
				"Welcome to Empty Shop",
				"1. Exit Menu",
				"2. Set Prices of Games in Stock",
				"3. Order Games From Supplier",
				"4. Sell Games To Customer",
				"5. Membership Management",
				"6. Cafe Table Management",
				"7. View Business Reports",
				"8. Save Shop",
				"Please enter a number between 1 and 8 inclusive."
				])
                .ThenInput("2\n")
                .CheckOutputContains([
				"Set Prices of Games in Stock",
				"0 Games in Stock.",
				"1. Exit Menu",
				"Please enter a number between 1 and 1 inclusive."
				])
                .ThenInput("1\n")
                .CheckOutputContains([
				"Go to Empty Shop",
				"Welcome to Empty Shop",
				"1. Exit Menu",
				"2. Set Prices of Games in Stock",
				"3. Order Games From Supplier",
				"4. Sell Games To Customer",
				"5. Membership Management",
				"6. Cafe Table Management",
				"7. View Business Reports",
				"8. Save Shop",
				"Please enter a number between 1 and 8 inclusive."
				])
                .ThenInput("3\n")
                .CheckOutputContains([
				"Order Games From Supplier",
				"1. Exit Menu",
				"2. Order From Default Supplier",
				"3. Order From DodgyDavesGamesWarehouse.txt",
				"4. Order From ErinsLuxuryGameEmporium.txt",
				"5. Order From FrancescasWholesaleGames.txt",
				"Please enter a number between 1 and 5 inclusive."
				])
                .ThenInput("2\n")
                .CheckOutputContains([
				"Order From Default Supplier",
				"Current Order",
				"Delivery £0.00",
				"Total £0.00",
				"1. Cancel Order",
				"2. Add Catan £40.00 to Order",
				"3. Add Chess £24.00 to Order",
				"4. Add Monopoly £36.00 to Order",
				"5. Add Scrabble £26.00 to Order",
				"6. Add Sushi Go! £10.00 to Order",
				"7. Complete Order",
				"Please enter a number between 1 and 7 inclusive."
				])
                .ThenInput("3\n")
                .CheckOutputContains([
				"How many copies of Chess would you like to add?",
				"Please enter a number between 1 and 25 inclusive."
				])
                .ThenInput("1\n")
                .CheckOutputContains([
				"Order From Default Supplier",
				"Current Order",
				"Chess 1 units £24.00",
				"Delivery £15.00",
				"Total £39.00",
				"1. Cancel Order",
				"2. Add Catan £40.00 to Order",
				"3. Add Chess £24.00 to Order",
				"4. Add Monopoly £36.00 to Order",
				"5. Add Scrabble £26.00 to Order",
				"6. Add Sushi Go! £10.00 to Order",
				"7. Complete Order",
				"Please enter a number between 1 and 7 inclusive."
				])
                .ThenInput("7\n")
                .CheckOutputContains([
				"Order completed: games added to stock.",
				"Order Games From Supplier",
				"1. Exit Menu",
				"2. Order From Default Supplier",
				"3. Order From DodgyDavesGamesWarehouse.txt",
				"4. Order From ErinsLuxuryGameEmporium.txt",
				"5. Order From FrancescasWholesaleGames.txt",
				"Please enter a number between 1 and 5 inclusive."
				])
                .ThenInput("1\n")
                .CheckOutputContains([
				"Go to Empty Shop",
				"Welcome to Empty Shop",
				"1. Exit Menu",
				"2. Set Prices of Games in Stock",
				"3. Order Games From Supplier",
				"4. Sell Games To Customer",
				"5. Membership Management",
				"6. Cafe Table Management",
				"7. View Business Reports",
				"8. Save Shop",
				"Please enter a number between 1 and 8 inclusive."
				])
                .ThenInput("2\n")
                .CheckOutputContains([
				"Set Prices of Games in Stock",
				"1 Games in Stock.",
				"1. Exit Menu",
				"2. Chess                                                     1      £150.00",
				"Please enter a number between 1 and 2 inclusive."
				])
                .ThenInput("1\n")
                .CheckOutputContains([
				"Go to Empty Shop",
				"Welcome to Empty Shop",
				"1. Exit Menu",
				"2. Set Prices of Games in Stock",
				"3. Order Games From Supplier",
				"4. Sell Games To Customer",
				"5. Membership Management",
				"6. Cafe Table Management",
				"7. View Business Reports",
				"8. Save Shop",
				"Please enter a number between 1 and 8 inclusive."
				])
                .ThenInput("1\n")
                .CheckOutputContains([
				"Capstone Menu",
				"Empty Shop",
				"1. Exit Menu",
				"2. Empty Shop",
				"3. Default Shop",
				"4. Load Shop From SavedShop.txt",
				"Please enter a number between 1 and 4 inclusive."
				])
                .ThenInput("1\n")
                .CheckOutputContains([
				"Capstone Start Menu",
				"1. Exit Menu",
				"2. Tutorial Menu",
				"3. Capstone Menu",
				"Please enter a number between 1 and 3 inclusive."
				])
                .ThenInput("1\n")
                .ThenCheckFinished();
        }


        [Test]
        // In this test from the empty shop check the stock has 0 games, then order 3 copies of catan from the default supplier, then check the stock has 3 copies of catan.
        public void Test03_UsingTheEmptyShopCheckUserCanOrderThreeCopiesOfCatanFromTheDefaultSupplier()
        {
            new TestHelper("In this test from the empty shop check the stock has 0 games, then order 3 copies of catan from the default supplier, then check the stock has 3 copies of catan.")
                .CheckOutputContains([
				"Capstone Start Menu",
				"1. Exit Menu",
				"2. Tutorial Menu",
				"3. Capstone Menu",
				"Please enter a number between 1 and 3 inclusive."
				])
                .ThenInput("3\n")
                .CheckOutputContains([
				"Capstone Menu",
				"Empty Shop",
				"1. Exit Menu",
				"2. Empty Shop",
				"3. Default Shop",
				"4. Load Shop From SavedShop.txt",
				"Please enter a number between 1 and 4 inclusive."
				])
                .ThenInput("2\n")
                .CheckOutputContains([
				"Go to Empty Shop",
				"Welcome to Empty Shop",
				"1. Exit Menu",
				"2. Set Prices of Games in Stock",
				"3. Order Games From Supplier",
				"4. Sell Games To Customer",
				"5. Membership Management",
				"6. Cafe Table Management",
				"7. View Business Reports",
				"8. Save Shop",
				"Please enter a number between 1 and 8 inclusive."
				])
                .ThenInput("2\n")
                .CheckOutputContains([
				"Set Prices of Games in Stock",
				"0 Games in Stock.",
				"1. Exit Menu",
				"Please enter a number between 1 and 1 inclusive."
				])
                .ThenInput("1\n")
                .CheckOutputContains([
				"Go to Empty Shop",
				"Welcome to Empty Shop",
				"1. Exit Menu",
				"2. Set Prices of Games in Stock",
				"3. Order Games From Supplier",
				"4. Sell Games To Customer",
				"5. Membership Management",
				"6. Cafe Table Management",
				"7. View Business Reports",
				"8. Save Shop",
				"Please enter a number between 1 and 8 inclusive."
				])
                .ThenInput("3\n")
                .CheckOutputContains([
				"Order Games From Supplier",
				"1. Exit Menu",
				"2. Order From Default Supplier",
				"3. Order From DodgyDavesGamesWarehouse.txt",
				"4. Order From ErinsLuxuryGameEmporium.txt",
				"5. Order From FrancescasWholesaleGames.txt",
				"Please enter a number between 1 and 5 inclusive."
				])
                .ThenInput("2\n")
                .CheckOutputContains([
				"Order From Default Supplier",
				"Current Order",
				"Delivery £0.00",
				"Total £0.00",
				"1. Cancel Order",
				"2. Add Catan £40.00 to Order",
				"3. Add Chess £24.00 to Order",
				"4. Add Monopoly £36.00 to Order",
				"5. Add Scrabble £26.00 to Order",
				"6. Add Sushi Go! £10.00 to Order",
				"7. Complete Order",
				"Please enter a number between 1 and 7 inclusive."
				])
                .ThenInput("2\n")
                .CheckOutputContains([
				"How many copies of Catan would you like to add?",
				"Please enter a number between 1 and 25 inclusive."
				])
                .ThenInput("3\n")
                .CheckOutputContains([
				"Order From Default Supplier",
				"Current Order",
				"Catan 3 units £120.00",
				"Delivery £15.00",
				"Total £135.00",
				"1. Cancel Order",
				"2. Add Catan £40.00 to Order",
				"3. Add Chess £24.00 to Order",
				"4. Add Monopoly £36.00 to Order",
				"5. Add Scrabble £26.00 to Order",
				"6. Add Sushi Go! £10.00 to Order",
				"7. Complete Order",
				"Please enter a number between 1 and 7 inclusive."
				])
                .ThenInput("7\n")
                .CheckOutputContains([
				"Order completed: games added to stock.",
				"Order Games From Supplier",
				"1. Exit Menu",
				"2. Order From Default Supplier",
				"3. Order From DodgyDavesGamesWarehouse.txt",
				"4. Order From ErinsLuxuryGameEmporium.txt",
				"5. Order From FrancescasWholesaleGames.txt",
				"Please enter a number between 1 and 5 inclusive."
				])
                .ThenInput("1\n")
                .CheckOutputContains([
				"Go to Empty Shop",
				"Welcome to Empty Shop",
				"1. Exit Menu",
				"2. Set Prices of Games in Stock",
				"3. Order Games From Supplier",
				"4. Sell Games To Customer",
				"5. Membership Management",
				"6. Cafe Table Management",
				"7. View Business Reports",
				"8. Save Shop",
				"Please enter a number between 1 and 8 inclusive."
				])
                .ThenInput("2\n")
                .CheckOutputContains([
				"Set Prices of Games in Stock",
				"3 Games in Stock.",
				"1. Exit Menu",
				"2. Catan                                                     3      £150.00",
				"Please enter a number between 1 and 2 inclusive."
				])
                .ThenInput("1\n")
                .CheckOutputContains([
				"Go to Empty Shop",
				"Welcome to Empty Shop",
				"1. Exit Menu",
				"2. Set Prices of Games in Stock",
				"3. Order Games From Supplier",
				"4. Sell Games To Customer",
				"5. Membership Management",
				"6. Cafe Table Management",
				"7. View Business Reports",
				"8. Save Shop",
				"Please enter a number between 1 and 8 inclusive."
				])
                .ThenInput("1\n")
                .CheckOutputContains([
				"Capstone Menu",
				"Empty Shop",
				"1. Exit Menu",
				"2. Empty Shop",
				"3. Default Shop",
				"4. Load Shop From SavedShop.txt",
				"Please enter a number between 1 and 4 inclusive."
				])
                .ThenInput("1\n")
                .CheckOutputContains([
				"Capstone Start Menu",
				"1. Exit Menu",
				"2. Tutorial Menu",
				"3. Capstone Menu",
				"Please enter a number between 1 and 3 inclusive."
				])
                .ThenInput("1\n")
                .ThenCheckFinished();
        }


        [Test]
        // In this test from the empty shop check the stock has 0 games, then order 5 copies of scrabble and 8 copies of sushi go! in the same order from the default supplier. Then check the stock has 5 copies of scrabble and 8 copies of sushi go!
        public void Test04_UsingTheEmptyShopCheckUserCanBuy5CopiesOfScrabbleAnd8CopiesOfSushiGoFromTheDefaultSupplierInTheSameOrder()
        {
            new TestHelper("In this test from the empty shop check the stock has 0 games, then order 5 copies of scrabble and 8 copies of sushi go! in the same order from the default supplier. Then check the stock has 5 copies of scrabble and 8 copies of sushi go!")
                .CheckOutputContains([
				"Capstone Start Menu",
				"1. Exit Menu",
				"2. Tutorial Menu",
				"3. Capstone Menu",
				"Please enter a number between 1 and 3 inclusive."
				])
                .ThenInput("3\n")
                .CheckOutputContains([
				"Capstone Menu",
				"Empty Shop",
				"1. Exit Menu",
				"2. Empty Shop",
				"3. Default Shop",
				"4. Load Shop From SavedShop.txt",
				"Please enter a number between 1 and 4 inclusive."
				])
                .ThenInput("2\n")
                .CheckOutputContains([
				"Go to Empty Shop",
				"Welcome to Empty Shop",
				"1. Exit Menu",
				"2. Set Prices of Games in Stock",
				"3. Order Games From Supplier",
				"4. Sell Games To Customer",
				"5. Membership Management",
				"6. Cafe Table Management",
				"7. View Business Reports",
				"8. Save Shop",
				"Please enter a number between 1 and 8 inclusive."
				])
                .ThenInput("2\n")
                .CheckOutputContains([
				"Set Prices of Games in Stock",
				"0 Games in Stock.",
				"1. Exit Menu",
				"Please enter a number between 1 and 1 inclusive."
				])
                .ThenInput("1\n")
                .CheckOutputContains([
				"Go to Empty Shop",
				"Welcome to Empty Shop",
				"1. Exit Menu",
				"2. Set Prices of Games in Stock",
				"3. Order Games From Supplier",
				"4. Sell Games To Customer",
				"5. Membership Management",
				"6. Cafe Table Management",
				"7. View Business Reports",
				"8. Save Shop",
				"Please enter a number between 1 and 8 inclusive."
				])
                .ThenInput("3\n")
                .CheckOutputContains([
				"Order Games From Supplier",
				"1. Exit Menu",
				"2. Order From Default Supplier",
				"3. Order From DodgyDavesGamesWarehouse.txt",
				"4. Order From ErinsLuxuryGameEmporium.txt",
				"5. Order From FrancescasWholesaleGames.txt",
				"Please enter a number between 1 and 5 inclusive."
				])
                .ThenInput("2\n")
                .CheckOutputContains([
				"Order From Default Supplier",
				"Current Order",
				"Delivery £0.00",
				"Total £0.00",
				"1. Cancel Order",
				"2. Add Catan £40.00 to Order",
				"3. Add Chess £24.00 to Order",
				"4. Add Monopoly £36.00 to Order",
				"5. Add Scrabble £26.00 to Order",
				"6. Add Sushi Go! £10.00 to Order",
				"7. Complete Order",
				"Please enter a number between 1 and 7 inclusive."
				])
                .ThenInput("5\n")
                .CheckOutputContains([
				"How many copies of Scrabble would you like to add?",
				"Please enter a number between 1 and 25 inclusive."
				])
                .ThenInput("5\n")
                .CheckOutputContains([
				"Order From Default Supplier",
				"Current Order",
				"Scrabble 5 units £130.00",
				"Delivery £15.00",
				"Total £145.00",
				"1. Cancel Order",
				"2. Add Catan £40.00 to Order",
				"3. Add Chess £24.00 to Order",
				"4. Add Monopoly £36.00 to Order",
				"5. Add Scrabble £26.00 to Order",
				"6. Add Sushi Go! £10.00 to Order",
				"7. Complete Order",
				"Please enter a number between 1 and 7 inclusive."
				])
                .ThenInput("6\n")
                .CheckOutputContains([
				"How many copies of Sushi Go! would you like to add?",
				"Please enter a number between 1 and 25 inclusive."
				])
                .ThenInput("8\n")
                .CheckOutputContains([
				"Order From Default Supplier",
				"Current Order",
				"Scrabble 5 units £130.00",
				"Sushi Go! 8 units £80.00",
				"Delivery £30.00",
				"Total £240.00",
				"1. Cancel Order",
				"2. Add Catan £40.00 to Order",
				"3. Add Chess £24.00 to Order",
				"4. Add Monopoly £36.00 to Order",
				"5. Add Scrabble £26.00 to Order",
				"6. Add Sushi Go! £10.00 to Order",
				"7. Complete Order",
				"Please enter a number between 1 and 7 inclusive."
				])
                .ThenInput("7\n")
                .CheckOutputContains([
				"Order completed: games added to stock.",
				"Order Games From Supplier",
				"1. Exit Menu",
				"2. Order From Default Supplier",
				"3. Order From DodgyDavesGamesWarehouse.txt",
				"4. Order From ErinsLuxuryGameEmporium.txt",
				"5. Order From FrancescasWholesaleGames.txt",
				"Please enter a number between 1 and 5 inclusive."
				])
                .ThenInput("1\n")
                .CheckOutputContains([
				"Go to Empty Shop",
				"Welcome to Empty Shop",
				"1. Exit Menu",
				"2. Set Prices of Games in Stock",
				"3. Order Games From Supplier",
				"4. Sell Games To Customer",
				"5. Membership Management",
				"6. Cafe Table Management",
				"7. View Business Reports",
				"8. Save Shop",
				"Please enter a number between 1 and 8 inclusive."
				])
                .ThenInput("2\n")
                .CheckOutputContains([
				"Set Prices of Games in Stock",
				"13 Games in Stock.",
				"1. Exit Menu",
				"2. Scrabble                                                  5      £150.00",
				"3. Sushi Go!                                                 8      £150.00",
				"Please enter a number between 1 and 3 inclusive."
				])
                .ThenInput("1\n")
                .CheckOutputContains([
				"Go to Empty Shop",
				"Welcome to Empty Shop",
				"1. Exit Menu",
				"2. Set Prices of Games in Stock",
				"3. Order Games From Supplier",
				"4. Sell Games To Customer",
				"5. Membership Management",
				"6. Cafe Table Management",
				"7. View Business Reports",
				"8. Save Shop",
				"Please enter a number between 1 and 8 inclusive."
				])
                .ThenInput("1\n")
                .CheckOutputContains([
				"Capstone Menu",
				"Empty Shop",
				"1. Exit Menu",
				"2. Empty Shop",
				"3. Default Shop",
				"4. Load Shop From SavedShop.txt",
				"Please enter a number between 1 and 4 inclusive."
				])
                .ThenInput("1\n")
                .CheckOutputContains([
				"Capstone Start Menu",
				"1. Exit Menu",
				"2. Tutorial Menu",
				"3. Capstone Menu",
				"Please enter a number between 1 and 3 inclusive."
				])
                .ThenInput("1\n")
                .ThenCheckFinished();
        }


        [Test]
        // In this test from the empty shop check the stock has 0 games, then start an order of 2 copies of monopoly and 3 copies of scrabble from the default supplier, then cancel order, then check stock still has 0 games.
        public void Test05_UsingTheEmptyShopStartOrderFromDefaultSupplierThenCancelOrder()
        {
            new TestHelper("In this test from the empty shop check the stock has 0 games, then start an order of 2 copies of monopoly and 3 copies of scrabble from the default supplier, then cancel order, then check stock still has 0 games.")
                .CheckOutputContains([
				"Capstone Start Menu",
				"1. Exit Menu",
				"2. Tutorial Menu",
				"3. Capstone Menu",
				"Please enter a number between 1 and 3 inclusive."
				])
                .ThenInput("3\n")
                .CheckOutputContains([
				"Capstone Menu",
				"Empty Shop",
				"1. Exit Menu",
				"2. Empty Shop",
				"3. Default Shop",
				"4. Load Shop From SavedShop.txt",
				"Please enter a number between 1 and 4 inclusive."
				])
                .ThenInput("2\n")
                .CheckOutputContains([
				"Go to Empty Shop",
				"Welcome to Empty Shop",
				"1. Exit Menu",
				"2. Set Prices of Games in Stock",
				"3. Order Games From Supplier",
				"4. Sell Games To Customer",
				"5. Membership Management",
				"6. Cafe Table Management",
				"7. View Business Reports",
				"8. Save Shop",
				"Please enter a number between 1 and 8 inclusive."
				])
                .ThenInput("2\n")
                .CheckOutputContains([
				"Set Prices of Games in Stock",
				"0 Games in Stock.",
				"1. Exit Menu",
				"Please enter a number between 1 and 1 inclusive."
				])
                .ThenInput("1\n")
                .CheckOutputContains([
				"Go to Empty Shop",
				"Welcome to Empty Shop",
				"1. Exit Menu",
				"2. Set Prices of Games in Stock",
				"3. Order Games From Supplier",
				"4. Sell Games To Customer",
				"5. Membership Management",
				"6. Cafe Table Management",
				"7. View Business Reports",
				"8. Save Shop",
				"Please enter a number between 1 and 8 inclusive."
				])
                .ThenInput("3\n")
                .CheckOutputContains([
				"Order Games From Supplier",
				"1. Exit Menu",
				"2. Order From Default Supplier",
				"3. Order From DodgyDavesGamesWarehouse.txt",
				"4. Order From ErinsLuxuryGameEmporium.txt",
				"5. Order From FrancescasWholesaleGames.txt",
				"Please enter a number between 1 and 5 inclusive."
				])
                .ThenInput("2\n")
                .CheckOutputContains([
				"Order From Default Supplier",
				"Current Order",
				"Delivery £0.00",
				"Total £0.00",
				"1. Cancel Order",
				"2. Add Catan £40.00 to Order",
				"3. Add Chess £24.00 to Order",
				"4. Add Monopoly £36.00 to Order",
				"5. Add Scrabble £26.00 to Order",
				"6. Add Sushi Go! £10.00 to Order",
				"7. Complete Order",
				"Please enter a number between 1 and 7 inclusive."
				])
                .ThenInput("4\n")
                .CheckOutputContains([
				"How many copies of Monopoly would you like to add?",
				"Please enter a number between 1 and 25 inclusive."
				])
                .ThenInput("2\n")
                .CheckOutputContains([
				"Order From Default Supplier",
				"Current Order",
				"Monopoly 2 units £72.00",
				"Delivery £15.00",
				"Total £87.00",
				"1. Cancel Order",
				"2. Add Catan £40.00 to Order",
				"3. Add Chess £24.00 to Order",
				"4. Add Monopoly £36.00 to Order",
				"5. Add Scrabble £26.00 to Order",
				"6. Add Sushi Go! £10.00 to Order",
				"7. Complete Order",
				"Please enter a number between 1 and 7 inclusive."
				])
                .ThenInput("5\n")
                .CheckOutputContains([
				"How many copies of Scrabble would you like to add?",
				"Please enter a number between 1 and 25 inclusive."
				])
                .ThenInput("3\n")
                .CheckOutputContains([
				"Order From Default Supplier",
				"Current Order",
				"Monopoly 2 units £72.00",
				"Scrabble 3 units £78.00",
				"Delivery £15.00",
				"Total £165.00",
				"1. Cancel Order",
				"2. Add Catan £40.00 to Order",
				"3. Add Chess £24.00 to Order",
				"4. Add Monopoly £36.00 to Order",
				"5. Add Scrabble £26.00 to Order",
				"6. Add Sushi Go! £10.00 to Order",
				"7. Complete Order",
				"Please enter a number between 1 and 7 inclusive."
				])
                .ThenInput("1\n")
                .CheckOutputContains([
				"Order Games From Supplier",
				"1. Exit Menu",
				"2. Order From Default Supplier",
				"3. Order From DodgyDavesGamesWarehouse.txt",
				"4. Order From ErinsLuxuryGameEmporium.txt",
				"5. Order From FrancescasWholesaleGames.txt",
				"Please enter a number between 1 and 5 inclusive."
				])
                .ThenInput("1\n")
                .CheckOutputContains([
				"Go to Empty Shop",
				"Welcome to Empty Shop",
				"1. Exit Menu",
				"2. Set Prices of Games in Stock",
				"3. Order Games From Supplier",
				"4. Sell Games To Customer",
				"5. Membership Management",
				"6. Cafe Table Management",
				"7. View Business Reports",
				"8. Save Shop",
				"Please enter a number between 1 and 8 inclusive."
				])
                .ThenInput("2\n")
                .CheckOutputContains([
				"Set Prices of Games in Stock",
				"0 Games in Stock.",
				"1. Exit Menu",
				"Please enter a number between 1 and 1 inclusive."
				])
                .ThenInput("1\n")
                .CheckOutputContains([
				"Go to Empty Shop",
				"Welcome to Empty Shop",
				"1. Exit Menu",
				"2. Set Prices of Games in Stock",
				"3. Order Games From Supplier",
				"4. Sell Games To Customer",
				"5. Membership Management",
				"6. Cafe Table Management",
				"7. View Business Reports",
				"8. Save Shop",
				"Please enter a number between 1 and 8 inclusive."
				])
                .ThenInput("1\n")
                .CheckOutputContains([
				"Capstone Menu",
				"Empty Shop",
				"1. Exit Menu",
				"2. Empty Shop",
				"3. Default Shop",
				"4. Load Shop From SavedShop.txt",
				"Please enter a number between 1 and 4 inclusive."
				])
                .ThenInput("1\n")
                .CheckOutputContains([
				"Capstone Start Menu",
				"1. Exit Menu",
				"2. Tutorial Menu",
				"3. Capstone Menu",
				"Please enter a number between 1 and 3 inclusive."
				])
                .ThenInput("1\n")
                .ThenCheckFinished();
        }


		[Test]
		// Using the empty shop order 5 copies of catan and 4 copies of chess, complete the order and check the stock. Then start another order from the default supplier, order 8 copies of sushi go! and 2 copies of chess. Complete the order and check the stock again.
		public void Test06_UsingEmptyShopBuyTwoSeparateOrdersFromTheDefaultSupplier()
		{
			new TestHelper("Using the empty shop order 5 copies of catan and 4 copies of chess, complete the order and check the stock. Then start another order from the default supplier, order 8 copies of sushi go! and 2 copies of chess. Complete the order and check the stock again.")
				.CheckOutputContains([
				"Capstone Start Menu",
				"1. Exit Menu",
				"2. Tutorial Menu",
				"3. Capstone Menu",
				"Please enter a number between 1 and 3 inclusive."
				])
				.ThenInput("3\n")
				.CheckOutputContains([
				"Capstone Menu",
				"Empty Shop",
				"1. Exit Menu",
				"2. Empty Shop",
				"3. Default Shop",
				"4. Load Shop From SavedShop.txt",
				"Please enter a number between 1 and 4 inclusive."
				])
				.ThenInput("2\n")
				.CheckOutputContains([
				"Go to Empty Shop",
				"Welcome to Empty Shop",
				"1. Exit Menu",
				"2. Set Prices of Games in Stock",
				"3. Order Games From Supplier",
				"4. Sell Games To Customer",
				"5. Membership Management",
				"6. Cafe Table Management",
				"7. View Business Reports",
				"8. Save Shop",
				"Please enter a number between 1 and 8 inclusive."
				])
				.ThenInput("3\n")
				.CheckOutputContains([
				"Order Games From Supplier",
				"1. Exit Menu",
				"2. Order From Default Supplier",
				"3. Order From DodgyDavesGamesWarehouse.txt",
				"4. Order From ErinsLuxuryGameEmporium.txt",
				"5. Order From FrancescasWholesaleGames.txt",
				"Please enter a number between 1 and 5 inclusive."
				])
				.ThenInput("2\n")
				.CheckOutputContains([
				"Order From Default Supplier",
				"Current Order",
				"Delivery £0.00",
				"Total £0.00",
				"1. Cancel Order",
				"2. Add Catan £40.00 to Order",
				"3. Add Chess £24.00 to Order",
				"4. Add Monopoly £36.00 to Order",
				"5. Add Scrabble £26.00 to Order",
				"6. Add Sushi Go! £10.00 to Order",
				"7. Complete Order",
				"Please enter a number between 1 and 7 inclusive."
				])
				.ThenInput("2\n")
				.CheckOutputContains([
				"How many copies of Catan would you like to add?",
				"Please enter a number between 1 and 25 inclusive."
				])
				.ThenInput("5\n")
				.CheckOutputContains([
				"Order From Default Supplier",
				"Current Order",
				"Catan 5 units £200.00",
				"Delivery £15.00",
				"Total £215.00",
				"1. Cancel Order",
				"2. Add Catan £40.00 to Order",
				"3. Add Chess £24.00 to Order",
				"4. Add Monopoly £36.00 to Order",
				"5. Add Scrabble £26.00 to Order",
				"6. Add Sushi Go! £10.00 to Order",
				"7. Complete Order",
				"Please enter a number between 1 and 7 inclusive."
				])
				.ThenInput("3\n")
				.CheckOutputContains([
				"How many copies of Chess would you like to add?",
				"Please enter a number between 1 and 25 inclusive."
				])
				.ThenInput("4\n")
				.CheckOutputContains([
				"Order From Default Supplier",
				"Current Order",
				"Catan 5 units £200.00",
				"Chess 4 units £96.00",
				"Delivery £15.00",
				"Total £311.00",
				"1. Cancel Order",
				"2. Add Catan £40.00 to Order",
				"3. Add Chess £24.00 to Order",
				"4. Add Monopoly £36.00 to Order",
				"5. Add Scrabble £26.00 to Order",
				"6. Add Sushi Go! £10.00 to Order",
				"7. Complete Order",
				"Please enter a number between 1 and 7 inclusive."
				])
				.ThenInput("7\n")
				.CheckOutputContains([
				"Order completed: games added to stock.",
				"Order Games From Supplier",
				"1. Exit Menu",
				"2. Order From Default Supplier",
				"3. Order From DodgyDavesGamesWarehouse.txt",
				"4. Order From ErinsLuxuryGameEmporium.txt",
				"5. Order From FrancescasWholesaleGames.txt",
				"Please enter a number between 1 and 5 inclusive."
				])
				.ThenInput("1\n")
				.CheckOutputContains([
				"Go to Empty Shop",
				"Welcome to Empty Shop",
				"1. Exit Menu",
				"2. Set Prices of Games in Stock",
				"3. Order Games From Supplier",
				"4. Sell Games To Customer",
				"5. Membership Management",
				"6. Cafe Table Management",
				"7. View Business Reports",
				"8. Save Shop",
				"Please enter a number between 1 and 8 inclusive."
				])
				.ThenInput("2\n")
				.CheckOutputContains([
				"Set Prices of Games in Stock",
				"9 Games in Stock.",
				"1. Exit Menu",
				"2. Catan                                                     5      £150.00",
				"3. Chess                                                     4      £150.00",
				"Please enter a number between 1 and 3 inclusive."
				])
				.ThenInput("1\n")
				.CheckOutputContains([
				"Go to Empty Shop",
				"Welcome to Empty Shop",
				"1. Exit Menu",
				"2. Set Prices of Games in Stock",
				"3. Order Games From Supplier",
				"4. Sell Games To Customer",
				"5. Membership Management",
				"6. Cafe Table Management",
				"7. View Business Reports",
				"8. Save Shop",
				"Please enter a number between 1 and 8 inclusive."
				])
				.ThenInput("3\n")
				.CheckOutputContains([
				"Order Games From Supplier",
				"1. Exit Menu",
				"2. Order From Default Supplier",
				"3. Order From DodgyDavesGamesWarehouse.txt",
				"4. Order From ErinsLuxuryGameEmporium.txt",
				"5. Order From FrancescasWholesaleGames.txt",
				"Please enter a number between 1 and 5 inclusive."
				])
				.ThenInput("2\n")
				.CheckOutputContains([
				"Order From Default Supplier",
				"Current Order",
				"Delivery £0.00",
				"Total £0.00",
				"1. Cancel Order",
				"2. Add Catan £40.00 to Order",
				"3. Add Chess £24.00 to Order",
				"4. Add Monopoly £36.00 to Order",
				"5. Add Scrabble £26.00 to Order",
				"6. Add Sushi Go! £10.00 to Order",
				"7. Complete Order",
				"Please enter a number between 1 and 7 inclusive."
				])
				.ThenInput("6\n")
				.CheckOutputContains([
				"How many copies of Sushi Go! would you like to add?",
				"Please enter a number between 1 and 25 inclusive."
				])
				.ThenInput("8\n")
				.CheckOutputContains([
				"Order From Default Supplier",
				"Current Order",
				"Sushi Go! 8 units £80.00",
				"Delivery £15.00",
				"Total £95.00",
				"1. Cancel Order",
				"2. Add Catan £40.00 to Order",
				"3. Add Chess £24.00 to Order",
				"4. Add Monopoly £36.00 to Order",
				"5. Add Scrabble £26.00 to Order",
				"6. Add Sushi Go! £10.00 to Order",
				"7. Complete Order",
				"Please enter a number between 1 and 7 inclusive."
				])
				.ThenInput("3\n")
				.CheckOutputContains([
				"How many copies of Chess would you like to add?",
				"Please enter a number between 1 and 25 inclusive."
				])
				.ThenInput("2\n")
				.CheckOutputContains([
				"Order From Default Supplier",
				"Current Order",
				"Sushi Go! 8 units £80.00",
				"Chess 2 units £48.00",
				"Delivery £15.00",
				"Total £143.00",
				"1. Cancel Order",
				"2. Add Catan £40.00 to Order",
				"3. Add Chess £24.00 to Order",
				"4. Add Monopoly £36.00 to Order",
				"5. Add Scrabble £26.00 to Order",
				"6. Add Sushi Go! £10.00 to Order",
				"7. Complete Order",
				"Please enter a number between 1 and 7 inclusive."
				])
				.ThenInput("7\n")
				.CheckOutputContains([
				"Order completed: games added to stock.",
				"Order Games From Supplier",
				"1. Exit Menu",
				"2. Order From Default Supplier",
				"3. Order From DodgyDavesGamesWarehouse.txt",
				"4. Order From ErinsLuxuryGameEmporium.txt",
				"5. Order From FrancescasWholesaleGames.txt",
				"Please enter a number between 1 and 5 inclusive."
				])
				.ThenInput("1\n")
				.CheckOutputContains([
				"Go to Empty Shop",
				"Welcome to Empty Shop",
				"1. Exit Menu",
				"2. Set Prices of Games in Stock",
				"3. Order Games From Supplier",
				"4. Sell Games To Customer",
				"5. Membership Management",
				"6. Cafe Table Management",
				"7. View Business Reports",
				"8. Save Shop",
				"Please enter a number between 1 and 8 inclusive."
				])
				.ThenInput("2\n")
				.CheckOutputContains([
				"Set Prices of Games in Stock",
				"19 Games in Stock.",
				"1. Exit Menu",
				"2. Catan                                                     5      £150.00",
				"3. Chess                                                     6      £150.00",
				"4. Sushi Go!                                                 8      £150.00",
				"Please enter a number between 1 and 4 inclusive."
				])
				.ThenInput("1\n")
				.CheckOutputContains([
				"Go to Empty Shop",
				"Welcome to Empty Shop",
				"1. Exit Menu",
				"2. Set Prices of Games in Stock",
				"3. Order Games From Supplier",
				"4. Sell Games To Customer",
				"5. Membership Management",
				"6. Cafe Table Management",
				"7. View Business Reports",
				"8. Save Shop",
				"Please enter a number between 1 and 8 inclusive."
				])
				.ThenInput("1\n")
				.CheckOutputContains([
				"Capstone Menu",
				"Empty Shop",
				"1. Exit Menu",
				"2. Empty Shop",
				"3. Default Shop",
				"4. Load Shop From SavedShop.txt",
				"Please enter a number between 1 and 4 inclusive."
				])
				.ThenInput("1\n")
				.CheckOutputContains([
				"Capstone Start Menu",
				"1. Exit Menu",
				"2. Tutorial Menu",
				"3. Capstone Menu",
				"Please enter a number between 1 and 3 inclusive."
				])
				.ThenInput("1\n")
				.ThenCheckFinished();
		}

		[Test]
        // In this test from the default shop check that stock has 23 games with the correct prices; 5 catan (£40.00), 4 chess (£25.00), 5 monopoly (£34.00), 4 scrabble(£22.00) and 5 sushi go! (£12.00)
        public void Test07_UsingTheDefaultShopCheckStartingStock()
        {
            new TestHelper("In this test from the default shop check that stock has 23 games with the correct prices; 5 catan (£40.00), 4 chess (£25.00), 5 monopoly (£34.00), 4 scrabble(£22.00) and 5 sushi go! (£12.00)")
                .CheckOutputContains([
				"Capstone Start Menu",
				"1. Exit Menu",
				"2. Tutorial Menu",
				"3. Capstone Menu",
				"Please enter a number between 1 and 3 inclusive."
				])
                .ThenInput("3\n")
                .CheckOutputContains([
				"Capstone Menu",
				"Empty Shop",
				"1. Exit Menu",
				"2. Empty Shop",
				"3. Default Shop",
				"4. Load Shop From SavedShop.txt",
				"Please enter a number between 1 and 4 inclusive."
				])
                .ThenInput("3\n")
                .CheckOutputContains([
				"Go to Default Shop",
				"Welcome to Default Shop",
				"1. Exit Menu",
				"2. Set Prices of Games in Stock",
				"3. Order Games From Supplier",
				"4. Sell Games To Customer",
				"5. Membership Management",
				"6. Cafe Table Management",
				"7. View Business Reports",
				"8. Save Shop",
				"Please enter a number between 1 and 8 inclusive."
				])
                .ThenInput("2\n")
                .CheckOutputContains([
				"Set Prices of Games in Stock",
				"23 Games in Stock.",
				"1. Exit Menu",
				"2. Catan                                                     5       £40.00",
				"3. Chess                                                     4       £25.00",
				"4. Monopoly                                                  5       £34.00",
				"5. Scrabble                                                  4       £22.00",
				"6. Sushi Go!                                                 5       £12.00",
				"Please enter a number between 1 and 6 inclusive."
				])
                .ThenInput("1\n")
                .CheckOutputContains([
				"Go to Default Shop",
				"Welcome to Default Shop",
				"1. Exit Menu",
				"2. Set Prices of Games in Stock",
				"3. Order Games From Supplier",
				"4. Sell Games To Customer",
				"5. Membership Management",
				"6. Cafe Table Management",
				"7. View Business Reports",
				"8. Save Shop",
				"Please enter a number between 1 and 8 inclusive."
				])
                .ThenInput("1\n")
                .CheckOutputContains([
				"Capstone Menu",
				"Empty Shop",
				"1. Exit Menu",
				"2. Empty Shop",
				"3. Default Shop",
				"4. Load Shop From SavedShop.txt",
				"Please enter a number between 1 and 4 inclusive."
				])
                .ThenInput("1\n")
                .CheckOutputContains([
				"Capstone Start Menu",
				"1. Exit Menu",
				"2. Tutorial Menu",
				"3. Capstone Menu",
				"Please enter a number between 1 and 3 inclusive."
				])
                .ThenInput("1\n")
                .ThenCheckFinished();
        }
        [Test]
        // In this test from the default shop check stock, then order 8 copies of sushi go! from the default supplier, then check stock again
        public void Test08_UsingTheDefaultShopCheckUserCanOrder8CopiesOfSushiGoFromTheDefaultSupplier()
        {
            new TestHelper("In this test from the default shop check stock, then order 8 copies of sushi go! from the default supplier, then check stock again")
                .CheckOutputContains([
				"Capstone Start Menu",
				"1. Exit Menu",
				"2. Tutorial Menu",
				"3. Capstone Menu",
				"Please enter a number between 1 and 3 inclusive."
				])
                .ThenInput("3\n")
                .CheckOutputContains([
				"Capstone Menu",
				"Empty Shop",
				"1. Exit Menu",
				"2. Empty Shop",
				"3. Default Shop",
				"4. Load Shop From SavedShop.txt",
				"Please enter a number between 1 and 4 inclusive."
				])
                .ThenInput("3\n")
                .CheckOutputContains([
				"Go to Default Shop",
				"Welcome to Default Shop",
				"1. Exit Menu",
				"2. Set Prices of Games in Stock",
				"3. Order Games From Supplier",
				"4. Sell Games To Customer",
				"5. Membership Management",
				"6. Cafe Table Management",
				"7. View Business Reports",
				"8. Save Shop",
				"Please enter a number between 1 and 8 inclusive."
				])
                .ThenInput("2\n")
                .CheckOutputContains([
				"Set Prices of Games in Stock",
				"23 Games in Stock.",
				"1. Exit Menu",
				"2. Catan                                                     5       £40.00",
				"3. Chess                                                     4       £25.00",
				"4. Monopoly                                                  5       £34.00",
				"5. Scrabble                                                  4       £22.00",
				"6. Sushi Go!                                                 5       £12.00",
				"Please enter a number between 1 and 6 inclusive."
				])
                .ThenInput("1\n")
                .CheckOutputContains([
				"Go to Default Shop",
				"Welcome to Default Shop",
				"1. Exit Menu",
				"2. Set Prices of Games in Stock",
				"3. Order Games From Supplier",
				"4. Sell Games To Customer",
				"5. Membership Management",
				"6. Cafe Table Management",
				"7. View Business Reports",
				"8. Save Shop",
				"Please enter a number between 1 and 8 inclusive."
				])
                .ThenInput("3\n")
                .CheckOutputContains([
				"Order Games From Supplier",
				"1. Exit Menu",
				"2. Order From Default Supplier",
				"3. Order From DodgyDavesGamesWarehouse.txt",
				"4. Order From ErinsLuxuryGameEmporium.txt",
				"5. Order From FrancescasWholesaleGames.txt",
				"Please enter a number between 1 and 5 inclusive."
				])
                .ThenInput("2\n")
                .CheckOutputContains([
				"Order From Default Supplier",
				"Current Order",
				"Delivery £0.00",
				"Total £0.00",
				"1. Cancel Order",
				"2. Add Catan £40.00 to Order",
				"3. Add Chess £24.00 to Order",
				"4. Add Monopoly £36.00 to Order",
				"5. Add Scrabble £26.00 to Order",
				"6. Add Sushi Go! £10.00 to Order",
				"7. Complete Order",
				"Please enter a number between 1 and 7 inclusive."
				])
                .ThenInput("6\n")
                .CheckOutputContains([
				"How many copies of Sushi Go! would you like to add?",
				"Please enter a number between 1 and 25 inclusive."
				])
                .ThenInput("8\n")
                .CheckOutputContains([
				"Order From Default Supplier",
				"Current Order",
				"Sushi Go! 8 units £80.00",
				"Delivery £15.00",
				"Total £95.00",
				"1. Cancel Order",
				"2. Add Catan £40.00 to Order",
				"3. Add Chess £24.00 to Order",
				"4. Add Monopoly £36.00 to Order",
				"5. Add Scrabble £26.00 to Order",
				"6. Add Sushi Go! £10.00 to Order",
				"7. Complete Order",
				"Please enter a number between 1 and 7 inclusive."
				])
                .ThenInput("7\n")
                .CheckOutputContains([
				"Order completed: games added to stock.",
				"Order Games From Supplier",
				"1. Exit Menu",
				"2. Order From Default Supplier",
				"3. Order From DodgyDavesGamesWarehouse.txt",
				"4. Order From ErinsLuxuryGameEmporium.txt",
				"5. Order From FrancescasWholesaleGames.txt",
				"Please enter a number between 1 and 5 inclusive."
				])
                .ThenInput("1\n")
                .CheckOutputContains([
				"Go to Default Shop",
				"Welcome to Default Shop",
				"1. Exit Menu",
				"2. Set Prices of Games in Stock",
				"3. Order Games From Supplier",
				"4. Sell Games To Customer",
				"5. Membership Management",
				"6. Cafe Table Management",
				"7. View Business Reports",
				"8. Save Shop",
				"Please enter a number between 1 and 8 inclusive."
				])
                .ThenInput("2\n")
                .CheckOutputContains([
				"Set Prices of Games in Stock",
				"31 Games in Stock.",
				"1. Exit Menu",
				"2. Catan                                                     5       £40.00",
				"3. Chess                                                     4       £25.00",
				"4. Monopoly                                                  5       £34.00",
				"5. Scrabble                                                  4       £22.00",
				"6. Sushi Go!                                                13       £12.00",
				"Please enter a number between 1 and 6 inclusive."
				])
                .ThenInput("1\n")
                .CheckOutputContains([
				"Go to Default Shop",
				"Welcome to Default Shop",
				"1. Exit Menu",
				"2. Set Prices of Games in Stock",
				"3. Order Games From Supplier",
				"4. Sell Games To Customer",
				"5. Membership Management",
				"6. Cafe Table Management",
				"7. View Business Reports",
				"8. Save Shop",
				"Please enter a number between 1 and 8 inclusive."
				])
                .ThenInput("1\n")
                .CheckOutputContains([
				"Capstone Menu",
				"Empty Shop",
				"1. Exit Menu",
				"2. Empty Shop",
				"3. Default Shop",
				"4. Load Shop From SavedShop.txt",
				"Please enter a number between 1 and 4 inclusive."
				])
                .ThenInput("1\n")
                .CheckOutputContains([
				"Capstone Start Menu",
				"1. Exit Menu",
				"2. Tutorial Menu",
				"3. Capstone Menu",
				"Please enter a number between 1 and 3 inclusive."
				])
                .ThenInput("1\n")
                .ThenCheckFinished();
        }


        [Test]
        // In this test from the default shop check game stock, then from the default supplier order three copies of scrabble and 7 copies of sushi go! then check stock
        public void Test09_UsingTheDefaultShopOrder3CopiesOfScrabbleAnd7CopiesOfSushiGo()
        {
            new TestHelper("In this test from the default shop check game stock, then from the default supplier order three copies of scrabble and 7 copies of sushi go! then check stock")
                .CheckOutputContains([
				"Capstone Start Menu",
				"1. Exit Menu",
				"2. Tutorial Menu",
				"3. Capstone Menu",
				"Please enter a number between 1 and 3 inclusive."
				])
                .ThenInput("3\n")
                .CheckOutputContains([
				"Capstone Menu",
				"Empty Shop",
				"1. Exit Menu",
				"2. Empty Shop",
				"3. Default Shop",
				"4. Load Shop From SavedShop.txt",
				"Please enter a number between 1 and 4 inclusive."
				])
                .ThenInput("3\n")
                .CheckOutputContains([
				"Go to Default Shop",
				"Welcome to Default Shop",
				"1. Exit Menu",
				"2. Set Prices of Games in Stock",
				"3. Order Games From Supplier",
				"4. Sell Games To Customer",
				"5. Membership Management",
				"6. Cafe Table Management",
				"7. View Business Reports",
				"8. Save Shop",
				"Please enter a number between 1 and 8 inclusive."
				])
                .ThenInput("2\n")
                .CheckOutputContains([
				"Set Prices of Games in Stock",
				"23 Games in Stock.",
				"1. Exit Menu",
				"2. Catan                                                     5       £40.00",
				"3. Chess                                                     4       £25.00",
				"4. Monopoly                                                  5       £34.00",
				"5. Scrabble                                                  4       £22.00",
				"6. Sushi Go!                                                 5       £12.00",
				"Please enter a number between 1 and 6 inclusive."
				])
                .ThenInput("1\n")
                .CheckOutputContains([
				"Go to Default Shop",
				"Welcome to Default Shop",
				"1. Exit Menu",
				"2. Set Prices of Games in Stock",
				"3. Order Games From Supplier",
				"4. Sell Games To Customer",
				"5. Membership Management",
				"6. Cafe Table Management",
				"7. View Business Reports",
				"8. Save Shop",
				"Please enter a number between 1 and 8 inclusive."
				])
                .ThenInput("3\n")
                .CheckOutputContains([
				"Order Games From Supplier",
				"1. Exit Menu",
				"2. Order From Default Supplier",
				"3. Order From DodgyDavesGamesWarehouse.txt",
				"4. Order From ErinsLuxuryGameEmporium.txt",
				"5. Order From FrancescasWholesaleGames.txt",
				"Please enter a number between 1 and 5 inclusive."
				])
                .ThenInput("2\n")
                .CheckOutputContains([
				"Order From Default Supplier",
				"Current Order",
				"Delivery £0.00",
				"Total £0.00",
				"1. Cancel Order",
				"2. Add Catan £40.00 to Order",
				"3. Add Chess £24.00 to Order",
				"4. Add Monopoly £36.00 to Order",
				"5. Add Scrabble £26.00 to Order",
				"6. Add Sushi Go! £10.00 to Order",
				"7. Complete Order",
				"Please enter a number between 1 and 7 inclusive."
				])
                .ThenInput("5\n")
                .CheckOutputContains([
				"How many copies of Scrabble would you like to add?",
				"Please enter a number between 1 and 25 inclusive."
				])
                .ThenInput("3\n")
                .CheckOutputContains([
				"Order From Default Supplier",
				"Current Order",
				"Scrabble 3 units £78.00",
				"Delivery £15.00",
				"Total £93.00",
				"1. Cancel Order",
				"2. Add Catan £40.00 to Order",
				"3. Add Chess £24.00 to Order",
				"4. Add Monopoly £36.00 to Order",
				"5. Add Scrabble £26.00 to Order",
				"6. Add Sushi Go! £10.00 to Order",
				"7. Complete Order",
				"Please enter a number between 1 and 7 inclusive."
				])
                .ThenInput("6\n")
                .CheckOutputContains([
				"How many copies of Sushi Go! would you like to add?",
				"Please enter a number between 1 and 25 inclusive."
				])
                .ThenInput("7\n")
                .CheckOutputContains([
				"Order From Default Supplier",
				"Current Order",
				"Scrabble 3 units £78.00",
				"Sushi Go! 7 units £70.00",
				"Delivery £15.00",
				"Total £163.00",
				"1. Cancel Order",
				"2. Add Catan £40.00 to Order",
				"3. Add Chess £24.00 to Order",
				"4. Add Monopoly £36.00 to Order",
				"5. Add Scrabble £26.00 to Order",
				"6. Add Sushi Go! £10.00 to Order",
				"7. Complete Order",
				"Please enter a number between 1 and 7 inclusive."
				])
                .ThenInput("7\n")
                .CheckOutputContains([
				"Order completed: games added to stock.",
				"Order Games From Supplier",
				"1. Exit Menu",
				"2. Order From Default Supplier",
				"3. Order From DodgyDavesGamesWarehouse.txt",
				"4. Order From ErinsLuxuryGameEmporium.txt",
				"5. Order From FrancescasWholesaleGames.txt",
				"Please enter a number between 1 and 5 inclusive."
				])
                .ThenInput("1\n")
                .CheckOutputContains([
				"Go to Default Shop",
				"Welcome to Default Shop",
				"1. Exit Menu",
				"2. Set Prices of Games in Stock",
				"3. Order Games From Supplier",
				"4. Sell Games To Customer",
				"5. Membership Management",
				"6. Cafe Table Management",
				"7. View Business Reports",
				"8. Save Shop",
				"Please enter a number between 1 and 8 inclusive."
				])
                .ThenInput("2\n")
                .CheckOutputContains([
				"Set Prices of Games in Stock",
				"33 Games in Stock.",
				"1. Exit Menu",
				"2. Catan                                                     5       £40.00",
				"3. Chess                                                     4       £25.00",
				"4. Monopoly                                                  5       £34.00",
				"5. Scrabble                                                  7       £22.00",
				"6. Sushi Go!                                                12       £12.00",
				"Please enter a number between 1 and 6 inclusive."
				])
                .ThenInput("1\n")
                .CheckOutputContains([
				"Go to Default Shop",
				"Welcome to Default Shop",
				"1. Exit Menu",
				"2. Set Prices of Games in Stock",
				"3. Order Games From Supplier",
				"4. Sell Games To Customer",
				"5. Membership Management",
				"6. Cafe Table Management",
				"7. View Business Reports",
				"8. Save Shop",
				"Please enter a number between 1 and 8 inclusive."
				])
                .ThenInput("1\n")
                .CheckOutputContains([
				"Capstone Menu",
				"Empty Shop",
				"1. Exit Menu",
				"2. Empty Shop",
				"3. Default Shop",
				"4. Load Shop From SavedShop.txt",
				"Please enter a number between 1 and 4 inclusive."
				])
                .ThenInput("1\n")
                .CheckOutputContains([
				"Capstone Start Menu",
				"1. Exit Menu",
				"2. Tutorial Menu",
				"3. Capstone Menu",
				"Please enter a number between 1 and 3 inclusive."
				])
                .ThenInput("1\n")
                .ThenCheckFinished();
        }


        [Test]
        // In this test using the default shop check the summary report, and the games stock, then from the default supplier order 5 copies of scrabble and 5 copies of monopoly, then check the games stock and the summary report
        public void Test10_UsingTheDefaultShopOrder5CopiesOfMonopolyAnd5CopiesOfScrabbleThenCheckSummaryReport()
        {
            new TestHelper("In this test using the default shop check the summary report, and the games stock, then from the default supplier order 5 copies of scrabble and 5 copies of monopoly, then check the games stock and the summary report")
                .CheckOutputContains([
				"Capstone Start Menu",
				"1. Exit Menu",
				"2. Tutorial Menu",
				"3. Capstone Menu",
				"Please enter a number between 1 and 3 inclusive."
				])
                .ThenInput("3\n")
                .CheckOutputContains([
				"Capstone Menu",
				"Empty Shop",
				"1. Exit Menu",
				"2. Empty Shop",
				"3. Default Shop",
				"4. Load Shop From SavedShop.txt",
				"Please enter a number between 1 and 4 inclusive."
				])
                .ThenInput("3\n")
                .CheckOutputContains([
				"Go to Default Shop",
				"Welcome to Default Shop",
				"1. Exit Menu",
				"2. Set Prices of Games in Stock",
				"3. Order Games From Supplier",
				"4. Sell Games To Customer",
				"5. Membership Management",
				"6. Cafe Table Management",
				"7. View Business Reports",
				"8. Save Shop",
				"Please enter a number between 1 and 8 inclusive."
				])
                .ThenInput("7\n")
                .CheckOutputContains([
				"View Business Reports",
				"1. Exit Menu",
				"2. View Business Summary Report",
				"3. View Purchases Report",
				"4. View Sales Report",
				"5. View Cafe Report",
				"Please enter a number between 1 and 5 inclusive."
				])
                .ThenInput("2\n")
                .CheckOutputContains([
				"Business Summary Report:",
				"Total Cost of Purchases: £851.00",
				"Total Value of Game Sales: £0.00",
				"Total Value of Cafe Sales: £75.00",
				"Total profit: -£776.00",
				"Total Current Stock Cost: £630.00",
				"Total Stock Value: £618.00",
				"Total Potential Revenue: £693.00",
				"Total Potential Profit: -£158.00",
				"Press enter to return to the previous menu."
				])
                .ThenInput("\n")
                .CheckOutputContains([
				"View Business Reports",
				"1. Exit Menu",
				"2. View Business Summary Report",
				"3. View Purchases Report",
				"4. View Sales Report",
				"5. View Cafe Report",
				"Please enter a number between 1 and 5 inclusive."
				])
                .ThenInput("1\n")
                .CheckOutputContains([
				"Go to Default Shop",
				"Welcome to Default Shop",
				"1. Exit Menu",
				"2. Set Prices of Games in Stock",
				"3. Order Games From Supplier",
				"4. Sell Games To Customer",
				"5. Membership Management",
				"6. Cafe Table Management",
				"7. View Business Reports",
				"8. Save Shop",
				"Please enter a number between 1 and 8 inclusive."
				])
                .ThenInput("2\n")
                .CheckOutputContains([
				"Set Prices of Games in Stock",
				"23 Games in Stock.",
				"1. Exit Menu",
				"2. Catan                                                     5       £40.00",
				"3. Chess                                                     4       £25.00",
				"4. Monopoly                                                  5       £34.00",
				"5. Scrabble                                                  4       £22.00",
				"6. Sushi Go!                                                 5       £12.00",
				"Please enter a number between 1 and 6 inclusive."
				])
                .ThenInput("1\n")
                .CheckOutputContains([
				"Go to Default Shop",
				"Welcome to Default Shop",
				"1. Exit Menu",
				"2. Set Prices of Games in Stock",
				"3. Order Games From Supplier",
				"4. Sell Games To Customer",
				"5. Membership Management",
				"6. Cafe Table Management",
				"7. View Business Reports",
				"8. Save Shop",
				"Please enter a number between 1 and 8 inclusive."
				])
                .ThenInput("3\n")
                .CheckOutputContains([
				"Order Games From Supplier",
				"1. Exit Menu",
				"2. Order From Default Supplier",
				"3. Order From DodgyDavesGamesWarehouse.txt",
				"4. Order From ErinsLuxuryGameEmporium.txt",
				"5. Order From FrancescasWholesaleGames.txt",
				"Please enter a number between 1 and 5 inclusive."
				])
                .ThenInput("2\n")
                .CheckOutputContains([
				"Order From Default Supplier",
				"Current Order",
				"Delivery £0.00",
				"Total £0.00",
				"1. Cancel Order",
				"2. Add Catan £40.00 to Order",
				"3. Add Chess £24.00 to Order",
				"4. Add Monopoly £36.00 to Order",
				"5. Add Scrabble £26.00 to Order",
				"6. Add Sushi Go! £10.00 to Order",
				"7. Complete Order",
				"Please enter a number between 1 and 7 inclusive."
				])
                .ThenInput("4\n")
                .CheckOutputContains([
				"How many copies of Monopoly would you like to add?",
				"Please enter a number between 1 and 25 inclusive."
				])
                .ThenInput("5\n")
                .CheckOutputContains([
				"Order From Default Supplier",
				"Current Order",
				"Monopoly 5 units £180.00",
				"Delivery £15.00",
				"Total £195.00",
				"1. Cancel Order",
				"2. Add Catan £40.00 to Order",
				"3. Add Chess £24.00 to Order",
				"4. Add Monopoly £36.00 to Order",
				"5. Add Scrabble £26.00 to Order",
				"6. Add Sushi Go! £10.00 to Order",
				"7. Complete Order",
				"Please enter a number between 1 and 7 inclusive."
				])
                .ThenInput("5\n")
                .CheckOutputContains([
				"How many copies of Scrabble would you like to add?",
				"Please enter a number between 1 and 25 inclusive."
				])
                .ThenInput("5\n")
                .CheckOutputContains([
				"Order From Default Supplier",
				"Current Order",
				"Monopoly 5 units £180.00",
				"Scrabble 5 units £130.00",
				"Delivery £15.00",
				"Total £325.00",
				"1. Cancel Order",
				"2. Add Catan £40.00 to Order",
				"3. Add Chess £24.00 to Order",
				"4. Add Monopoly £36.00 to Order",
				"5. Add Scrabble £26.00 to Order",
				"6. Add Sushi Go! £10.00 to Order",
				"7. Complete Order",
				"Please enter a number between 1 and 7 inclusive."
				])
                .ThenInput("7\n")
                .CheckOutputContains([
				"Order completed: games added to stock.",
				"Order Games From Supplier",
				"1. Exit Menu",
				"2. Order From Default Supplier",
				"3. Order From DodgyDavesGamesWarehouse.txt",
				"4. Order From ErinsLuxuryGameEmporium.txt",
				"5. Order From FrancescasWholesaleGames.txt",
				"Please enter a number between 1 and 5 inclusive."
				])
                .ThenInput("1\n")
                .CheckOutputContains([
				"Go to Default Shop",
				"Welcome to Default Shop",
				"1. Exit Menu",
				"2. Set Prices of Games in Stock",
				"3. Order Games From Supplier",
				"4. Sell Games To Customer",
				"5. Membership Management",
				"6. Cafe Table Management",
				"7. View Business Reports",
				"8. Save Shop",
				"Please enter a number between 1 and 8 inclusive."
				])
                .ThenInput("2\n")
                .CheckOutputContains([
				"Set Prices of Games in Stock",
				"33 Games in Stock.",
				"1. Exit Menu",
				"2. Catan                                                     5       £40.00",
				"3. Chess                                                     4       £25.00",
				"4. Monopoly                                                 10       £34.00",
				"5. Scrabble                                                  9       £22.00",
				"6. Sushi Go!                                                 5       £12.00",
				"Please enter a number between 1 and 6 inclusive."
				])
                .ThenInput("1\n")
                .CheckOutputContains([
				"Go to Default Shop",
				"Welcome to Default Shop",
				"1. Exit Menu",
				"2. Set Prices of Games in Stock",
				"3. Order Games From Supplier",
				"4. Sell Games To Customer",
				"5. Membership Management",
				"6. Cafe Table Management",
				"7. View Business Reports",
				"8. Save Shop",
				"Please enter a number between 1 and 8 inclusive."
				])
                .ThenInput("7\n")
                .CheckOutputContains([
				"View Business Reports",
				"1. Exit Menu",
				"2. View Business Summary Report",
				"3. View Purchases Report",
				"4. View Sales Report",
				"5. View Cafe Report",
				"Please enter a number between 1 and 5 inclusive."
				])
                .ThenInput("2\n")
                .CheckOutputContains([
				"Business Summary Report:",
				"Total Cost of Purchases: £1,176.00",
				"Total Value of Game Sales: £0.00",
				"Total Value of Cafe Sales: £75.00",
				"Total profit: -£1,101.00",
				"Total Current Stock Cost: £940.00",
				"Total Stock Value: £898.00",
				"Total Potential Revenue: £973.00",
				"Total Potential Profit: -£203.00",
				"Press enter to return to the previous menu."
				])
                .ThenInput("\n")
                .CheckOutputContains([
				"View Business Reports",
				"1. Exit Menu",
				"2. View Business Summary Report",
				"3. View Purchases Report",
				"4. View Sales Report",
				"5. View Cafe Report",
				"Please enter a number between 1 and 5 inclusive."
				])
                .ThenInput("1\n")
                .CheckOutputContains([
				"Go to Default Shop",
				"Welcome to Default Shop",
				"1. Exit Menu",
				"2. Set Prices of Games in Stock",
				"3. Order Games From Supplier",
				"4. Sell Games To Customer",
				"5. Membership Management",
				"6. Cafe Table Management",
				"7. View Business Reports",
				"8. Save Shop",
				"Please enter a number between 1 and 8 inclusive."
				])
                .ThenInput("1\n")
                .CheckOutputContains([
				"Capstone Menu",
				"Empty Shop",
				"1. Exit Menu",
				"2. Empty Shop",
				"3. Default Shop",
				"4. Load Shop From SavedShop.txt",
				"Please enter a number between 1 and 4 inclusive."
				])
                .ThenInput("1\n")
                .CheckOutputContains([
				"Capstone Start Menu",
				"1. Exit Menu",
				"2. Tutorial Menu",
				"3. Capstone Menu",
				"Please enter a number between 1 and 3 inclusive."
				])
                .ThenInput("1\n")
                .ThenCheckFinished();
        }


        [Test]
        // Using the empty shop, check there are no games in stock and check the summary report, then from the default supplier order 6 copies of Monopoly, then 4 copies of Scrabble, then check stock and summary report
        public void Test11_UsingTheEmptyShopCheckUserCanOrderSixCopiesOfMonoplyAndFourCopiesOfScrabble()
        {
            new TestHelper("Using the empty shop, check there are no games in stock and check the summary report, then from the default supplier order 6 copies of Monopoly, then 4 copies of Scrabble, then check stock and summary report")
                .CheckOutputContains([
				"Capstone Start Menu",
				"1. Exit Menu",
				"2. Tutorial Menu",
				"3. Capstone Menu",
				"Please enter a number between 1 and 3 inclusive."
				])
                .ThenInput("3\n")
                .CheckOutputContains([
				"Capstone Menu",
				"Empty Shop",
				"1. Exit Menu",
				"2. Empty Shop",
				"3. Default Shop",
				"4. Load Shop From SavedShop.txt",
				"Please enter a number between 1 and 4 inclusive."
				])
                .ThenInput("2\n")
                .CheckOutputContains([
				"Go to Empty Shop",
				"Welcome to Empty Shop",
				"1. Exit Menu",
				"2. Set Prices of Games in Stock",
				"3. Order Games From Supplier",
				"4. Sell Games To Customer",
				"5. Membership Management",
				"6. Cafe Table Management",
				"7. View Business Reports",
				"8. Save Shop",
				"Please enter a number between 1 and 8 inclusive."
				])
                .ThenInput("2\n")
                .CheckOutputContains([
				"Set Prices of Games in Stock",
				"0 Games in Stock.",
				"1. Exit Menu",
				"Please enter a number between 1 and 1 inclusive."
				])
                .ThenInput("1\n")
                .CheckOutputContains([
				"Go to Empty Shop",
				"Welcome to Empty Shop",
				"1. Exit Menu",
				"2. Set Prices of Games in Stock",
				"3. Order Games From Supplier",
				"4. Sell Games To Customer",
				"5. Membership Management",
				"6. Cafe Table Management",
				"7. View Business Reports",
				"8. Save Shop",
				"Please enter a number between 1 and 8 inclusive."
				])
                .ThenInput("7\n")
                .CheckOutputContains([
				"View Business Reports",
				"1. Exit Menu",
				"2. View Business Summary Report",
				"3. View Purchases Report",
				"4. View Sales Report",
				"5. View Cafe Report",
				"Please enter a number between 1 and 5 inclusive."
				])
                .ThenInput("2\n")
                .CheckOutputContains([
				"Business Summary Report:",
				"Total Cost of Purchases: £0.00",
				"Total Value of Game Sales: £0.00",
				"Total Value of Cafe Sales: £0.00",
				"Total Profit: £0.00",
				"Total Current Stock Cost: £0.00",
				"Total Stock Value: £0.00",
				"Total Potential Revenue: £0.00",
				"Total Potential Profit: £0.00",
				"Press enter to return to the previous menu."
				])
                .ThenInput("\n")
                .CheckOutputContains([
				"View Business Reports",
				"1. Exit Menu",
				"2. View Business Summary Report",
				"3. View Purchases Report",
				"4. View Sales Report",
				"5. View Cafe Report",
				"Please enter a number between 1 and 5 inclusive."
				])
                .ThenInput("1\n")
                .CheckOutputContains([
				"Go to Empty Shop",
				"Welcome to Empty Shop",
				"1. Exit Menu",
				"2. Set Prices of Games in Stock",
				"3. Order Games From Supplier",
				"4. Sell Games To Customer",
				"5. Membership Management",
				"6. Cafe Table Management",
				"7. View Business Reports",
				"8. Save Shop",
				"Please enter a number between 1 and 8 inclusive."
				])
                .ThenInput("3\n")
                .CheckOutputContains([
				"Order Games From Supplier",
				"1. Exit Menu",
				"2. Order From Default Supplier",
				"3. Order From DodgyDavesGamesWarehouse.txt",
				"4. Order From ErinsLuxuryGameEmporium.txt",
				"5. Order From FrancescasWholesaleGames.txt",
				"Please enter a number between 1 and 5 inclusive."
				])
                .ThenInput("2\n")
                .CheckOutputContains([
				"Order From Default Supplier",
				"Current Order",
				"Delivery £0.00",
				"Total £0.00",
				"1. Cancel Order",
				"2. Add Catan £40.00 to Order",
				"3. Add Chess £24.00 to Order",
				"4. Add Monopoly £36.00 to Order",
				"5. Add Scrabble £26.00 to Order",
				"6. Add Sushi Go! £10.00 to Order",
				"7. Complete Order",
				"Please enter a number between 1 and 7 inclusive."
				])
                .ThenInput("4\n")
                .CheckOutputContains([
				"How many copies of Monopoly would you like to add?",
				"Please enter a number between 1 and 25 inclusive."
				])
                .ThenInput("6\n")
                .CheckOutputContains([
				"Order From Default Supplier",
				"Current Order",
				"Monopoly 6 units £216.00",
				"Delivery £15.00",
				"Total £231.00",
				"1. Cancel Order",
				"2. Add Catan £40.00 to Order",
				"3. Add Chess £24.00 to Order",
				"4. Add Monopoly £36.00 to Order",
				"5. Add Scrabble £26.00 to Order",
				"6. Add Sushi Go! £10.00 to Order",
				"7. Complete Order",
				"Please enter a number between 1 and 7 inclusive."
				])
                .ThenInput("5\n")
                .CheckOutputContains([
				"How many copies of Scrabble would you like to add?",
				"Please enter a number between 1 and 25 inclusive."
				])
                .ThenInput("4\n")
                .CheckOutputContains([
				"Order From Default Supplier",
				"Current Order",
				"Monopoly 6 units £216.00",
				"Scrabble 4 units £104.00",
				"Delivery £15.00",
				"Total £335.00",
				"1. Cancel Order",
				"2. Add Catan £40.00 to Order",
				"3. Add Chess £24.00 to Order",
				"4. Add Monopoly £36.00 to Order",
				"5. Add Scrabble £26.00 to Order",
				"6. Add Sushi Go! £10.00 to Order",
				"7. Complete Order",
				"Please enter a number between 1 and 7 inclusive."
				])
                .ThenInput("7\n")
                .CheckOutputContains([
				"Order completed: games added to stock.",
				"Order Games From Supplier",
				"1. Exit Menu",
				"2. Order From Default Supplier",
				"3. Order From DodgyDavesGamesWarehouse.txt",
				"4. Order From ErinsLuxuryGameEmporium.txt",
				"5. Order From FrancescasWholesaleGames.txt",
				"Please enter a number between 1 and 5 inclusive."
				])
                .ThenInput("1\n")
                .CheckOutputContains([
				"Go to Empty Shop",
				"Welcome to Empty Shop",
				"1. Exit Menu",
				"2. Set Prices of Games in Stock",
				"3. Order Games From Supplier",
				"4. Sell Games To Customer",
				"5. Membership Management",
				"6. Cafe Table Management",
				"7. View Business Reports",
				"8. Save Shop",
				"Please enter a number between 1 and 8 inclusive."
				])
                .ThenInput("2\n")
                .CheckOutputContains([
				"Set Prices of Games in Stock",
				"10 Games in Stock.",
				"1. Exit Menu",
				"2. Monopoly                                                  6      £150.00",
				"3. Scrabble                                                  4      £150.00",
				"Please enter a number between 1 and 3 inclusive."
				])
                .ThenInput("1\n")
                .CheckOutputContains([
				"Go to Empty Shop",
				"Welcome to Empty Shop",
				"1. Exit Menu",
				"2. Set Prices of Games in Stock",
				"3. Order Games From Supplier",
				"4. Sell Games To Customer",
				"5. Membership Management",
				"6. Cafe Table Management",
				"7. View Business Reports",
				"8. Save Shop",
				"Please enter a number between 1 and 8 inclusive."
				])
                .ThenInput("7\n")
                .CheckOutputContains([
				"View Business Reports",
				"1. Exit Menu",
				"2. View Business Summary Report",
				"3. View Purchases Report",
				"4. View Sales Report",
				"5. View Cafe Report",
				"Please enter a number between 1 and 5 inclusive."
				])
                .ThenInput("2\n")
                .CheckOutputContains([
				"Business Summary Report:",
				"Total Cost of Purchases: £335.00",
				"Total Value of Game Sales: £0.00",
				"Total Value of Cafe Sales: £0.00",
				"Total Profit: -£335.00",
				"Total Current Stock Cost: £320.00",
				"Total Stock Value: £1,500.00",
				"Total Potential Revenue: £1,500.00",
				"Total Potential Profit: £1,165.00",
				"Press enter to return to the previous menu."
				])
                .ThenInput("\n")
                .CheckOutputContains([
				"View Business Reports",
				"1. Exit Menu",
				"2. View Business Summary Report",
				"3. View Purchases Report",
				"4. View Sales Report",
				"5. View Cafe Report",
				"Please enter a number between 1 and 5 inclusive."
				])
                .ThenInput("1\n")
                .CheckOutputContains([
				"Go to Empty Shop",
				"Welcome to Empty Shop",
				"1. Exit Menu",
				"2. Set Prices of Games in Stock",
				"3. Order Games From Supplier",
				"4. Sell Games To Customer",
				"5. Membership Management",
				"6. Cafe Table Management",
				"7. View Business Reports",
				"8. Save Shop",
				"Please enter a number between 1 and 8 inclusive."
				])
                .ThenInput("1\n")
                .CheckOutputContains([
				"Capstone Menu",
				"Empty Shop",
				"1. Exit Menu",
				"2. Empty Shop",
				"3. Default Shop",
				"4. Load Shop From SavedShop.txt",
				"Please enter a number between 1 and 4 inclusive."
				])
                .ThenInput("1\n")
                .CheckOutputContains([
				"Capstone Start Menu",
				"1. Exit Menu",
				"2. Tutorial Menu",
				"3. Capstone Menu",
				"Please enter a number between 1 and 3 inclusive."
				])
                .ThenInput("1\n")
                .ThenCheckFinished();
        }

        [Test]
        // In this test load an empty shop, check the stock and summary report, then order ten copies of chess, five copies of catan and five copies of dobble from Dodgy Dave - then check stock and summary reports
        public void Test12_UsingEmptyShopTestCanBuy10CopiesOfChess5CopiesOfCatanAnd5CopiesOfDobbleFromDodgyDave()
        {
            new TestHelper("In this test load an empty shop, check the stock and summary report, then order ten copies of chess, five copies of catan and five copies of dobble from Dodgy Dave - then check stock and summary reports")
                .CheckOutputContains([
				"Capstone Start Menu",
				"1. Exit Menu",
				"2. Tutorial Menu",
				"3. Capstone Menu",
				"Please enter a number between 1 and 3 inclusive."
				])
                .ThenInput("3\n")
                .CheckOutputContains([
				"Capstone Menu",
				"Empty Shop",
				"1. Exit Menu",
				"2. Empty Shop",
				"3. Default Shop",
				"4. Load Shop From SavedShop.txt",
				"Please enter a number between 1 and 4 inclusive."
				])
                .ThenInput("2\n")
                .CheckOutputContains([
				"Go to Empty Shop",
				"Welcome to Empty Shop",
				"1. Exit Menu",
				"2. Set Prices of Games in Stock",
				"3. Order Games From Supplier",
				"4. Sell Games To Customer",
				"5. Membership Management",
				"6. Cafe Table Management",
				"7. View Business Reports",
				"8. Save Shop",
				"Please enter a number between 1 and 8 inclusive."
				])
                .ThenInput("2\n")
                .CheckOutputContains([
				"Set Prices of Games in Stock",
				"0 Games in Stock.",
				"1. Exit Menu",
				"Please enter a number between 1 and 1 inclusive."
				])
                .ThenInput("1\n")
                .CheckOutputContains([
				"Go to Empty Shop",
				"Welcome to Empty Shop",
				"1. Exit Menu",
				"2. Set Prices of Games in Stock",
				"3. Order Games From Supplier",
				"4. Sell Games To Customer",
				"5. Membership Management",
				"6. Cafe Table Management",
				"7. View Business Reports",
				"8. Save Shop",
				"Please enter a number between 1 and 8 inclusive."
				])
                .ThenInput("7\n")
                .CheckOutputContains([
				"View Business Reports",
				"1. Exit Menu",
				"2. View Business Summary Report",
				"3. View Purchases Report",
				"4. View Sales Report",
				"5. View Cafe Report",
				"Please enter a number between 1 and 5 inclusive."
				])
                .ThenInput("2\n")
                .CheckOutputContains([
				"Business Summary Report:",
				"Total Cost of Purchases: £0.00",
				"Total Value of Game Sales: £0.00",
				"Total Value of Cafe Sales: £0.00",
				"Total Profit: £0.00",
				"Total Current Stock Cost: £0.00",
				"Total Stock Value: £0.00",
				"Total Potential Revenue: £0.00",
				"Total Potential Profit: £0.00",
				"Press enter to return to the previous menu."
				])
                .ThenInput("\n")
                .CheckOutputContains([
				"View Business Reports",
				"1. Exit Menu",
				"2. View Business Summary Report",
				"3. View Purchases Report",
				"4. View Sales Report",
				"5. View Cafe Report",
				"Please enter a number between 1 and 5 inclusive."
				])
                .ThenInput("1\n")
                .CheckOutputContains([
				"Go to Empty Shop",
				"Welcome to Empty Shop",
				"1. Exit Menu",
				"2. Set Prices of Games in Stock",
				"3. Order Games From Supplier",
				"4. Sell Games To Customer",
				"5. Membership Management",
				"6. Cafe Table Management",
				"7. View Business Reports",
				"8. Save Shop",
				"Please enter a number between 1 and 8 inclusive."
				])
                .ThenInput("3\n")
                .CheckOutputContains([
				"Order Games From Supplier",
				"1. Exit Menu",
				"2. Order From Default Supplier",
				"3. Order From DodgyDavesGamesWarehouse.txt",
				"4. Order From ErinsLuxuryGameEmporium.txt",
				"5. Order From FrancescasWholesaleGames.txt",
				"Please enter a number between 1 and 5 inclusive."
				])
                .ThenInput("3\n")
                .CheckOutputContains([
				"Order From DodgyDavesGamesWarehouse.txt",
				"Current Order",
				"Delivery £0.00",
				"Total £0.00",
				"1. Cancel Order",
				"2. Add Battleship £11.00 to Order",
				"3. Add Carcassonne £21.50 to Order",
				"4. Add Catan £28.00 to Order",
				"5. Add Chess £28.00 to Order",
				"6. Add Cluedo £15.00 to Order",
				"7. Add Codenames £12.50 to Order",
				"8. Add Connect Four £8.00 to Order",
				"9. Add Dobble £7.99 to Order",
				"10. Add Guess Who £9.50 to Order",
				"11. Add Jaipur £13.50 to Order",
				"12. Add Monopoly £25.00 to Order",
				"13. Add Pandemic £23.00 to Order",
				"14. Add Risk £20.00 to Order",
				"15. Add Scrabble £30.00 to Order",
				"16. Add Ticket to Ride £24.00 to Order",
				"17. Add Uno £4.99 to Order",
				"18. Complete Order",
				"Please enter a number between 1 and 18 inclusive."
				])
                .ThenInput("5\n")
                .CheckOutputContains([
				"How many copies of Chess would you like to add?",
				"Please enter a number between 1 and 25 inclusive."
				])
                .ThenInput("10\n")
                .CheckOutputContains([
				"Order From DodgyDavesGamesWarehouse.txt",
				"Current Order",
				"Chess 10 units £280.00",
				"Delivery £15.00",
				"Total £295.00",
				"1. Cancel Order",
				"2. Add Battleship £11.00 to Order",
				"3. Add Carcassonne £21.50 to Order",
				"4. Add Catan £28.00 to Order",
				"5. Add Chess £28.00 to Order",
				"6. Add Cluedo £15.00 to Order",
				"7. Add Codenames £12.50 to Order",
				"8. Add Connect Four £8.00 to Order",
				"9. Add Dobble £7.99 to Order",
				"10. Add Guess Who £9.50 to Order",
				"11. Add Jaipur £13.50 to Order",
				"12. Add Monopoly £25.00 to Order",
				"13. Add Pandemic £23.00 to Order",
				"14. Add Risk £20.00 to Order",
				"15. Add Scrabble £30.00 to Order",
				"16. Add Ticket to Ride £24.00 to Order",
				"17. Add Uno £4.99 to Order",
				"18. Complete Order",
				"Please enter a number between 1 and 18 inclusive."
				])
                .ThenInput("4\n")
                .CheckOutputContains([
				"How many copies of Catan would you like to add?",
				"Please enter a number between 1 and 25 inclusive."
				])
                .ThenInput("5\n")
                .CheckOutputContains([
				"Order From DodgyDavesGamesWarehouse.txt",
				"Current Order",
				"Chess 10 units £280.00",
				"Catan 5 units £140.00",
				"Delivery £30.00",
				"Total £450.00",
				"1. Cancel Order",
				"2. Add Battleship £11.00 to Order",
				"3. Add Carcassonne £21.50 to Order",
				"4. Add Catan £28.00 to Order",
				"5. Add Chess £28.00 to Order",
				"6. Add Cluedo £15.00 to Order",
				"7. Add Codenames £12.50 to Order",
				"8. Add Connect Four £8.00 to Order",
				"9. Add Dobble £7.99 to Order",
				"10. Add Guess Who £9.50 to Order",
				"11. Add Jaipur £13.50 to Order",
				"12. Add Monopoly £25.00 to Order",
				"13. Add Pandemic £23.00 to Order",
				"14. Add Risk £20.00 to Order",
				"15. Add Scrabble £30.00 to Order",
				"16. Add Ticket to Ride £24.00 to Order",
				"17. Add Uno £4.99 to Order",
				"18. Complete Order",
				"Please enter a number between 1 and 18 inclusive."
				])
                .ThenInput("9\n")
                .CheckOutputContains([
				"How many copies of Dobble would you like to add?",
				"Please enter a number between 1 and 25 inclusive."
				])
                .ThenInput("5\n")
                .CheckOutputContains([
				"Order From DodgyDavesGamesWarehouse.txt",
				"Current Order",
				"Chess 10 units £280.00",
				"Catan 5 units £140.00",
				"Dobble 5 units £39.95",
				"Delivery £30.00",
				"Total £489.95",
				"1. Cancel Order",
				"2. Add Battleship £11.00 to Order",
				"3. Add Carcassonne £21.50 to Order",
				"4. Add Catan £28.00 to Order",
				"5. Add Chess £28.00 to Order",
				"6. Add Cluedo £15.00 to Order",
				"7. Add Codenames £12.50 to Order",
				"8. Add Connect Four £8.00 to Order",
				"9. Add Dobble £7.99 to Order",
				"10. Add Guess Who £9.50 to Order",
				"11. Add Jaipur £13.50 to Order",
				"12. Add Monopoly £25.00 to Order",
				"13. Add Pandemic £23.00 to Order",
				"14. Add Risk £20.00 to Order",
				"15. Add Scrabble £30.00 to Order",
				"16. Add Ticket to Ride £24.00 to Order",
				"17. Add Uno £4.99 to Order",
				"18. Complete Order",
				"Please enter a number between 1 and 18 inclusive."
				])
                .ThenInput("18\n")
                .CheckOutputContains([
				"Order completed: games added to stock.",
				"Order Games From Supplier",
				"1. Exit Menu",
				"2. Order From Default Supplier",
				"3. Order From DodgyDavesGamesWarehouse.txt",
				"4. Order From ErinsLuxuryGameEmporium.txt",
				"5. Order From FrancescasWholesaleGames.txt",
				"Please enter a number between 1 and 5 inclusive."
				])
                .ThenInput("1\n")
                .CheckOutputContains([
				"Go to Empty Shop",
				"Welcome to Empty Shop",
				"1. Exit Menu",
				"2. Set Prices of Games in Stock",
				"3. Order Games From Supplier",
				"4. Sell Games To Customer",
				"5. Membership Management",
				"6. Cafe Table Management",
				"7. View Business Reports",
				"8. Save Shop",
				"Please enter a number between 1 and 8 inclusive."
				])
                .ThenInput("2\n")
                .CheckOutputContains([
				"Set Prices of Games in Stock",
				"20 Games in Stock.",
				"1. Exit Menu",
				"2. Catan                                                     5      £150.00",
				"3. Chess                                                    10      £150.00",
				"4. Dobble                                                    5      £150.00",
				"Please enter a number between 1 and 4 inclusive."
				])
                .ThenInput("1\n")
                .CheckOutputContains([
				"Go to Empty Shop",
				"Welcome to Empty Shop",
				"1. Exit Menu",
				"2. Set Prices of Games in Stock",
				"3. Order Games From Supplier",
				"4. Sell Games To Customer",
				"5. Membership Management",
				"6. Cafe Table Management",
				"7. View Business Reports",
				"8. Save Shop",
				"Please enter a number between 1 and 8 inclusive."
				])
                .ThenInput("7\n")
                .CheckOutputContains([
				"View Business Reports",
				"1. Exit Menu",
				"2. View Business Summary Report",
				"3. View Purchases Report",
				"4. View Sales Report",
				"5. View Cafe Report",
				"Please enter a number between 1 and 5 inclusive."
				])
                .ThenInput("2\n")
                .CheckOutputContains([
				"Business Summary Report:",
				"Total Cost of Purchases: £489.95",
				"Total Value of Game Sales: £0.00",
				"Total Value of Cafe Sales: £0.00",
				"Total Profit: -£489.95",
				"Total Current Stock Cost: £459.95",
				"Total Stock Value: £3,000.00",
				"Total Potential Revenue: £3,000.00",
				"Total Potential Profit: £2,510.05",
				"Press enter to return to the previous menu."
				])
                .ThenInput("\n")
                .CheckOutputContains([
				"View Business Reports",
				"1. Exit Menu",
				"2. View Business Summary Report",
				"3. View Purchases Report",
				"4. View Sales Report",
				"5. View Cafe Report",
				"Please enter a number between 1 and 5 inclusive."
				])
                .ThenInput("1\n")
                .CheckOutputContains([
				"Go to Empty Shop",
				"Welcome to Empty Shop",
				"1. Exit Menu",
				"2. Set Prices of Games in Stock",
				"3. Order Games From Supplier",
				"4. Sell Games To Customer",
				"5. Membership Management",
				"6. Cafe Table Management",
				"7. View Business Reports",
				"8. Save Shop",
				"Please enter a number between 1 and 8 inclusive."
				])
                .ThenInput("1\n")
                .CheckOutputContains([
				"Capstone Menu",
				"Empty Shop",
				"1. Exit Menu",
				"2. Empty Shop",
				"3. Default Shop",
				"4. Load Shop From SavedShop.txt",
				"Please enter a number between 1 and 4 inclusive."
				])
                .ThenInput("1\n")
                .CheckOutputContains([
				"Capstone Start Menu",
				"1. Exit Menu",
				"2. Tutorial Menu",
				"3. Capstone Menu",
				"Please enter a number between 1 and 3 inclusive."
				])
                .ThenInput("1\n")
                .ThenCheckFinished();
        }


        [Test]
        // In this test load the defaul shop and check purchases report, then order ten copies of Azul and 5 copies of Wingspan from Erin's Luxury games, then check purchases report
        public void Test13_UsingTheDefaultShopOrderTenCopiesOfAzulAnd5CopiesOfWingspanFromErinsLuxuryGames()
        {
            new TestHelper("In this test load the defaul shop and check purchases report, then order ten copies of Azul and 5 copies of Wingspan from Erin's Luxury games, then check purchases report")
                .CheckOutputContains([
				"Capstone Start Menu",
				"1. Exit Menu",
				"2. Tutorial Menu",
				"3. Capstone Menu",
				"Please enter a number between 1 and 3 inclusive."
				])
                .ThenInput("3\n")
                .CheckOutputContains([
				"Capstone Menu",
				"Empty Shop",
				"1. Exit Menu",
				"2. Empty Shop",
				"3. Default Shop",
				"4. Load Shop From SavedShop.txt",
				"Please enter a number between 1 and 4 inclusive."
				])
                .ThenInput("3\n")
                .CheckOutputContains([
				"Go to Default Shop",
				"Welcome to Default Shop",
				"1. Exit Menu",
				"2. Set Prices of Games in Stock",
				"3. Order Games From Supplier",
				"4. Sell Games To Customer",
				"5. Membership Management",
				"6. Cafe Table Management",
				"7. View Business Reports",
				"8. Save Shop",
				"Please enter a number between 1 and 8 inclusive."
				])
                .ThenInput("7\n")
                .CheckOutputContains([
				"View Business Reports",
				"1. Exit Menu",
				"2. View Business Summary Report",
				"3. View Purchases Report",
				"4. View Sales Report",
				"5. View Cafe Report",
				"Please enter a number between 1 and 5 inclusive."
				])
                .ThenInput("2\n")
                .CheckOutputContains([
				"Business Summary Report:",
				"Total Cost of Purchases: £851.00",
				"Total Value of Game Sales: £0.00",
				"Total Value of Cafe Sales: £75.00",
				"Total Profit: -£776.00",
				"Total Current Stock Cost: £630.00",
				"Total Stock Value: £618.00",
				"Total Potential Revenue: £693.00",
				"Total Potential Profit: -£158.00",
				"Press enter to return to the previous menu."
				])
                .ThenInput("\n")
                .CheckOutputContains([
				"View Business Reports",
				"1. Exit Menu",
				"2. View Business Summary Report",
				"3. View Purchases Report",
				"4. View Sales Report",
				"5. View Cafe Report",
				"Please enter a number between 1 and 5 inclusive."
				])
                .ThenInput("1\n")
                .CheckOutputContains([
				"Go to Default Shop",
				"Welcome to Default Shop",
				"1. Exit Menu",
				"2. Set Prices of Games in Stock",
				"3. Order Games From Supplier",
				"4. Sell Games To Customer",
				"5. Membership Management",
				"6. Cafe Table Management",
				"7. View Business Reports",
				"8. Save Shop",
				"Please enter a number between 1 and 8 inclusive."
				])
                .ThenInput("3\n")
                .CheckOutputContains([
				"Order Games From Supplier",
				"1. Exit Menu",
				"2. Order From Default Supplier",
				"3. Order From DodgyDavesGamesWarehouse.txt",
				"4. Order From ErinsLuxuryGameEmporium.txt",
				"5. Order From FrancescasWholesaleGames.txt",
				"Please enter a number between 1 and 5 inclusive."
				])
                .ThenInput("4\n")
                .CheckOutputContains([
				"Order From ErinsLuxuryGameEmporium.txt",
				"Current Order",
				"Delivery £0.00",
				"Total £0.00",
				"1. Cancel Order",
				"2. Add 7 Wonders Duel £15.00 to Order",
				"3. Add Azul £22.00 to Order",
				"4. Add Calico £28.00 to Order",
				"5. Add Cascadia £24.50 to Order",
				"6. Add Codenames Duet £14.50 to Order",
				"7. Add Dixit £25.00 to Order",
				"8. Add Everdell £36.50 to Order",
				"9. Add Hanabi £10.50 to Order",
				"10. Add Hive £17.00 to Order",
				"11. Add Jaipur £14.25 to Order",
				"12. Add Kingdomino £16.00 to Order",
				"13. Add Lost Cities £13.50 to Order",
				"14. Add Love Letter £4.00 to Order",
				"15. Add Meadow £31.00 to Order",
				"16. Add Parks £29.99 to Order",
				"17. Add Patchwork £18.50 to Order",
				"18. Add Photosynthesis £27.00 to Order",
				"19. Add Point Salad £12.75 to Order",
				"20. Add Sagrada £21.00 to Order",
				"21. Add Santorini £21.50 to Order",
				"22. Add Splendor £20.00 to Order",
				"23. Add Sushi Go! £6.00 to Order",
				"24. Add Takenoko £23.50 to Order",
				"25. Add The Crew £13.25 to Order",
				"26. Add Wingspan £28.00 to Order",
				"27. Complete Order",
				"Please enter a number between 1 and 27 inclusive."
				])
                .ThenInput("3\n")
                .CheckOutputContains([
				"How many copies of Azul would you like to add?",
				"Please enter a number between 1 and 25 inclusive."
				])
                .ThenInput("10\n")
                .CheckOutputContains([
				"Order From ErinsLuxuryGameEmporium.txt",
				"Current Order",
				"Azul 10 units £220.00",
				"Delivery £30.00",
				"Total £250.00",
				"1. Cancel Order",
				"2. Add 7 Wonders Duel £15.00 to Order",
				"3. Add Azul £22.00 to Order",
				"4. Add Calico £28.00 to Order",
				"5. Add Cascadia £24.50 to Order",
				"6. Add Codenames Duet £14.50 to Order",
				"7. Add Dixit £25.00 to Order",
				"8. Add Everdell £36.50 to Order",
				"9. Add Hanabi £10.50 to Order",
				"10. Add Hive £17.00 to Order",
				"11. Add Jaipur £14.25 to Order",
				"12. Add Kingdomino £16.00 to Order",
				"13. Add Lost Cities £13.50 to Order",
				"14. Add Love Letter £4.00 to Order",
				"15. Add Meadow £31.00 to Order",
				"16. Add Parks £29.99 to Order",
				"17. Add Patchwork £18.50 to Order",
				"18. Add Photosynthesis £27.00 to Order",
				"19. Add Point Salad £12.75 to Order",
				"20. Add Sagrada £21.00 to Order",
				"21. Add Santorini £21.50 to Order",
				"22. Add Splendor £20.00 to Order",
				"23. Add Sushi Go! £6.00 to Order",
				"24. Add Takenoko £23.50 to Order",
				"25. Add The Crew £13.25 to Order",
				"26. Add Wingspan £28.00 to Order",
				"27. Complete Order",
				"Please enter a number between 1 and 27 inclusive."
				])
                .ThenInput("26\n")
                .CheckOutputContains([
				"How many copies of Wingspan would you like to add?",
				"Please enter a number between 1 and 25 inclusive."
				])
                .ThenInput("5\n")
                .CheckOutputContains([
				"Order From ErinsLuxuryGameEmporium.txt",
				"Current Order",
				"Azul 10 units £220.00",
				"Wingspan 5 units £140.00",
				"Delivery £30.00",
				"Total £390.00",
				"1. Cancel Order",
				"2. Add 7 Wonders Duel £15.00 to Order",
				"3. Add Azul £22.00 to Order",
				"4. Add Calico £28.00 to Order",
				"5. Add Cascadia £24.50 to Order",
				"6. Add Codenames Duet £14.50 to Order",
				"7. Add Dixit £25.00 to Order",
				"8. Add Everdell £36.50 to Order",
				"9. Add Hanabi £10.50 to Order",
				"10. Add Hive £17.00 to Order",
				"11. Add Jaipur £14.25 to Order",
				"12. Add Kingdomino £16.00 to Order",
				"13. Add Lost Cities £13.50 to Order",
				"14. Add Love Letter £4.00 to Order",
				"15. Add Meadow £31.00 to Order",
				"16. Add Parks £29.99 to Order",
				"17. Add Patchwork £18.50 to Order",
				"18. Add Photosynthesis £27.00 to Order",
				"19. Add Point Salad £12.75 to Order",
				"20. Add Sagrada £21.00 to Order",
				"21. Add Santorini £21.50 to Order",
				"22. Add Splendor £20.00 to Order",
				"23. Add Sushi Go! £6.00 to Order",
				"24. Add Takenoko £23.50 to Order",
				"25. Add The Crew £13.25 to Order",
				"26. Add Wingspan £28.00 to Order",
				"27. Complete Order",
				"Please enter a number between 1 and 27 inclusive."
				])
                .ThenInput("27\n")
                .CheckOutputContains([
				"Order completed: games added to stock.",
				"Order Games From Supplier",
				"1. Exit Menu",
				"2. Order From Default Supplier",
				"3. Order From DodgyDavesGamesWarehouse.txt",
				"4. Order From ErinsLuxuryGameEmporium.txt",
				"5. Order From FrancescasWholesaleGames.txt",
				"Please enter a number between 1 and 5 inclusive."
				])
                .ThenInput("1\n")
                .CheckOutputContains([
				"Go to Default Shop",
				"Welcome to Default Shop",
				"1. Exit Menu",
				"2. Set Prices of Games in Stock",
				"3. Order Games From Supplier",
				"4. Sell Games To Customer",
				"5. Membership Management",
				"6. Cafe Table Management",
				"7. View Business Reports",
				"8. Save Shop",
				"Please enter a number between 1 and 8 inclusive."
				])
                .ThenInput("7\n")
                .CheckOutputContains([
				"View Business Reports",
				"1. Exit Menu",
				"2. View Business Summary Report",
				"3. View Purchases Report",
				"4. View Sales Report",
				"5. View Cafe Report",
				"Please enter a number between 1 and 5 inclusive."
				])
                .ThenInput("2\n")
                .CheckOutputContains([
				"Business Summary Report:",
				"Total Cost of Purchases: £1,241.00",
				"Total Value of Game Sales: £0.00",
				"Total Value of Cafe Sales: £75.00",
				"Total Profit: -£1,166.00",
				"Total Current Stock Cost: £990.00",
				"Total Stock Value: £2,868.00",
				"Total Potential Revenue: £2,943.00",
				"Total Potential Profit: £1,702.00",
				"Press enter to return to the previous menu."
				])
                .ThenInput("\n")
                .CheckOutputContains([
				"View Business Reports",
				"1. Exit Menu",
				"2. View Business Summary Report",
				"3. View Purchases Report",
				"4. View Sales Report",
				"5. View Cafe Report",
				"Please enter a number between 1 and 5 inclusive."
				])
                .ThenInput("1\n")
                .CheckOutputContains([
				"Go to Default Shop",
				"Welcome to Default Shop",
				"1. Exit Menu",
				"2. Set Prices of Games in Stock",
				"3. Order Games From Supplier",
				"4. Sell Games To Customer",
				"5. Membership Management",
				"6. Cafe Table Management",
				"7. View Business Reports",
				"8. Save Shop",
				"Please enter a number between 1 and 8 inclusive."
				])
                .ThenInput("1\n")
                .CheckOutputContains([
				"Capstone Menu",
				"Empty Shop",
				"1. Exit Menu",
				"2. Empty Shop",
				"3. Default Shop",
				"4. Load Shop From SavedShop.txt",
				"Please enter a number between 1 and 4 inclusive."
				])
                .ThenInput("1\n")
                .CheckOutputContains([
				"Capstone Start Menu",
				"1. Exit Menu",
				"2. Tutorial Menu",
				"3. Capstone Menu",
				"Please enter a number between 1 and 3 inclusive."
				])
                .ThenInput("1\n")
                .ThenCheckFinished();
        }


        [Test]
        // In this test starting from the empty shop check stock and purchase summary, then order 4 copies of every game offered by dodgy dave, then check stock and purchase summary
        public void Test14_StartingWithTheEmptyShopOrder4CopiesOfEveryGameOfferedByDodgyDave()
        {
            new TestHelper("In this test starting from the empty shop check stock and purchase summary, then order 4 copies of every game offered by dodgy dave, then check stock and purchase summary")
                .CheckOutputContains([
				"Capstone Start Menu",
				"1. Exit Menu",
				"2. Tutorial Menu",
				"3. Capstone Menu",
				"Please enter a number between 1 and 3 inclusive."
				])
                .ThenInput("3\n")
                .CheckOutputContains([
				"Capstone Menu",
				"Empty Shop",
				"1. Exit Menu",
				"2. Empty Shop",
				"3. Default Shop",
				"4. Load Shop From SavedShop.txt",
				"Please enter a number between 1 and 4 inclusive."
				])
                .ThenInput("2\n")
                .CheckOutputContains([
				"Go to Empty Shop",
				"Welcome to Empty Shop",
				"1. Exit Menu",
				"2. Set Prices of Games in Stock",
				"3. Order Games From Supplier",
				"4. Sell Games To Customer",
				"5. Membership Management",
				"6. Cafe Table Management",
				"7. View Business Reports",
				"8. Save Shop",
				"Please enter a number between 1 and 8 inclusive."
				])
                .ThenInput("7\n")
                .CheckOutputContains([
				"View Business Reports",
				"1. Exit Menu",
				"2. View Business Summary Report",
				"3. View Purchases Report",
				"4. View Sales Report",
				"5. View Cafe Report",
				"Please enter a number between 1 and 5 inclusive."
				])
                .ThenInput("3\n")
                .CheckOutputContains([
				"View Purchases Report",
				"1. Exit Menu",
				"Please enter a number between 1 and 1 inclusive."
				])
                .ThenInput("1\n")
                .CheckOutputContains([
				"View Business Reports",
				"1. Exit Menu",
				"2. View Business Summary Report",
				"3. View Purchases Report",
				"4. View Sales Report",
				"5. View Cafe Report",
				"Please enter a number between 1 and 5 inclusive."
				])
                .ThenInput("1\n")
                .CheckOutputContains([
				"Go to Empty Shop",
				"Welcome to Empty Shop",
				"1. Exit Menu",
				"2. Set Prices of Games in Stock",
				"3. Order Games From Supplier",
				"4. Sell Games To Customer",
				"5. Membership Management",
				"6. Cafe Table Management",
				"7. View Business Reports",
				"8. Save Shop",
				"Please enter a number between 1 and 8 inclusive."
				])
                .ThenInput("3\n")
                .CheckOutputContains([
				"Order Games From Supplier",
				"1. Exit Menu",
				"2. Order From Default Supplier",
				"3. Order From DodgyDavesGamesWarehouse.txt",
				"4. Order From ErinsLuxuryGameEmporium.txt",
				"5. Order From FrancescasWholesaleGames.txt",
				"Please enter a number between 1 and 5 inclusive."
				])
                .ThenInput("3\n")
                .CheckOutputContains([
				"Order From DodgyDavesGamesWarehouse.txt",
				"Current Order",
				"Delivery £0.00",
				"Total £0.00",
				"1. Cancel Order",
				"2. Add Battleship £11.00 to Order",
				"3. Add Carcassonne £21.50 to Order",
				"4. Add Catan £28.00 to Order",
				"5. Add Chess £28.00 to Order",
				"6. Add Cluedo £15.00 to Order",
				"7. Add Codenames £12.50 to Order",
				"8. Add Connect Four £8.00 to Order",
				"9. Add Dobble £7.99 to Order",
				"10. Add Guess Who £9.50 to Order",
				"11. Add Jaipur £13.50 to Order",
				"12. Add Monopoly £25.00 to Order",
				"13. Add Pandemic £23.00 to Order",
				"14. Add Risk £20.00 to Order",
				"15. Add Scrabble £30.00 to Order",
				"16. Add Ticket to Ride £24.00 to Order",
				"17. Add Uno £4.99 to Order",
				"18. Complete Order",
				"Please enter a number between 1 and 18 inclusive."
				])
                .ThenInput("2\n")
                .CheckOutputContains([
				"How many copies of Battleship would you like to add?",
				"Please enter a number between 1 and 25 inclusive."
				])
                .ThenInput("4\n")
                .CheckOutputContains([
				"Order From DodgyDavesGamesWarehouse.txt",
				"Current Order",
				"Battleship 4 units £44.00",
				"Delivery £15.00",
				"Total £59.00",
				"1. Cancel Order",
				"2. Add Battleship £11.00 to Order",
				"3. Add Carcassonne £21.50 to Order",
				"4. Add Catan £28.00 to Order",
				"5. Add Chess £28.00 to Order",
				"6. Add Cluedo £15.00 to Order",
				"7. Add Codenames £12.50 to Order",
				"8. Add Connect Four £8.00 to Order",
				"9. Add Dobble £7.99 to Order",
				"10. Add Guess Who £9.50 to Order",
				"11. Add Jaipur £13.50 to Order",
				"12. Add Monopoly £25.00 to Order",
				"13. Add Pandemic £23.00 to Order",
				"14. Add Risk £20.00 to Order",
				"15. Add Scrabble £30.00 to Order",
				"16. Add Ticket to Ride £24.00 to Order",
				"17. Add Uno £4.99 to Order",
				"18. Complete Order",
				"Please enter a number between 1 and 18 inclusive."
				])
                .ThenInput("3\n")
                .CheckOutputContains([
				"How many copies of Carcassonne would you like to add?",
				"Please enter a number between 1 and 25 inclusive."
				])
                .ThenInput("4\n")
                .CheckOutputContains([
				"Order From DodgyDavesGamesWarehouse.txt",
				"Current Order",
				"Battleship 4 units £44.00",
				"Carcassonne 4 units £86.00",
				"Delivery £15.00",
				"Total £145.00",
				"1. Cancel Order",
				"2. Add Battleship £11.00 to Order",
				"3. Add Carcassonne £21.50 to Order",
				"4. Add Catan £28.00 to Order",
				"5. Add Chess £28.00 to Order",
				"6. Add Cluedo £15.00 to Order",
				"7. Add Codenames £12.50 to Order",
				"8. Add Connect Four £8.00 to Order",
				"9. Add Dobble £7.99 to Order",
				"10. Add Guess Who £9.50 to Order",
				"11. Add Jaipur £13.50 to Order",
				"12. Add Monopoly £25.00 to Order",
				"13. Add Pandemic £23.00 to Order",
				"14. Add Risk £20.00 to Order",
				"15. Add Scrabble £30.00 to Order",
				"16. Add Ticket to Ride £24.00 to Order",
				"17. Add Uno £4.99 to Order",
				"18. Complete Order",
				"Please enter a number between 1 and 18 inclusive."
				])
                .ThenInput("4\n")
                .CheckOutputContains([
				"How many copies of Catan would you like to add?",
				"Please enter a number between 1 and 25 inclusive."
				])
                .ThenInput("4\n")
                .CheckOutputContains([
				"Order From DodgyDavesGamesWarehouse.txt",
				"Current Order",
				"Battleship 4 units £44.00",
				"Carcassonne 4 units £86.00",
				"Catan 4 units £112.00",
				"Delivery £30.00",
				"Total £272.00",
				"1. Cancel Order",
				"2. Add Battleship £11.00 to Order",
				"3. Add Carcassonne £21.50 to Order",
				"4. Add Catan £28.00 to Order",
				"5. Add Chess £28.00 to Order",
				"6. Add Cluedo £15.00 to Order",
				"7. Add Codenames £12.50 to Order",
				"8. Add Connect Four £8.00 to Order",
				"9. Add Dobble £7.99 to Order",
				"10. Add Guess Who £9.50 to Order",
				"11. Add Jaipur £13.50 to Order",
				"12. Add Monopoly £25.00 to Order",
				"13. Add Pandemic £23.00 to Order",
				"14. Add Risk £20.00 to Order",
				"15. Add Scrabble £30.00 to Order",
				"16. Add Ticket to Ride £24.00 to Order",
				"17. Add Uno £4.99 to Order",
				"18. Complete Order",
				"Please enter a number between 1 and 18 inclusive."
				])
                .ThenInput("5\n")
                .CheckOutputContains([
				"How many copies of Chess would you like to add?",
				"Please enter a number between 1 and 25 inclusive."
				])
                .ThenInput("4\n")
                .CheckOutputContains([
				"Order From DodgyDavesGamesWarehouse.txt",
				"Current Order",
				"Battleship 4 units £44.00",
				"Carcassonne 4 units £86.00",
				"Catan 4 units £112.00",
				"Chess 4 units £112.00",
				"Delivery £30.00",
				"Total £384.00",
				"1. Cancel Order",
				"2. Add Battleship £11.00 to Order",
				"3. Add Carcassonne £21.50 to Order",
				"4. Add Catan £28.00 to Order",
				"5. Add Chess £28.00 to Order",
				"6. Add Cluedo £15.00 to Order",
				"7. Add Codenames £12.50 to Order",
				"8. Add Connect Four £8.00 to Order",
				"9. Add Dobble £7.99 to Order",
				"10. Add Guess Who £9.50 to Order",
				"11. Add Jaipur £13.50 to Order",
				"12. Add Monopoly £25.00 to Order",
				"13. Add Pandemic £23.00 to Order",
				"14. Add Risk £20.00 to Order",
				"15. Add Scrabble £30.00 to Order",
				"16. Add Ticket to Ride £24.00 to Order",
				"17. Add Uno £4.99 to Order",
				"18. Complete Order",
				"Please enter a number between 1 and 18 inclusive."
				])
                .ThenInput("6\n")
                .CheckOutputContains([
				"How many copies of Cluedo would you like to add?",
				"Please enter a number between 1 and 25 inclusive."
				])
                .ThenInput("4\n")
                .CheckOutputContains([
				"Order From DodgyDavesGamesWarehouse.txt",
				"Current Order",
				"Battleship 4 units £44.00",
				"Carcassonne 4 units £86.00",
				"Catan 4 units £112.00",
				"Chess 4 units £112.00",
				"Cluedo 4 units £60.00",
				"Delivery £30.00",
				"Total £444.00",
				"1. Cancel Order",
				"2. Add Battleship £11.00 to Order",
				"3. Add Carcassonne £21.50 to Order",
				"4. Add Catan £28.00 to Order",
				"5. Add Chess £28.00 to Order",
				"6. Add Cluedo £15.00 to Order",
				"7. Add Codenames £12.50 to Order",
				"8. Add Connect Four £8.00 to Order",
				"9. Add Dobble £7.99 to Order",
				"10. Add Guess Who £9.50 to Order",
				"11. Add Jaipur £13.50 to Order",
				"12. Add Monopoly £25.00 to Order",
				"13. Add Pandemic £23.00 to Order",
				"14. Add Risk £20.00 to Order",
				"15. Add Scrabble £30.00 to Order",
				"16. Add Ticket to Ride £24.00 to Order",
				"17. Add Uno £4.99 to Order",
				"18. Complete Order",
				"Please enter a number between 1 and 18 inclusive."
				])
                .ThenInput("7\n")
                .CheckOutputContains([
				"How many copies of Codenames would you like to add?",
				"Please enter a number between 1 and 25 inclusive."
				])
                .ThenInput("4\n")
                .CheckOutputContains([
				"Order From DodgyDavesGamesWarehouse.txt",
				"Current Order",
				"Battleship 4 units £44.00",
				"Carcassonne 4 units £86.00",
				"Catan 4 units £112.00",
				"Chess 4 units £112.00",
				"Cluedo 4 units £60.00",
				"Codenames 4 units £50.00",
				"Delivery £30.00",
				"Total £494.00",
				"1. Cancel Order",
				"2. Add Battleship £11.00 to Order",
				"3. Add Carcassonne £21.50 to Order",
				"4. Add Catan £28.00 to Order",
				"5. Add Chess £28.00 to Order",
				"6. Add Cluedo £15.00 to Order",
				"7. Add Codenames £12.50 to Order",
				"8. Add Connect Four £8.00 to Order",
				"9. Add Dobble £7.99 to Order",
				"10. Add Guess Who £9.50 to Order",
				"11. Add Jaipur £13.50 to Order",
				"12. Add Monopoly £25.00 to Order",
				"13. Add Pandemic £23.00 to Order",
				"14. Add Risk £20.00 to Order",
				"15. Add Scrabble £30.00 to Order",
				"16. Add Ticket to Ride £24.00 to Order",
				"17. Add Uno £4.99 to Order",
				"18. Complete Order",
				"Please enter a number between 1 and 18 inclusive."
				])
                .ThenInput("8\n")
                .CheckOutputContains([
				"How many copies of Connect Four would you like to add?",
				"Please enter a number between 1 and 25 inclusive."
				])
                .ThenInput("4\n")
                .CheckOutputContains([
				"Order From DodgyDavesGamesWarehouse.txt",
				"Current Order",
				"Battleship 4 units £44.00",
				"Carcassonne 4 units £86.00",
				"Catan 4 units £112.00",
				"Chess 4 units £112.00",
				"Cluedo 4 units £60.00",
				"Codenames 4 units £50.00",
				"Connect Four 4 units £32.00",
				"Delivery £35.00",
				"Total £531.00",
				"1. Cancel Order",
				"2. Add Battleship £11.00 to Order",
				"3. Add Carcassonne £21.50 to Order",
				"4. Add Catan £28.00 to Order",
				"5. Add Chess £28.00 to Order",
				"6. Add Cluedo £15.00 to Order",
				"7. Add Codenames £12.50 to Order",
				"8. Add Connect Four £8.00 to Order",
				"9. Add Dobble £7.99 to Order",
				"10. Add Guess Who £9.50 to Order",
				"11. Add Jaipur £13.50 to Order",
				"12. Add Monopoly £25.00 to Order",
				"13. Add Pandemic £23.00 to Order",
				"14. Add Risk £20.00 to Order",
				"15. Add Scrabble £30.00 to Order",
				"16. Add Ticket to Ride £24.00 to Order",
				"17. Add Uno £4.99 to Order",
				"18. Complete Order",
				"Please enter a number between 1 and 18 inclusive."
				])
                .ThenInput("9\n")
                .CheckOutputContains([
				"How many copies of Dobble would you like to add?",
				"Please enter a number between 1 and 25 inclusive."
				])
                .ThenInput("4\n")
                .CheckOutputContains([
				"Order From DodgyDavesGamesWarehouse.txt",
				"Current Order",
				"Battleship 4 units £44.00",
				"Carcassonne 4 units £86.00",
				"Catan 4 units £112.00",
				"Chess 4 units £112.00",
				"Cluedo 4 units £60.00",
				"Codenames 4 units £50.00",
				"Connect Four 4 units £32.00",
				"Dobble 4 units £31.96",
				"Delivery £35.00",
				"Total £562.96",
				"1. Cancel Order",
				"2. Add Battleship £11.00 to Order",
				"3. Add Carcassonne £21.50 to Order",
				"4. Add Catan £28.00 to Order",
				"5. Add Chess £28.00 to Order",
				"6. Add Cluedo £15.00 to Order",
				"7. Add Codenames £12.50 to Order",
				"8. Add Connect Four £8.00 to Order",
				"9. Add Dobble £7.99 to Order",
				"10. Add Guess Who £9.50 to Order",
				"11. Add Jaipur £13.50 to Order",
				"12. Add Monopoly £25.00 to Order",
				"13. Add Pandemic £23.00 to Order",
				"14. Add Risk £20.00 to Order",
				"15. Add Scrabble £30.00 to Order",
				"16. Add Ticket to Ride £24.00 to Order",
				"17. Add Uno £4.99 to Order",
				"18. Complete Order",
				"Please enter a number between 1 and 18 inclusive."
				])
                .ThenInput("10\n")
                .CheckOutputContains([
				"How many copies of Guess Who would you like to add?",
				"Please enter a number between 1 and 25 inclusive."
				])
                .ThenInput("4\n")
                .CheckOutputContains([
				"Order From DodgyDavesGamesWarehouse.txt",
				"Current Order",
				"Battleship 4 units £44.00",
				"Carcassonne 4 units £86.00",
				"Catan 4 units £112.00",
				"Chess 4 units £112.00",
				"Cluedo 4 units £60.00",
				"Codenames 4 units £50.00",
				"Connect Four 4 units £32.00",
				"Dobble 4 units £31.96",
				"Guess Who 4 units £38.00",
				"Delivery £35.00",
				"Total £600.96",
				"1. Cancel Order",
				"2. Add Battleship £11.00 to Order",
				"3. Add Carcassonne £21.50 to Order",
				"4. Add Catan £28.00 to Order",
				"5. Add Chess £28.00 to Order",
				"6. Add Cluedo £15.00 to Order",
				"7. Add Codenames £12.50 to Order",
				"8. Add Connect Four £8.00 to Order",
				"9. Add Dobble £7.99 to Order",
				"10. Add Guess Who £9.50 to Order",
				"11. Add Jaipur £13.50 to Order",
				"12. Add Monopoly £25.00 to Order",
				"13. Add Pandemic £23.00 to Order",
				"14. Add Risk £20.00 to Order",
				"15. Add Scrabble £30.00 to Order",
				"16. Add Ticket to Ride £24.00 to Order",
				"17. Add Uno £4.99 to Order",
				"18. Complete Order",
				"Please enter a number between 1 and 18 inclusive."
				])
                .ThenInput("11\n")
                .CheckOutputContains([
				"How many copies of Jaipur would you like to add?",
				"Please enter a number between 1 and 25 inclusive."
				])
                .ThenInput("4\n")
                .CheckOutputContains([
				"Order From DodgyDavesGamesWarehouse.txt",
				"Current Order",
				"Battleship 4 units £44.00",
				"Carcassonne 4 units £86.00",
				"Catan 4 units £112.00",
				"Chess 4 units £112.00",
				"Cluedo 4 units £60.00",
				"Codenames 4 units £50.00",
				"Connect Four 4 units £32.00",
				"Dobble 4 units £31.96",
				"Guess Who 4 units £38.00",
				"Jaipur 4 units £54.00",
				"Delivery £35.00",
				"Total £654.96",
				"1. Cancel Order",
				"2. Add Battleship £11.00 to Order",
				"3. Add Carcassonne £21.50 to Order",
				"4. Add Catan £28.00 to Order",
				"5. Add Chess £28.00 to Order",
				"6. Add Cluedo £15.00 to Order",
				"7. Add Codenames £12.50 to Order",
				"8. Add Connect Four £8.00 to Order",
				"9. Add Dobble £7.99 to Order",
				"10. Add Guess Who £9.50 to Order",
				"11. Add Jaipur £13.50 to Order",
				"12. Add Monopoly £25.00 to Order",
				"13. Add Pandemic £23.00 to Order",
				"14. Add Risk £20.00 to Order",
				"15. Add Scrabble £30.00 to Order",
				"16. Add Ticket to Ride £24.00 to Order",
				"17. Add Uno £4.99 to Order",
				"18. Complete Order",
				"Please enter a number between 1 and 18 inclusive."
				])
                .ThenInput("12\n")
                .CheckOutputContains([
				"How many copies of Monopoly would you like to add?",
				"Please enter a number between 1 and 25 inclusive."
				])
                .ThenInput("4\n")
                .CheckOutputContains([
				"Order From DodgyDavesGamesWarehouse.txt",
				"Current Order",
				"Battleship 4 units £44.00",
				"Carcassonne 4 units £86.00",
				"Catan 4 units £112.00",
				"Chess 4 units £112.00",
				"Cluedo 4 units £60.00",
				"Codenames 4 units £50.00",
				"Connect Four 4 units £32.00",
				"Dobble 4 units £31.96",
				"Guess Who 4 units £38.00",
				"Jaipur 4 units £54.00",
				"Monopoly 4 units £100.00",
				"Delivery £35.00",
				"Total £754.96",
				"1. Cancel Order",
				"2. Add Battleship £11.00 to Order",
				"3. Add Carcassonne £21.50 to Order",
				"4. Add Catan £28.00 to Order",
				"5. Add Chess £28.00 to Order",
				"6. Add Cluedo £15.00 to Order",
				"7. Add Codenames £12.50 to Order",
				"8. Add Connect Four £8.00 to Order",
				"9. Add Dobble £7.99 to Order",
				"10. Add Guess Who £9.50 to Order",
				"11. Add Jaipur £13.50 to Order",
				"12. Add Monopoly £25.00 to Order",
				"13. Add Pandemic £23.00 to Order",
				"14. Add Risk £20.00 to Order",
				"15. Add Scrabble £30.00 to Order",
				"16. Add Ticket to Ride £24.00 to Order",
				"17. Add Uno £4.99 to Order",
				"18. Complete Order",
				"Please enter a number between 1 and 18 inclusive."
				])
                .ThenInput("13\n")
                .CheckOutputContains([
				"How many copies of Pandemic would you like to add?",
				"Please enter a number between 1 and 25 inclusive."
				])
                .ThenInput("4\n")
                .CheckOutputContains([
				"Order From DodgyDavesGamesWarehouse.txt",
				"Current Order",
				"Battleship 4 units £44.00",
				"Carcassonne 4 units £86.00",
				"Catan 4 units £112.00",
				"Chess 4 units £112.00",
				"Cluedo 4 units £60.00",
				"Codenames 4 units £50.00",
				"Connect Four 4 units £32.00",
				"Dobble 4 units £31.96",
				"Guess Who 4 units £38.00",
				"Jaipur 4 units £54.00",
				"Monopoly 4 units £100.00",
				"Pandemic 4 units £92.00",
				"Delivery £35.00",
				"Total £846.96",
				"1. Cancel Order",
				"2. Add Battleship £11.00 to Order",
				"3. Add Carcassonne £21.50 to Order",
				"4. Add Catan £28.00 to Order",
				"5. Add Chess £28.00 to Order",
				"6. Add Cluedo £15.00 to Order",
				"7. Add Codenames £12.50 to Order",
				"8. Add Connect Four £8.00 to Order",
				"9. Add Dobble £7.99 to Order",
				"10. Add Guess Who £9.50 to Order",
				"11. Add Jaipur £13.50 to Order",
				"12. Add Monopoly £25.00 to Order",
				"13. Add Pandemic £23.00 to Order",
				"14. Add Risk £20.00 to Order",
				"15. Add Scrabble £30.00 to Order",
				"16. Add Ticket to Ride £24.00 to Order",
				"17. Add Uno £4.99 to Order",
				"18. Complete Order",
				"Please enter a number between 1 and 18 inclusive."
				])
                .ThenInput("14\n")
                .CheckOutputContains([
				"How many copies of Risk would you like to add?",
				"Please enter a number between 1 and 25 inclusive."
				])
                .ThenInput("4\n")
                .CheckOutputContains([
				"Order From DodgyDavesGamesWarehouse.txt",
				"Current Order",
				"Battleship 4 units £44.00",
				"Carcassonne 4 units £86.00",
				"Catan 4 units £112.00",
				"Chess 4 units £112.00",
				"Cluedo 4 units £60.00",
				"Codenames 4 units £50.00",
				"Connect Four 4 units £32.00",
				"Dobble 4 units £31.96",
				"Guess Who 4 units £38.00",
				"Jaipur 4 units £54.00",
				"Monopoly 4 units £100.00",
				"Pandemic 4 units £92.00",
				"Risk 4 units £80.00",
				"Delivery £40.00",
				"Total £931.96",
				"1. Cancel Order",
				"2. Add Battleship £11.00 to Order",
				"3. Add Carcassonne £21.50 to Order",
				"4. Add Catan £28.00 to Order",
				"5. Add Chess £28.00 to Order",
				"6. Add Cluedo £15.00 to Order",
				"7. Add Codenames £12.50 to Order",
				"8. Add Connect Four £8.00 to Order",
				"9. Add Dobble £7.99 to Order",
				"10. Add Guess Who £9.50 to Order",
				"11. Add Jaipur £13.50 to Order",
				"12. Add Monopoly £25.00 to Order",
				"13. Add Pandemic £23.00 to Order",
				"14. Add Risk £20.00 to Order",
				"15. Add Scrabble £30.00 to Order",
				"16. Add Ticket to Ride £24.00 to Order",
				"17. Add Uno £4.99 to Order",
				"18. Complete Order",
				"Please enter a number between 1 and 18 inclusive."
				])
                .ThenInput("15\n")
                .CheckOutputContains([
				"How many copies of Scrabble would you like to add?",
				"Please enter a number between 1 and 25 inclusive."
				])
                .ThenInput("4\n")
                .CheckOutputContains([
				"Order From DodgyDavesGamesWarehouse.txt",
				"Current Order",
				"Battleship 4 units £44.00",
				"Carcassonne 4 units £86.00",
				"Catan 4 units £112.00",
				"Chess 4 units £112.00",
				"Cluedo 4 units £60.00",
				"Codenames 4 units £50.00",
				"Connect Four 4 units £32.00",
				"Dobble 4 units £31.96",
				"Guess Who 4 units £38.00",
				"Jaipur 4 units £54.00",
				"Monopoly 4 units £100.00",
				"Pandemic 4 units £92.00",
				"Risk 4 units £80.00",
				"Scrabble 4 units £120.00",
				"Delivery £40.00",
				"Total £1,051.96",
				"1. Cancel Order",
				"2. Add Battleship £11.00 to Order",
				"3. Add Carcassonne £21.50 to Order",
				"4. Add Catan £28.00 to Order",
				"5. Add Chess £28.00 to Order",
				"6. Add Cluedo £15.00 to Order",
				"7. Add Codenames £12.50 to Order",
				"8. Add Connect Four £8.00 to Order",
				"9. Add Dobble £7.99 to Order",
				"10. Add Guess Who £9.50 to Order",
				"11. Add Jaipur £13.50 to Order",
				"12. Add Monopoly £25.00 to Order",
				"13. Add Pandemic £23.00 to Order",
				"14. Add Risk £20.00 to Order",
				"15. Add Scrabble £30.00 to Order",
				"16. Add Ticket to Ride £24.00 to Order",
				"17. Add Uno £4.99 to Order",
				"18. Complete Order",
				"Please enter a number between 1 and 18 inclusive."
				])
                .ThenInput("16\n")
                .CheckOutputContains([
				"How many copies of Ticket to Ride would you like to add?",
				"Please enter a number between 1 and 25 inclusive."
				])
                .ThenInput("4\n")
                .CheckOutputContains([
				"Order From DodgyDavesGamesWarehouse.txt",
				"Current Order",
				"Battleship 4 units £44.00",
				"Carcassonne 4 units £86.00",
				"Catan 4 units £112.00",
				"Chess 4 units £112.00",
				"Cluedo 4 units £60.00",
				"Codenames 4 units £50.00",
				"Connect Four 4 units £32.00",
				"Dobble 4 units £31.96",
				"Guess Who 4 units £38.00",
				"Jaipur 4 units £54.00",
				"Monopoly 4 units £100.00",
				"Pandemic 4 units £92.00",
				"Risk 4 units £80.00",
				"Scrabble 4 units £120.00",
				"Ticket to Ride 4 units £96.00",
				"Delivery £40.00",
				"Total £1,147.96",
				"1. Cancel Order",
				"2. Add Battleship £11.00 to Order",
				"3. Add Carcassonne £21.50 to Order",
				"4. Add Catan £28.00 to Order",
				"5. Add Chess £28.00 to Order",
				"6. Add Cluedo £15.00 to Order",
				"7. Add Codenames £12.50 to Order",
				"8. Add Connect Four £8.00 to Order",
				"9. Add Dobble £7.99 to Order",
				"10. Add Guess Who £9.50 to Order",
				"11. Add Jaipur £13.50 to Order",
				"12. Add Monopoly £25.00 to Order",
				"13. Add Pandemic £23.00 to Order",
				"14. Add Risk £20.00 to Order",
				"15. Add Scrabble £30.00 to Order",
				"16. Add Ticket to Ride £24.00 to Order",
				"17. Add Uno £4.99 to Order",
				"18. Complete Order",
				"Please enter a number between 1 and 18 inclusive."
				])
                .ThenInput("17\n")
                .CheckOutputContains([
				"How many copies of Uno would you like to add?",
				"Please enter a number between 1 and 25 inclusive."
				])
                .ThenInput("4\n")
                .CheckOutputContains([
				"Order From DodgyDavesGamesWarehouse.txt",
				"Current Order",
				"Battleship 4 units £44.00",
				"Carcassonne 4 units £86.00",
				"Catan 4 units £112.00",
				"Chess 4 units £112.00",
				"Cluedo 4 units £60.00",
				"Codenames 4 units £50.00",
				"Connect Four 4 units £32.00",
				"Dobble 4 units £31.96",
				"Guess Who 4 units £38.00",
				"Jaipur 4 units £54.00",
				"Monopoly 4 units £100.00",
				"Pandemic 4 units £92.00",
				"Risk 4 units £80.00",
				"Scrabble 4 units £120.00",
				"Ticket to Ride 4 units £96.00",
				"Uno 4 units £19.96",
				"Delivery £40.00",
				"Total £1,167.92",
				"1. Cancel Order",
				"2. Add Battleship £11.00 to Order",
				"3. Add Carcassonne £21.50 to Order",
				"4. Add Catan £28.00 to Order",
				"5. Add Chess £28.00 to Order",
				"6. Add Cluedo £15.00 to Order",
				"7. Add Codenames £12.50 to Order",
				"8. Add Connect Four £8.00 to Order",
				"9. Add Dobble £7.99 to Order",
				"10. Add Guess Who £9.50 to Order",
				"11. Add Jaipur £13.50 to Order",
				"12. Add Monopoly £25.00 to Order",
				"13. Add Pandemic £23.00 to Order",
				"14. Add Risk £20.00 to Order",
				"15. Add Scrabble £30.00 to Order",
				"16. Add Ticket to Ride £24.00 to Order",
				"17. Add Uno £4.99 to Order",
				"18. Complete Order",
				"Please enter a number between 1 and 18 inclusive."
				])
                .ThenInput("18\n")
                .CheckOutputContains([
				"Order completed: games added to stock.",
				"Order Games From Supplier",
				"1. Exit Menu",
				"2. Order From Default Supplier",
				"3. Order From DodgyDavesGamesWarehouse.txt",
				"4. Order From ErinsLuxuryGameEmporium.txt",
				"5. Order From FrancescasWholesaleGames.txt",
				"Please enter a number between 1 and 5 inclusive."
				])
                .ThenInput("1\n")
                .CheckOutputContains([
				"Go to Empty Shop",
				"Welcome to Empty Shop",
				"1. Exit Menu",
				"2. Set Prices of Games in Stock",
				"3. Order Games From Supplier",
				"4. Sell Games To Customer",
				"5. Membership Management",
				"6. Cafe Table Management",
				"7. View Business Reports",
				"8. Save Shop",
				"Please enter a number between 1 and 8 inclusive."
				])
                .ThenInput("2\n")
                .CheckOutputContains([
				"Set Prices of Games in Stock",
				"64 Games in Stock.",
				"1. Exit Menu",
				"2. Battleship                                                4      £150.00",
				"3. Carcassonne                                               4      £150.00",
				"4. Catan                                                     4      £150.00",
				"5. Chess                                                     4      £150.00",
				"6. Cluedo                                                    4      £150.00",
				"7. Codenames                                                 4      £150.00",
				"8. Connect Four                                              4      £150.00",
				"9. Dobble                                                    4      £150.00",
				"10. Guess Who                                                 4      £150.00",
				"11. Jaipur                                                    4      £150.00",
				"12. Monopoly                                                  4      £150.00",
				"13. Pandemic                                                  4      £150.00",
				"14. Risk                                                      4      £150.00",
				"15. Scrabble                                                  4      £150.00",
				"16. Ticket to Ride                                            4      £150.00",
				"17. Uno                                                       4      £150.00",
				"Please enter a number between 1 and 17 inclusive."
				])
                .ThenInput("1\n")
                .CheckOutputContains([
				"Go to Empty Shop",
				"Welcome to Empty Shop",
				"1. Exit Menu",
				"2. Set Prices of Games in Stock",
				"3. Order Games From Supplier",
				"4. Sell Games To Customer",
				"5. Membership Management",
				"6. Cafe Table Management",
				"7. View Business Reports",
				"8. Save Shop",
				"Please enter a number between 1 and 8 inclusive."
				])
                .ThenInput("7\n")
                .CheckOutputContains([
				"View Business Reports",
				"1. Exit Menu",
				"2. View Business Summary Report",
				"3. View Purchases Report",
				"4. View Sales Report",
				"5. View Cafe Report",
				"Please enter a number between 1 and 5 inclusive."
				])
                .ThenInput("3\n")
                .CheckOutputContains([
				"View Purchases Report",
				"1. Exit Menu",
				"2. Games Order of 64 games from Dodgy Daves Games Warehouse - £1,167.92",
				"Please enter a number between 1 and 2 inclusive."
				])
                .ThenInput("2\n")
                .CheckOutputContains([
				"Games Order of 64 games from Dodgy Daves Games Warehouse - £1,167.92",
				"Battleship                                                4 units at       £11.00 :       £44.00",
				"Carcassonne                                               4 units at       £21.50 :       £86.00",
				"Catan                                                     4 units at       £28.00 :      £112.00",
				"Chess                                                     4 units at       £28.00 :      £112.00",
				"Cluedo                                                    4 units at       £15.00 :       £60.00",
				"Codenames                                                 4 units at       £12.50 :       £50.00",
				"Connect Four                                              4 units at        £8.00 :       £32.00",
				"Dobble                                                    4 units at        £7.99 :       £31.96",
				"Guess Who                                                 4 units at        £9.50 :       £38.00",
				"Jaipur                                                    4 units at       £13.50 :       £54.00",
				"Monopoly                                                  4 units at       £25.00 :      £100.00",
				"Pandemic                                                  4 units at       £23.00 :       £92.00",
				"Risk                                                      4 units at       £20.00 :       £80.00",
				"Scrabble                                                  4 units at       £30.00 :      £120.00",
				"Ticket to Ride                                            4 units at       £24.00 :       £96.00",
				"Uno                                                       4 units at        £4.99 :       £19.96",
				"Press enter to return to the previous menu."
				])
                .ThenInput("\n")
                .CheckOutputContains([
				"View Purchases Report",
				"1. Exit Menu",
				"2. Games Order of 64 games from Dodgy Daves Games Warehouse - £1,167.92",
				"Please enter a number between 1 and 2 inclusive."
				])
                .ThenInput("1\n")
                .CheckOutputContains([
				"View Business Reports",
				"1. Exit Menu",
				"2. View Business Summary Report",
				"3. View Purchases Report",
				"4. View Sales Report",
				"5. View Cafe Report",
				"Please enter a number between 1 and 5 inclusive."
				])
                .ThenInput("1\n")
                .CheckOutputContains([
				"Go to Empty Shop",
				"Welcome to Empty Shop",
				"1. Exit Menu",
				"2. Set Prices of Games in Stock",
				"3. Order Games From Supplier",
				"4. Sell Games To Customer",
				"5. Membership Management",
				"6. Cafe Table Management",
				"7. View Business Reports",
				"8. Save Shop",
				"Please enter a number between 1 and 8 inclusive."
				])
                .ThenInput("1\n")
                .CheckOutputContains([
				"Capstone Menu",
				"Empty Shop",
				"1. Exit Menu",
				"2. Empty Shop",
				"3. Default Shop",
				"4. Load Shop From SavedShop.txt",
				"Please enter a number between 1 and 4 inclusive."
				])
                .ThenInput("1\n")
                .CheckOutputContains([
				"Capstone Start Menu",
				"1. Exit Menu",
				"2. Tutorial Menu",
				"3. Capstone Menu",
				"Please enter a number between 1 and 3 inclusive."
				])
                .ThenInput("1\n")
                .ThenCheckFinished();
        }


        [Test]
        // In this test using the empty shop order games from Erin's Emporium. Check game stock, then order 9 copies of splendor, 1 copy of Sagrada, 10 copies of meader and 10 copies of everdell checking that the delivery fee is calculated properly, then check stock again
        public void Test15_UsingEmptyShopFromErinsEmporiumOrder9CopiesOfSplendor1CopyOfSigarda10CopiesOfMeadowAnd15CopiesOfEverdell()
        {
            new TestHelper("In this test using the empty shop order games from Erin's Emporium. Check game stock, then order 9 copies of splendor, 1 copy of Sagrada, 10 copies of meader and 10 copies of everdell checking that the delivery fee is calculated properly, then check stock again")
                .CheckOutputContains([
				"Capstone Start Menu",
				"1. Exit Menu",
				"2. Tutorial Menu",
				"3. Capstone Menu",
				"Please enter a number between 1 and 3 inclusive."
				])
                .ThenInput("3\n")
                .CheckOutputContains([
				"Capstone Menu",
				"Empty Shop",
				"1. Exit Menu",
				"2. Empty Shop",
				"3. Default Shop",
				"4. Load Shop From SavedShop.txt",
				"Please enter a number between 1 and 4 inclusive."
				])
                .ThenInput("2\n")
                .CheckOutputContains([
				"Go to Empty Shop",
				"Welcome to Empty Shop",
				"1. Exit Menu",
				"2. Set Prices of Games in Stock",
				"3. Order Games From Supplier",
				"4. Sell Games To Customer",
				"5. Membership Management",
				"6. Cafe Table Management",
				"7. View Business Reports",
				"8. Save Shop",
				"Please enter a number between 1 and 8 inclusive."
				])
                .ThenInput("2\n")
                .CheckOutputContains([
				"Set Prices of Games in Stock",
				"0 Games in Stock.",
				"1. Exit Menu",
				"Please enter a number between 1 and 1 inclusive."
				])
                .ThenInput("1\n")
                .CheckOutputContains([
				"Go to Empty Shop",
				"Welcome to Empty Shop",
				"1. Exit Menu",
				"2. Set Prices of Games in Stock",
				"3. Order Games From Supplier",
				"4. Sell Games To Customer",
				"5. Membership Management",
				"6. Cafe Table Management",
				"7. View Business Reports",
				"8. Save Shop",
				"Please enter a number between 1 and 8 inclusive."
				])
                .ThenInput("3\n")
                .CheckOutputContains([
				"Order Games From Supplier",
				"1. Exit Menu",
				"2. Order From Default Supplier",
				"3. Order From DodgyDavesGamesWarehouse.txt",
				"4. Order From ErinsLuxuryGameEmporium.txt",
				"5. Order From FrancescasWholesaleGames.txt",
				"Please enter a number between 1 and 5 inclusive."
				])
                .ThenInput("4\n")
                .CheckOutputContains([
				"Order From ErinsLuxuryGameEmporium.txt",
				"Current Order",
				"Delivery £0.00",
				"Total £0.00",
				"1. Cancel Order",
				"2. Add 7 Wonders Duel £15.00 to Order",
				"3. Add Azul £22.00 to Order",
				"4. Add Calico £28.00 to Order",
				"5. Add Cascadia £24.50 to Order",
				"6. Add Codenames Duet £14.50 to Order",
				"7. Add Dixit £25.00 to Order",
				"8. Add Everdell £36.50 to Order",
				"9. Add Hanabi £10.50 to Order",
				"10. Add Hive £17.00 to Order",
				"11. Add Jaipur £14.25 to Order",
				"12. Add Kingdomino £16.00 to Order",
				"13. Add Lost Cities £13.50 to Order",
				"14. Add Love Letter £4.00 to Order",
				"15. Add Meadow £31.00 to Order",
				"16. Add Parks £29.99 to Order",
				"17. Add Patchwork £18.50 to Order",
				"18. Add Photosynthesis £27.00 to Order",
				"19. Add Point Salad £12.75 to Order",
				"20. Add Sagrada £21.00 to Order",
				"21. Add Santorini £21.50 to Order",
				"22. Add Splendor £20.00 to Order",
				"23. Add Sushi Go! £6.00 to Order",
				"24. Add Takenoko £23.50 to Order",
				"25. Add The Crew £13.25 to Order",
				"26. Add Wingspan £28.00 to Order",
				"27. Complete Order",
				"Please enter a number between 1 and 27 inclusive."
				])
                .ThenInput("22\n")
                .CheckOutputContains([
				"How many copies of Splendor would you like to add?",
				"Please enter a number between 1 and 25 inclusive."
				])
                .ThenInput("9\n")
                .CheckOutputContains([
				"Order From ErinsLuxuryGameEmporium.txt",
				"Current Order",
				"Splendor 9 units £180.00",
				"Delivery £20.00",
				"Total £200.00",
				"1. Cancel Order",
				"2. Add 7 Wonders Duel £15.00 to Order",
				"3. Add Azul £22.00 to Order",
				"4. Add Calico £28.00 to Order",
				"5. Add Cascadia £24.50 to Order",
				"6. Add Codenames Duet £14.50 to Order",
				"7. Add Dixit £25.00 to Order",
				"8. Add Everdell £36.50 to Order",
				"9. Add Hanabi £10.50 to Order",
				"10. Add Hive £17.00 to Order",
				"11. Add Jaipur £14.25 to Order",
				"12. Add Kingdomino £16.00 to Order",
				"13. Add Lost Cities £13.50 to Order",
				"14. Add Love Letter £4.00 to Order",
				"15. Add Meadow £31.00 to Order",
				"16. Add Parks £29.99 to Order",
				"17. Add Patchwork £18.50 to Order",
				"18. Add Photosynthesis £27.00 to Order",
				"19. Add Point Salad £12.75 to Order",
				"20. Add Sagrada £21.00 to Order",
				"21. Add Santorini £21.50 to Order",
				"22. Add Splendor £20.00 to Order",
				"23. Add Sushi Go! £6.00 to Order",
				"24. Add Takenoko £23.50 to Order",
				"25. Add The Crew £13.25 to Order",
				"26. Add Wingspan £28.00 to Order",
				"27. Complete Order",
				"Please enter a number between 1 and 27 inclusive."
				])
                .ThenInput("20\n")
                .CheckOutputContains([
				"How many copies of Sagrada would you like to add?",
				"Please enter a number between 1 and 25 inclusive."
				])
                .ThenInput("1\n")
                .CheckOutputContains([
				"Order From ErinsLuxuryGameEmporium.txt",
				"Current Order",
				"Splendor 9 units £180.00",
				"Sagrada 1 units £21.00",
				"Delivery £30.00",
				"Total £231.00",
				"1. Cancel Order",
				"2. Add 7 Wonders Duel £15.00 to Order",
				"3. Add Azul £22.00 to Order",
				"4. Add Calico £28.00 to Order",
				"5. Add Cascadia £24.50 to Order",
				"6. Add Codenames Duet £14.50 to Order",
				"7. Add Dixit £25.00 to Order",
				"8. Add Everdell £36.50 to Order",
				"9. Add Hanabi £10.50 to Order",
				"10. Add Hive £17.00 to Order",
				"11. Add Jaipur £14.25 to Order",
				"12. Add Kingdomino £16.00 to Order",
				"13. Add Lost Cities £13.50 to Order",
				"14. Add Love Letter £4.00 to Order",
				"15. Add Meadow £31.00 to Order",
				"16. Add Parks £29.99 to Order",
				"17. Add Patchwork £18.50 to Order",
				"18. Add Photosynthesis £27.00 to Order",
				"19. Add Point Salad £12.75 to Order",
				"20. Add Sagrada £21.00 to Order",
				"21. Add Santorini £21.50 to Order",
				"22. Add Splendor £20.00 to Order",
				"23. Add Sushi Go! £6.00 to Order",
				"24. Add Takenoko £23.50 to Order",
				"25. Add The Crew £13.25 to Order",
				"26. Add Wingspan £28.00 to Order",
				"27. Complete Order",
				"Please enter a number between 1 and 27 inclusive."
				])
                .ThenInput("15\n")
                .CheckOutputContains([
				"How many copies of Meadow would you like to add?",
				"Please enter a number between 1 and 25 inclusive."
				])
                .ThenInput("10\n")
                .CheckOutputContains([
				"Order From ErinsLuxuryGameEmporium.txt",
				"Current Order",
				"Splendor 9 units £180.00",
				"Sagrada 1 units £21.00",
				"Meadow 10 units £310.00",
				"Delivery £35.00",
				"Total £546.00",
				"1. Cancel Order",
				"2. Add 7 Wonders Duel £15.00 to Order",
				"3. Add Azul £22.00 to Order",
				"4. Add Calico £28.00 to Order",
				"5. Add Cascadia £24.50 to Order",
				"6. Add Codenames Duet £14.50 to Order",
				"7. Add Dixit £25.00 to Order",
				"8. Add Everdell £36.50 to Order",
				"9. Add Hanabi £10.50 to Order",
				"10. Add Hive £17.00 to Order",
				"11. Add Jaipur £14.25 to Order",
				"12. Add Kingdomino £16.00 to Order",
				"13. Add Lost Cities £13.50 to Order",
				"14. Add Love Letter £4.00 to Order",
				"15. Add Meadow £31.00 to Order",
				"16. Add Parks £29.99 to Order",
				"17. Add Patchwork £18.50 to Order",
				"18. Add Photosynthesis £27.00 to Order",
				"19. Add Point Salad £12.75 to Order",
				"20. Add Sagrada £21.00 to Order",
				"21. Add Santorini £21.50 to Order",
				"22. Add Splendor £20.00 to Order",
				"23. Add Sushi Go! £6.00 to Order",
				"24. Add Takenoko £23.50 to Order",
				"25. Add The Crew £13.25 to Order",
				"26. Add Wingspan £28.00 to Order",
				"27. Complete Order",
				"Please enter a number between 1 and 27 inclusive."
				])
                .ThenInput("8\n")
                .CheckOutputContains([
				"How many copies of Everdell would you like to add?",
				"Please enter a number between 1 and 25 inclusive."
				])
                .ThenInput("15\n")
                .CheckOutputContains([
				"Order From ErinsLuxuryGameEmporium.txt",
				"Current Order",
				"Splendor 9 units £180.00",
				"Sagrada 1 units £21.00",
				"Meadow 10 units £310.00",
				"Everdell 15 units £547.50",
				"Delivery £45.00",
				"Total £1,103.50",
				"1. Cancel Order",
				"2. Add 7 Wonders Duel £15.00 to Order",
				"3. Add Azul £22.00 to Order",
				"4. Add Calico £28.00 to Order",
				"5. Add Cascadia £24.50 to Order",
				"6. Add Codenames Duet £14.50 to Order",
				"7. Add Dixit £25.00 to Order",
				"8. Add Everdell £36.50 to Order",
				"9. Add Hanabi £10.50 to Order",
				"10. Add Hive £17.00 to Order",
				"11. Add Jaipur £14.25 to Order",
				"12. Add Kingdomino £16.00 to Order",
				"13. Add Lost Cities £13.50 to Order",
				"14. Add Love Letter £4.00 to Order",
				"15. Add Meadow £31.00 to Order",
				"16. Add Parks £29.99 to Order",
				"17. Add Patchwork £18.50 to Order",
				"18. Add Photosynthesis £27.00 to Order",
				"19. Add Point Salad £12.75 to Order",
				"20. Add Sagrada £21.00 to Order",
				"21. Add Santorini £21.50 to Order",
				"22. Add Splendor £20.00 to Order",
				"23. Add Sushi Go! £6.00 to Order",
				"24. Add Takenoko £23.50 to Order",
				"25. Add The Crew £13.25 to Order",
				"26. Add Wingspan £28.00 to Order",
				"27. Complete Order",
				"Please enter a number between 1 and 27 inclusive."
				])
                .ThenInput("27\n")
                .CheckOutputContains([
				"Order completed: games added to stock.",
				"Order Games From Supplier",
				"1. Exit Menu",
				"2. Order From Default Supplier",
				"3. Order From DodgyDavesGamesWarehouse.txt",
				"4. Order From ErinsLuxuryGameEmporium.txt",
				"5. Order From FrancescasWholesaleGames.txt",
				"Please enter a number between 1 and 5 inclusive."
				])
                .ThenInput("1\n")
                .CheckOutputContains([
				"Go to Empty Shop",
				"Welcome to Empty Shop",
				"1. Exit Menu",
				"2. Set Prices of Games in Stock",
				"3. Order Games From Supplier",
				"4. Sell Games To Customer",
				"5. Membership Management",
				"6. Cafe Table Management",
				"7. View Business Reports",
				"8. Save Shop",
				"Please enter a number between 1 and 8 inclusive."
				])
                .ThenInput("2\n")
                .CheckOutputContains([
				"Set Prices of Games in Stock",
				"35 Games in Stock.",
				"1. Exit Menu",
				"2. Everdell                                                 15      £150.00",
				"3. Meadow                                                   10      £150.00",
				"4. Sagrada                                                   1      £150.00",
				"5. Splendor                                                  9      £150.00",
				"Please enter a number between 1 and 5 inclusive."
				])
                .ThenInput("1\n")
                .CheckOutputContains([
				"Go to Empty Shop",
				"Welcome to Empty Shop",
				"1. Exit Menu",
				"2. Set Prices of Games in Stock",
				"3. Order Games From Supplier",
				"4. Sell Games To Customer",
				"5. Membership Management",
				"6. Cafe Table Management",
				"7. View Business Reports",
				"8. Save Shop",
				"Please enter a number between 1 and 8 inclusive."
				])
                .ThenInput("1\n")
                .CheckOutputContains([
				"Capstone Menu",
				"Empty Shop",
				"1. Exit Menu",
				"2. Empty Shop",
				"3. Default Shop",
				"4. Load Shop From SavedShop.txt",
				"Please enter a number between 1 and 4 inclusive."
				])
                .ThenInput("1\n")
                .CheckOutputContains([
				"Capstone Start Menu",
				"1. Exit Menu",
				"2. Tutorial Menu",
				"3. Capstone Menu",
				"Please enter a number between 1 and 3 inclusive."
				])
                .ThenInput("1\n")
                .ThenCheckFinished();
        }

		[Test]
		// In this test starting from an empty shop check summary and purchase report, then order five copies of azul and five copies of takenoko from erinss emporium, then check summary report and purchase report
		public void Test16_UsingEmptyShopFromErinsEmporiumOrderFiveCopiesOfAzulAndFiveCopiesOfTakenokoThenCheckSummaryAndPurchaseReports()
		{
			new TestHelper("In this test starting from an empty shop check summary and purchase report, then order five copies of azul and five copies of takenoko from erinss emporium, then check summary report and purchase report")
				.CheckOutputContains([
				"Capstone Start Menu",
				"1. Exit Menu",
				"2. Tutorial Menu",
				"3. Capstone Menu",
				"Please enter a number between 1 and 3 inclusive."
				])
				.ThenInput("3\n")
				.CheckOutputContains([
				"Capstone Menu",
				"Empty Shop",
				"1. Exit Menu",
				"2. Empty Shop",
				"3. Default Shop",
				"4. Load Shop From SavedShop.txt",
				"Please enter a number between 1 and 4 inclusive."
				])
				.ThenInput("2\n")
				.CheckOutputContains([
				"Go to Empty Shop",
				"Welcome to Empty Shop",
				"1. Exit Menu",
				"2. Set Prices of Games in Stock",
				"3. Order Games From Supplier",
				"4. Sell Games To Customer",
				"5. Membership Management",
				"6. Cafe Table Management",
				"7. View Business Reports",
				"8. Save Shop",
				"Please enter a number between 1 and 8 inclusive."
				])
				.ThenInput("7\n")
				.CheckOutputContains([
				"View Business Reports",
				"1. Exit Menu",
				"2. View Business Summary Report",
				"3. View Purchases Report",
				"4. View Sales Report",
				"5. View Cafe Report",
				"Please enter a number between 1 and 5 inclusive."
				])
				.ThenInput("2\n")
				.CheckOutputContains([
				"Business Summary Report:",
				"Total Cost of Purchases: £0.00",
				"Total Value of Game Sales: £0.00",
				"Total Value of Cafe Sales: £0.00",
				"Total Profit: £0.00",
				"Total Current Stock Cost: £0.00",
				"Total Stock Value: £0.00",
				"Total Potential Revenue: £0.00",
				"Total Potential Profit: £0.00",
				"Press enter to return to the previous menu."
				])
				.ThenInput("\n")
				.CheckOutputContains([
				"View Business Reports",
				"1. Exit Menu",
				"2. View Business Summary Report",
				"3. View Purchases Report",
				"4. View Sales Report",
				"5. View Cafe Report",
				"Please enter a number between 1 and 5 inclusive."
				])
				.ThenInput("3\n")
				.CheckOutputContains([
				"View Purchases Report",
				"1. Exit Menu",
				"Please enter a number between 1 and 1 inclusive."
				])
				.ThenInput("1\n")
				.CheckOutputContains([
				"View Business Reports",
				"1. Exit Menu",
				"2. View Business Summary Report",
				"3. View Purchases Report",
				"4. View Sales Report",
				"5. View Cafe Report",
				"Please enter a number between 1 and 5 inclusive."
				])
				.ThenInput("1\n")
				.CheckOutputContains([
				"Go to Empty Shop",
				"Welcome to Empty Shop",
				"1. Exit Menu",
				"2. Set Prices of Games in Stock",
				"3. Order Games From Supplier",
				"4. Sell Games To Customer",
				"5. Membership Management",
				"6. Cafe Table Management",
				"7. View Business Reports",
				"8. Save Shop",
				"Please enter a number between 1 and 8 inclusive."
				])
				.ThenInput("3\n")
				.CheckOutputContains([
				"Order Games From Supplier",
				"1. Exit Menu",
				"2. Order From Default Supplier",
				"3. Order From DodgyDavesGamesWarehouse.txt",
				"4. Order From ErinsLuxuryGameEmporium.txt",
				"5. Order From FrancescasWholesaleGames.txt",
				"Please enter a number between 1 and 5 inclusive."
				])
				.ThenInput("4\n")
				.CheckOutputContains([
				"Order From ErinsLuxuryGameEmporium.txt",
				"Current Order",
				"Delivery £0.00",
				"Total £0.00",
				"1. Cancel Order",
				"2. Add 7 Wonders Duel £15.00 to Order",
				"3. Add Azul £22.00 to Order",
				"4. Add Calico £28.00 to Order",
				"5. Add Cascadia £24.50 to Order",
				"6. Add Codenames Duet £14.50 to Order",
				"7. Add Dixit £25.00 to Order",
				"8. Add Everdell £36.50 to Order",
				"9. Add Hanabi £10.50 to Order",
				"10. Add Hive £17.00 to Order",
				"11. Add Jaipur £14.25 to Order",
				"12. Add Kingdomino £16.00 to Order",
				"13. Add Lost Cities £13.50 to Order",
				"14. Add Love Letter £4.00 to Order",
				"15. Add Meadow £31.00 to Order",
				"16. Add Parks £29.99 to Order",
				"17. Add Patchwork £18.50 to Order",
				"18. Add Photosynthesis £27.00 to Order",
				"19. Add Point Salad £12.75 to Order",
				"20. Add Sagrada £21.00 to Order",
				"21. Add Santorini £21.50 to Order",
				"22. Add Splendor £20.00 to Order",
				"23. Add Sushi Go! £6.00 to Order",
				"24. Add Takenoko £23.50 to Order",
				"25. Add The Crew £13.25 to Order",
				"26. Add Wingspan £28.00 to Order",
				"27. Complete Order",
				"Please enter a number between 1 and 27 inclusive."
				])
				.ThenInput("3\n")
				.CheckOutputContains([
				"How many copies of Azul would you like to add?",
				"Please enter a number between 1 and 25 inclusive."
				])
				.ThenInput("5\n")
				.CheckOutputContains([
				"Order From ErinsLuxuryGameEmporium.txt",
				"Current Order",
				"Azul 5 units £110.00",
				"Delivery £20.00",
				"Total £130.00",
				"1. Cancel Order",
				"2. Add 7 Wonders Duel £15.00 to Order",
				"3. Add Azul £22.00 to Order",
				"4. Add Calico £28.00 to Order",
				"5. Add Cascadia £24.50 to Order",
				"6. Add Codenames Duet £14.50 to Order",
				"7. Add Dixit £25.00 to Order",
				"8. Add Everdell £36.50 to Order",
				"9. Add Hanabi £10.50 to Order",
				"10. Add Hive £17.00 to Order",
				"11. Add Jaipur £14.25 to Order",
				"12. Add Kingdomino £16.00 to Order",
				"13. Add Lost Cities £13.50 to Order",
				"14. Add Love Letter £4.00 to Order",
				"15. Add Meadow £31.00 to Order",
				"16. Add Parks £29.99 to Order",
				"17. Add Patchwork £18.50 to Order",
				"18. Add Photosynthesis £27.00 to Order",
				"19. Add Point Salad £12.75 to Order",
				"20. Add Sagrada £21.00 to Order",
				"21. Add Santorini £21.50 to Order",
				"22. Add Splendor £20.00 to Order",
				"23. Add Sushi Go! £6.00 to Order",
				"24. Add Takenoko £23.50 to Order",
				"25. Add The Crew £13.25 to Order",
				"26. Add Wingspan £28.00 to Order",
				"27. Complete Order",
				"Please enter a number between 1 and 27 inclusive."
				])
				.ThenInput("24\n")
				.CheckOutputContains([
				"How many copies of Takenoko would you like to add?",
				"Please enter a number between 1 and 25 inclusive."
				])
				.ThenInput("5\n")
				.CheckOutputContains([
				"Order From ErinsLuxuryGameEmporium.txt",
				"Current Order",
				"Azul 5 units £110.00",
				"Takenoko 5 units £117.50",
				"Delivery £30.00",
				"Total £257.50",
				"1. Cancel Order",
				"2. Add 7 Wonders Duel £15.00 to Order",
				"3. Add Azul £22.00 to Order",
				"4. Add Calico £28.00 to Order",
				"5. Add Cascadia £24.50 to Order",
				"6. Add Codenames Duet £14.50 to Order",
				"7. Add Dixit £25.00 to Order",
				"8. Add Everdell £36.50 to Order",
				"9. Add Hanabi £10.50 to Order",
				"10. Add Hive £17.00 to Order",
				"11. Add Jaipur £14.25 to Order",
				"12. Add Kingdomino £16.00 to Order",
				"13. Add Lost Cities £13.50 to Order",
				"14. Add Love Letter £4.00 to Order",
				"15. Add Meadow £31.00 to Order",
				"16. Add Parks £29.99 to Order",
				"17. Add Patchwork £18.50 to Order",
				"18. Add Photosynthesis £27.00 to Order",
				"19. Add Point Salad £12.75 to Order",
				"20. Add Sagrada £21.00 to Order",
				"21. Add Santorini £21.50 to Order",
				"22. Add Splendor £20.00 to Order",
				"23. Add Sushi Go! £6.00 to Order",
				"24. Add Takenoko £23.50 to Order",
				"25. Add The Crew £13.25 to Order",
				"26. Add Wingspan £28.00 to Order",
				"27. Complete Order",
				"Please enter a number between 1 and 27 inclusive."
				])
				.ThenInput("27\n")
				.CheckOutputContains([
				"Order completed: games added to stock.",
				"Order Games From Supplier",
				"1. Exit Menu",
				"2. Order From Default Supplier",
				"3. Order From DodgyDavesGamesWarehouse.txt",
				"4. Order From ErinsLuxuryGameEmporium.txt",
				"5. Order From FrancescasWholesaleGames.txt",
				"Please enter a number between 1 and 5 inclusive."
				])
				.ThenInput("1\n")
				.CheckOutputContains([
				"Go to Empty Shop",
				"Welcome to Empty Shop",
				"1. Exit Menu",
				"2. Set Prices of Games in Stock",
				"3. Order Games From Supplier",
				"4. Sell Games To Customer",
				"5. Membership Management",
				"6. Cafe Table Management",
				"7. View Business Reports",
				"8. Save Shop",
				"Please enter a number between 1 and 8 inclusive."
				])
				.ThenInput("7\n")
				.CheckOutputContains([
				"View Business Reports",
				"1. Exit Menu",
				"2. View Business Summary Report",
				"3. View Purchases Report",
				"4. View Sales Report",
				"5. View Cafe Report",
				"Please enter a number between 1 and 5 inclusive."
				])
				.ThenInput("2\n")
				.CheckOutputContains([
				"Business Summary Report:",
				"Total Cost of Purchases: £257.50",
				"Total Value of Game Sales: £0.00",
				"Total Value of Cafe Sales: £0.00",
				"Total Profit: -£257.50",
				"Total Current Stock Cost: £227.50",
				"Total Stock Value: £1,500.00",
				"Total Potential Revenue: £1,500.00",
				"Total Potential Profit: £1,242.50",
				"Press enter to return to the previous menu."
				])
				.ThenInput("\n")
				.CheckOutputContains([
				"View Business Reports",
				"1. Exit Menu",
				"2. View Business Summary Report",
				"3. View Purchases Report",
				"4. View Sales Report",
				"5. View Cafe Report",
				"Please enter a number between 1 and 5 inclusive."
				])
				.ThenInput("3\n")
				.CheckOutputContains([
				"View Purchases Report",
				"1. Exit Menu",
				"2. Games Order of 10 games from Erins Luxury Game Emporium - £257.50",
				"Please enter a number between 1 and 2 inclusive."
				])
				.ThenInput("2\n")
				.CheckOutputContains([
				"Games Order of 10 games from Erins Luxury Game Emporium - £257.50",
				"Azul                                                      5 units at       £22.00 :      £110.00",
				"Takenoko                                                  5 units at       £23.50 :      £117.50",
				"Delivery Fee:       £30.00",
				"Press enter to return to the previous menu."
				])
				.ThenInput("\n")
				.CheckOutputContains([
				"View Purchases Report",
				"1. Exit Menu",
				"2. Games Order of 10 games from Erins Luxury Game Emporium - £257.50",
				"Please enter a number between 1 and 2 inclusive."
				])
				.ThenInput("1\n")
				.CheckOutputContains([
				"View Business Reports",
				"1. Exit Menu",
				"2. View Business Summary Report",
				"3. View Purchases Report",
				"4. View Sales Report",
				"5. View Cafe Report",
				"Please enter a number between 1 and 5 inclusive."
				])
				.ThenInput("1\n")
				.CheckOutputContains([
				"Go to Empty Shop",
				"Welcome to Empty Shop",
				"1. Exit Menu",
				"2. Set Prices of Games in Stock",
				"3. Order Games From Supplier",
				"4. Sell Games To Customer",
				"5. Membership Management",
				"6. Cafe Table Management",
				"7. View Business Reports",
				"8. Save Shop",
				"Please enter a number between 1 and 8 inclusive."
				])
				.ThenInput("1\n")
				.CheckOutputContains([
				"Capstone Menu",
				"Empty Shop",
				"1. Exit Menu",
				"2. Empty Shop",
				"3. Default Shop",
				"4. Load Shop From SavedShop.txt",
				"Please enter a number between 1 and 4 inclusive."
				])
				.ThenInput("1\n")
				.CheckOutputContains([
				"Capstone Start Menu",
				"1. Exit Menu",
				"2. Tutorial Menu",
				"3. Capstone Menu",
				"Please enter a number between 1 and 3 inclusive."
				])
				.ThenInput("1\n")
				.ThenCheckFinished();
		}

		[Test]
		// In this test load the empty shop and check the summary report and purchases report, then from supplier Dave order three copies of Cluedo and 5 copies of pandemic, then check the summary report and purchases report.
		public void Test17_UsingTheEmptyShopCheckUserCanOrderThreeCopiesOfCluedoAndFiveCopiesOfPandemic()
		{
			new TestHelper("In this test load the empty shop and check the summary report and purchases report, then from supplier Dave order three copies of Cluedo and 5 copies of pandemic, then check the summary report and purchases report.")
				.CheckOutputContains([
				"Capstone Start Menu",
				"1. Exit Menu",
				"2. Tutorial Menu",
				"3. Capstone Menu",
				"Please enter a number between 1 and 3 inclusive."
				])
				.ThenInput("3\n")
				.CheckOutputContains([
				"Capstone Menu",
				"Empty Shop",
				"1. Exit Menu",
				"2. Empty Shop",
				"3. Default Shop",
				"4. Load Shop From SavedShop.txt",
				"Please enter a number between 1 and 4 inclusive."
				])
				.ThenInput("2\n")
				.CheckOutputContains([
				"Go to Empty Shop",
				"Welcome to Empty Shop",
				"1. Exit Menu",
				"2. Set Prices of Games in Stock",
				"3. Order Games From Supplier",
				"4. Sell Games To Customer",
				"5. Membership Management",
				"6. Cafe Table Management",
				"7. View Business Reports",
				"8. Save Shop",
				"Please enter a number between 1 and 8 inclusive."
				])
				.ThenInput("7\n")
				.CheckOutputContains([
				"View Business Reports",
				"1. Exit Menu",
				"2. View Business Summary Report",
				"3. View Purchases Report",
				"4. View Sales Report",
				"5. View Cafe Report",
				"Please enter a number between 1 and 5 inclusive."
				])
				.ThenInput("2\n")
				.CheckOutputContains([
				"Business Summary Report:",
				"Total Cost of Purchases: £0.00",
				"Total Value of Game Sales: £0.00",
				"Total Value of Cafe Sales: £0.00",
				"Total Profit: £0.00",
				"Total Current Stock Cost: £0.00",
				"Total Stock Value: £0.00",
				"Total Potential Revenue: £0.00",
				"Total Potential Profit: £0.00",
				"Press enter to return to the previous menu."
				])
				.ThenInput("\n")
				.CheckOutputContains([
				"View Business Reports",
				"1. Exit Menu",
				"2. View Business Summary Report",
				"3. View Purchases Report",
				"4. View Sales Report",
				"5. View Cafe Report",
				"Please enter a number between 1 and 5 inclusive."
				])
				.ThenInput("3\n")
				.CheckOutputContains([
				"View Purchases Report",
				"1. Exit Menu",
				"Please enter a number between 1 and 1 inclusive."
				])
				.ThenInput("1\n")
				.CheckOutputContains([
				"View Business Reports",
				"1. Exit Menu",
				"2. View Business Summary Report",
				"3. View Purchases Report",
				"4. View Sales Report",
				"5. View Cafe Report",
				"Please enter a number between 1 and 5 inclusive."
				])
				.ThenInput("1\n")
				.CheckOutputContains([
				"Go to Empty Shop",
				"Welcome to Empty Shop",
				"1. Exit Menu",
				"2. Set Prices of Games in Stock",
				"3. Order Games From Supplier",
				"4. Sell Games To Customer",
				"5. Membership Management",
				"6. Cafe Table Management",
				"7. View Business Reports",
				"8. Save Shop",
				"Please enter a number between 1 and 8 inclusive."
				])
				.ThenInput("3\n")
				.CheckOutputContains([
				"Order Games From Supplier",
				"1. Exit Menu",
				"2. Order From Default Supplier",
				"3. Order From DodgyDavesGamesWarehouse.txt",
				"4. Order From ErinsLuxuryGameEmporium.txt",
				"5. Order From FrancescasWholesaleGames.txt",
				"Please enter a number between 1 and 5 inclusive."
				])
				.ThenInput("3\n")
				.CheckOutputContains([
				"Order From DodgyDavesGamesWarehouse.txt",
				"Current Order",
				"Delivery £0.00",
				"Total £0.00",
				"1. Cancel Order",
				"2. Add Battleship £11.00 to Order",
				"3. Add Carcassonne £21.50 to Order",
				"4. Add Catan £28.00 to Order",
				"5. Add Chess £28.00 to Order",
				"6. Add Cluedo £15.00 to Order",
				"7. Add Codenames £12.50 to Order",
				"8. Add Connect Four £8.00 to Order",
				"9. Add Dobble £7.99 to Order",
				"10. Add Guess Who £9.50 to Order",
				"11. Add Jaipur £13.50 to Order",
				"12. Add Monopoly £25.00 to Order",
				"13. Add Pandemic £23.00 to Order",
				"14. Add Risk £20.00 to Order",
				"15. Add Scrabble £30.00 to Order",
				"16. Add Ticket to Ride £24.00 to Order",
				"17. Add Uno £4.99 to Order",
				"18. Complete Order",
				"Please enter a number between 1 and 18 inclusive."
				])
				.ThenInput("6\n")
				.CheckOutputContains([
				"How many copies of Cluedo would you like to add?",
				"Please enter a number between 1 and 25 inclusive."
				])
				.ThenInput("3\n")
				.CheckOutputContains([
				"Order From DodgyDavesGamesWarehouse.txt",
				"Current Order",
				"Cluedo 3 units £45.00",
				"Delivery £15.00",
				"Total £60.00",
				"1. Cancel Order",
				"2. Add Battleship £11.00 to Order",
				"3. Add Carcassonne £21.50 to Order",
				"4. Add Catan £28.00 to Order",
				"5. Add Chess £28.00 to Order",
				"6. Add Cluedo £15.00 to Order",
				"7. Add Codenames £12.50 to Order",
				"8. Add Connect Four £8.00 to Order",
				"9. Add Dobble £7.99 to Order",
				"10. Add Guess Who £9.50 to Order",
				"11. Add Jaipur £13.50 to Order",
				"12. Add Monopoly £25.00 to Order",
				"13. Add Pandemic £23.00 to Order",
				"14. Add Risk £20.00 to Order",
				"15. Add Scrabble £30.00 to Order",
				"16. Add Ticket to Ride £24.00 to Order",
				"17. Add Uno £4.99 to Order",
				"18. Complete Order",
				"Please enter a number between 1 and 18 inclusive."
				])
				.ThenInput("13\n")
				.CheckOutputContains([
				"How many copies of Pandemic would you like to add?",
				"Please enter a number between 1 and 25 inclusive."
				])
				.ThenInput("5\n")
				.CheckOutputContains([
				"Order From DodgyDavesGamesWarehouse.txt",
				"Current Order",
				"Cluedo 3 units £45.00",
				"Pandemic 5 units £115.00",
				"Delivery £15.00",
				"Total £175.00",
				"1. Cancel Order",
				"2. Add Battleship £11.00 to Order",
				"3. Add Carcassonne £21.50 to Order",
				"4. Add Catan £28.00 to Order",
				"5. Add Chess £28.00 to Order",
				"6. Add Cluedo £15.00 to Order",
				"7. Add Codenames £12.50 to Order",
				"8. Add Connect Four £8.00 to Order",
				"9. Add Dobble £7.99 to Order",
				"10. Add Guess Who £9.50 to Order",
				"11. Add Jaipur £13.50 to Order",
				"12. Add Monopoly £25.00 to Order",
				"13. Add Pandemic £23.00 to Order",
				"14. Add Risk £20.00 to Order",
				"15. Add Scrabble £30.00 to Order",
				"16. Add Ticket to Ride £24.00 to Order",
				"17. Add Uno £4.99 to Order",
				"18. Complete Order",
				"Please enter a number between 1 and 18 inclusive."
				])
				.ThenInput("18\n")
				.CheckOutputContains([
				"Order completed: games added to stock.",
				"Order Games From Supplier",
				"1. Exit Menu",
				"2. Order From Default Supplier",
				"3. Order From DodgyDavesGamesWarehouse.txt",
				"4. Order From ErinsLuxuryGameEmporium.txt",
				"5. Order From FrancescasWholesaleGames.txt",
				"Please enter a number between 1 and 5 inclusive."
				])
				.ThenInput("1\n")
				.CheckOutputContains([
				"Go to Empty Shop",
				"Welcome to Empty Shop",
				"1. Exit Menu",
				"2. Set Prices of Games in Stock",
				"3. Order Games From Supplier",
				"4. Sell Games To Customer",
				"5. Membership Management",
				"6. Cafe Table Management",
				"7. View Business Reports",
				"8. Save Shop",
				"Please enter a number between 1 and 8 inclusive."
				])
				.ThenInput("7\n")
				.CheckOutputContains([
				"View Business Reports",
				"1. Exit Menu",
				"2. View Business Summary Report",
				"3. View Purchases Report",
				"4. View Sales Report",
				"5. View Cafe Report",
				"Please enter a number between 1 and 5 inclusive."
				])
				.ThenInput("2\n")
				.CheckOutputContains([
				"Business Summary Report:",
				"Total Cost of Purchases: £175.00",
				"Total Value of Game Sales: £0.00",
				"Total Value of Cafe Sales: £0.00",
				"Total Profit: -£175.00",
				"Total Current Stock Cost: £160.00",
				"Total Stock Value: £1,200.00",
				"Total Potential Revenue: £1,200.00",
				"Total Potential Profit: £1,025.00",
				"Press enter to return to the previous menu."
				])
				.ThenInput("\n")
				.CheckOutputContains([
				"View Business Reports",
				"1. Exit Menu",
				"2. View Business Summary Report",
				"3. View Purchases Report",
				"4. View Sales Report",
				"5. View Cafe Report",
				"Please enter a number between 1 and 5 inclusive."
				])
				.ThenInput("3\n")
				.CheckOutputContains([
				"View Purchases Report",
				"1. Exit Menu",
				"2. Games Order of 8 games from Dodgy Daves Games Warehouse - £175.00",
				"Please enter a number between 1 and 2 inclusive."
				])
				.ThenInput("2\n")
				.CheckOutputContains([
				"Games Order of 8 games from Dodgy Daves Games Warehouse - £175.00",
				"Cluedo                                                    3 units at       £15.00 :       £45.00",
				"Pandemic                                                  5 units at       £23.00 :      £115.00",
				"Delivery Fee:       £15.00",
				"Press enter to return to the previous menu."
				])
				.ThenInput("\n")
				.CheckOutputContains([
				"View Purchases Report",
				"1. Exit Menu",
				"2. Games Order of 8 games from Dodgy Daves Games Warehouse - £175.00",
				"Please enter a number between 1 and 2 inclusive."
				])
				.ThenInput("1\n")
				.CheckOutputContains([
				"View Business Reports",
				"1. Exit Menu",
				"2. View Business Summary Report",
				"3. View Purchases Report",
				"4. View Sales Report",
				"5. View Cafe Report",
				"Please enter a number between 1 and 5 inclusive."
				])
				.ThenInput("1\n")
				.CheckOutputContains([
				"Go to Empty Shop",
				"Welcome to Empty Shop",
				"1. Exit Menu",
				"2. Set Prices of Games in Stock",
				"3. Order Games From Supplier",
				"4. Sell Games To Customer",
				"5. Membership Management",
				"6. Cafe Table Management",
				"7. View Business Reports",
				"8. Save Shop",
				"Please enter a number between 1 and 8 inclusive."
				])
				.ThenInput("1\n")
				.CheckOutputContains([
				"Capstone Menu",
				"Empty Shop",
				"1. Exit Menu",
				"2. Empty Shop",
				"3. Default Shop",
				"4. Load Shop From SavedShop.txt",
				"Please enter a number between 1 and 4 inclusive."
				])
				.ThenInput("1\n")
				.CheckOutputContains([
				"Capstone Start Menu",
				"1. Exit Menu",
				"2. Tutorial Menu",
				"3. Capstone Menu",
				"Please enter a number between 1 and 3 inclusive."
				])
				.ThenInput("1\n")
				.ThenCheckFinished();
		}

		[Test]
		// In this test using an empty shop check the summary and purchases reports, then from the default supplier order make two separate orders, the first of 10 copies of chess and 10 copies of scrabble, and the second of 5 copies of monopoly and 6 copies of chess. Check the summary report and the purchase reports 
		public void Test18_UsingAnEmptyShopFromTheDefaultSupplierOrder10CopiesOfChessAnd10CopiesOfScrabbleThenOrder5CopiesOfMonopolyAnd6CopiesOfChessThenCheckSummaryAndPurchaseReports()
		{
			new TestHelper("In this test using an empty shop check the summary and purchases reports, then from the default supplier order make two separate orders, the first of 10 copies of chess and 10 copies of scrabble, and the second of 5 copies of monopoly and 6 copies of chess. Check the summary report and the purchase reports ")
				.CheckOutputContains([
				"Capstone Start Menu",
				"1. Exit Menu",
				"2. Tutorial Menu",
				"3. Capstone Menu",
				"Please enter a number between 1 and 3 inclusive."
				])
				.ThenInput("3\n")
				.CheckOutputContains([
				"Capstone Menu",
				"Empty Shop",
				"1. Exit Menu",
				"2. Empty Shop",
				"3. Default Shop",
				"4. Load Shop From SavedShop.txt",
				"Please enter a number between 1 and 4 inclusive."
				])
				.ThenInput("2\n")
				.CheckOutputContains([
				"Go to Empty Shop",
				"Welcome to Empty Shop",
				"1. Exit Menu",
				"2. Set Prices of Games in Stock",
				"3. Order Games From Supplier",
				"4. Sell Games To Customer",
				"5. Membership Management",
				"6. Cafe Table Management",
				"7. View Business Reports",
				"8. Save Shop",
				"Please enter a number between 1 and 8 inclusive."
				])
				.ThenInput("7\n")
				.CheckOutputContains([
				"View Business Reports",
				"1. Exit Menu",
				"2. View Business Summary Report",
				"3. View Purchases Report",
				"4. View Sales Report",
				"5. View Cafe Report",
				"Please enter a number between 1 and 5 inclusive."
				])
				.ThenInput("2\n")
				.CheckOutputContains([
				"Business Summary Report:",
				"Total Cost of Purchases: £0.00",
				"Total Value of Game Sales: £0.00",
				"Total Value of Cafe Sales: £0.00",
				"Total Profit: £0.00",
				"Total Current Stock Cost: £0.00",
				"Total Stock Value: £0.00",
				"Total Potential Revenue: £0.00",
				"Total Potential Profit: £0.00",
				"Press enter to return to the previous menu."
				])
				.ThenInput("\n")
				.CheckOutputContains([
				"View Business Reports",
				"1. Exit Menu",
				"2. View Business Summary Report",
				"3. View Purchases Report",
				"4. View Sales Report",
				"5. View Cafe Report",
				"Please enter a number between 1 and 5 inclusive."
				])
				.ThenInput("3\n")
				.CheckOutputContains([
				"View Purchases Report",
				"1. Exit Menu",
				"Please enter a number between 1 and 1 inclusive."
				])
				.ThenInput("1\n")
				.CheckOutputContains([
				"View Business Reports",
				"1. Exit Menu",
				"2. View Business Summary Report",
				"3. View Purchases Report",
				"4. View Sales Report",
				"5. View Cafe Report",
				"Please enter a number between 1 and 5 inclusive."
				])
				.ThenInput("1\n")
				.CheckOutputContains([
				"Go to Empty Shop",
				"Welcome to Empty Shop",
				"1. Exit Menu",
				"2. Set Prices of Games in Stock",
				"3. Order Games From Supplier",
				"4. Sell Games To Customer",
				"5. Membership Management",
				"6. Cafe Table Management",
				"7. View Business Reports",
				"8. Save Shop",
				"Please enter a number between 1 and 8 inclusive."
				])
				.ThenInput("3\n")
				.CheckOutputContains([
				"Order Games From Supplier",
				"1. Exit Menu",
				"2. Order From Default Supplier",
				"3. Order From DodgyDavesGamesWarehouse.txt",
				"4. Order From ErinsLuxuryGameEmporium.txt",
				"5. Order From FrancescasWholesaleGames.txt",
				"Please enter a number between 1 and 5 inclusive."
				])
				.ThenInput("2\n")
				.CheckOutputContains([
				"Order From Default Supplier",
				"Current Order",
				"Delivery £0.00",
				"Total £0.00",
				"1. Cancel Order",
				"2. Add Catan £40.00 to Order",
				"3. Add Chess £24.00 to Order",
				"4. Add Monopoly £36.00 to Order",
				"5. Add Scrabble £26.00 to Order",
				"6. Add Sushi Go! £10.00 to Order",
				"7. Complete Order",
				"Please enter a number between 1 and 7 inclusive."
				])
				.ThenInput("3\n")
				.CheckOutputContains([
				"How many copies of Chess would you like to add?",
				"Please enter a number between 1 and 25 inclusive."
				])
				.ThenInput("10\n")
				.CheckOutputContains([
				"Order From Default Supplier",
				"Current Order",
				"Chess 10 units £240.00",
				"Delivery £15.00",
				"Total £255.00",
				"1. Cancel Order",
				"2. Add Catan £40.00 to Order",
				"3. Add Chess £24.00 to Order",
				"4. Add Monopoly £36.00 to Order",
				"5. Add Scrabble £26.00 to Order",
				"6. Add Sushi Go! £10.00 to Order",
				"7. Complete Order",
				"Please enter a number between 1 and 7 inclusive."
				])
				.ThenInput("5\n")
				.CheckOutputContains([
				"How many copies of Scrabble would you like to add?",
				"Please enter a number between 1 and 25 inclusive."
				])
				.ThenInput("10\n")
				.CheckOutputContains([
				"Order From Default Supplier",
				"Current Order",
				"Chess 10 units £240.00",
				"Scrabble 10 units £260.00",
				"Delivery £30.00",
				"Total £530.00",
				"1. Cancel Order",
				"2. Add Catan £40.00 to Order",
				"3. Add Chess £24.00 to Order",
				"4. Add Monopoly £36.00 to Order",
				"5. Add Scrabble £26.00 to Order",
				"6. Add Sushi Go! £10.00 to Order",
				"7. Complete Order",
				"Please enter a number between 1 and 7 inclusive."
				])
				.ThenInput("7\n")
				.CheckOutputContains([
				"Order completed: games added to stock.",
				"Order Games From Supplier",
				"1. Exit Menu",
				"2. Order From Default Supplier",
				"3. Order From DodgyDavesGamesWarehouse.txt",
				"4. Order From ErinsLuxuryGameEmporium.txt",
				"5. Order From FrancescasWholesaleGames.txt",
				"Please enter a number between 1 and 5 inclusive."
				])
				.ThenInput("1\n")
				.CheckOutputContains([
				"Go to Empty Shop",
				"Welcome to Empty Shop",
				"1. Exit Menu",
				"2. Set Prices of Games in Stock",
				"3. Order Games From Supplier",
				"4. Sell Games To Customer",
				"5. Membership Management",
				"6. Cafe Table Management",
				"7. View Business Reports",
				"8. Save Shop",
				"Please enter a number between 1 and 8 inclusive."
				])
				.ThenInput("7\n")
				.CheckOutputContains([
				"View Business Reports",
				"1. Exit Menu",
				"2. View Business Summary Report",
				"3. View Purchases Report",
				"4. View Sales Report",
				"5. View Cafe Report",
				"Please enter a number between 1 and 5 inclusive."
				])
				.ThenInput("2\n")
				.CheckOutputContains([
				"Business Summary Report:",
				"Total Cost of Purchases: £530.00",
				"Total Value of Game Sales: £0.00",
				"Total Value of Cafe Sales: £0.00",
				"Total Profit: -£530.00",
				"Total Current Stock Cost: £500.00",
				"Total Stock Value: £3,000.00",
				"Total Potential Revenue: £3,000.00",
				"Total Potential Profit: £2,470.00",
				"Press enter to return to the previous menu."
				])
				.ThenInput("\n")
				.CheckOutputContains([
				"View Business Reports",
				"1. Exit Menu",
				"2. View Business Summary Report",
				"3. View Purchases Report",
				"4. View Sales Report",
				"5. View Cafe Report",
				"Please enter a number between 1 and 5 inclusive."
				])
				.ThenInput("1\n")
				.CheckOutputContains([
				"Go to Empty Shop",
				"Welcome to Empty Shop",
				"1. Exit Menu",
				"2. Set Prices of Games in Stock",
				"3. Order Games From Supplier",
				"4. Sell Games To Customer",
				"5. Membership Management",
				"6. Cafe Table Management",
				"7. View Business Reports",
				"8. Save Shop",
				"Please enter a number between 1 and 8 inclusive."
				])
				.ThenInput("3\n")
				.CheckOutputContains([
				"Order Games From Supplier",
				"1. Exit Menu",
				"2. Order From Default Supplier",
				"3. Order From DodgyDavesGamesWarehouse.txt",
				"4. Order From ErinsLuxuryGameEmporium.txt",
				"5. Order From FrancescasWholesaleGames.txt",
				"Please enter a number between 1 and 5 inclusive."
				])
				.ThenInput("2\n")
				.CheckOutputContains([
				"Order From Default Supplier",
				"Current Order",
				"Delivery £0.00",
				"Total £0.00",
				"1. Cancel Order",
				"2. Add Catan £40.00 to Order",
				"3. Add Chess £24.00 to Order",
				"4. Add Monopoly £36.00 to Order",
				"5. Add Scrabble £26.00 to Order",
				"6. Add Sushi Go! £10.00 to Order",
				"7. Complete Order",
				"Please enter a number between 1 and 7 inclusive."
				])
				.ThenInput("4\n")
				.CheckOutputContains([
				"How many copies of Monopoly would you like to add?",
				"Please enter a number between 1 and 25 inclusive."
				])
				.ThenInput("5\n")
				.CheckOutputContains([
				"Order From Default Supplier",
				"Current Order",
				"Monopoly 5 units £180.00",
				"Delivery £15.00",
				"Total £195.00",
				"1. Cancel Order",
				"2. Add Catan £40.00 to Order",
				"3. Add Chess £24.00 to Order",
				"4. Add Monopoly £36.00 to Order",
				"5. Add Scrabble £26.00 to Order",
				"6. Add Sushi Go! £10.00 to Order",
				"7. Complete Order",
				"Please enter a number between 1 and 7 inclusive."
				])
				.ThenInput("3\n")
				.CheckOutputContains([
				"How many copies of Chess would you like to add?",
				"Please enter a number between 1 and 25 inclusive."
				])
				.ThenInput("6\n")
				.CheckOutputContains([
				"Order From Default Supplier",
				"Current Order",
				"Monopoly 5 units £180.00",
				"Chess 6 units £144.00",
				"Delivery £30.00",
				"Total £354.00",
				"1. Cancel Order",
				"2. Add Catan £40.00 to Order",
				"3. Add Chess £24.00 to Order",
				"4. Add Monopoly £36.00 to Order",
				"5. Add Scrabble £26.00 to Order",
				"6. Add Sushi Go! £10.00 to Order",
				"7. Complete Order",
				"Please enter a number between 1 and 7 inclusive."
				])
				.ThenInput("7\n")
				.CheckOutputContains([
				"Order completed: games added to stock.",
				"Order Games From Supplier",
				"1. Exit Menu",
				"2. Order From Default Supplier",
				"3. Order From DodgyDavesGamesWarehouse.txt",
				"4. Order From ErinsLuxuryGameEmporium.txt",
				"5. Order From FrancescasWholesaleGames.txt",
				"Please enter a number between 1 and 5 inclusive."
				])
				.ThenInput("1\n")
				.CheckOutputContains([
				"Go to Empty Shop",
				"Welcome to Empty Shop",
				"1. Exit Menu",
				"2. Set Prices of Games in Stock",
				"3. Order Games From Supplier",
				"4. Sell Games To Customer",
				"5. Membership Management",
				"6. Cafe Table Management",
				"7. View Business Reports",
				"8. Save Shop",
				"Please enter a number between 1 and 8 inclusive."
				])
				.ThenInput("7\n")
				.CheckOutputContains([
				"View Business Reports",
				"1. Exit Menu",
				"2. View Business Summary Report",
				"3. View Purchases Report",
				"4. View Sales Report",
				"5. View Cafe Report",
				"Please enter a number between 1 and 5 inclusive."
				])
				.ThenInput("2\n")
				.CheckOutputContains([
				"Business Summary Report:",
				"Total Cost of Purchases: £884.00",
				"Total Value of Game Sales: £0.00",
				"Total Value of Cafe Sales: £0.00",
				"Total Profit: -£884.00",
				"Total Current Stock Cost: £824.00",
				"Total Stock Value: £4,650.00",
				"Total Potential Revenue: £4,650.00",
				"Total Potential Profit: £3,766.00",
				"Press enter to return to the previous menu."
				])
				.ThenInput("\n")
				.CheckOutputContains([
				"View Business Reports",
				"1. Exit Menu",
				"2. View Business Summary Report",
				"3. View Purchases Report",
				"4. View Sales Report",
				"5. View Cafe Report",
				"Please enter a number between 1 and 5 inclusive."
				])
				.ThenInput("3\n")
				.CheckOutputContains([
				"View Purchases Report",
				"1. Exit Menu",
				"2. Games Order of 20 games from Alex's Default Game Supplies - £530.00",
				"3. Games Order of 11 games from Alex's Default Game Supplies - £354.00",
				"Please enter a number between 1 and 3 inclusive."
				])
				.ThenInput("2\n")
				.CheckOutputContains([
				"Games Order of 20 games from Alex's Default Game Supplies - £530.00",
				"Chess                                                    10 units at       £24.00 :      £240.00",
				"Scrabble                                                 10 units at       £26.00 :      £260.00",
				"Delivery Fee:       £30.00",
				"Press enter to return to the previous menu."
				])
				.ThenInput("\n")
				.CheckOutputContains([
				"View Purchases Report",
				"1. Exit Menu",
				"2. Games Order of 20 games from Alex's Default Game Supplies - £530.00",
				"3. Games Order of 11 games from Alex's Default Game Supplies - £354.00",
				"Please enter a number between 1 and 3 inclusive."
				])
				.ThenInput("3\n")
				.CheckOutputContains([
				"Games Order of 11 games from Alex's Default Game Supplies - £354.00",
				"Monopoly                                                  5 units at       £36.00 :      £180.00",
				"Chess                                                     6 units at       £24.00 :      £144.00",
				"Delivery Fee:       £30.00",
				"Press enter to return to the previous menu."
				])
				.ThenInput("\n")
				.CheckOutputContains([
				"View Purchases Report",
				"1. Exit Menu",
				"2. Games Order of 20 games from Alex's Default Game Supplies - £530.00",
				"3. Games Order of 11 games from Alex's Default Game Supplies - £354.00",
				"Please enter a number between 1 and 3 inclusive."
				])
				.ThenInput("1\n")
				.CheckOutputContains([
				"View Business Reports",
				"1. Exit Menu",
				"2. View Business Summary Report",
				"3. View Purchases Report",
				"4. View Sales Report",
				"5. View Cafe Report",
				"Please enter a number between 1 and 5 inclusive."
				])
				.ThenInput("1\n")
				.CheckOutputContains([
				"Go to Empty Shop",
				"Welcome to Empty Shop",
				"1. Exit Menu",
				"2. Set Prices of Games in Stock",
				"3. Order Games From Supplier",
				"4. Sell Games To Customer",
				"5. Membership Management",
				"6. Cafe Table Management",
				"7. View Business Reports",
				"8. Save Shop",
				"Please enter a number between 1 and 8 inclusive."
				])
				.ThenInput("1\n")
				.CheckOutputContains([
				"Capstone Menu",
				"Empty Shop",
				"1. Exit Menu",
				"2. Empty Shop",
				"3. Default Shop",
				"4. Load Shop From SavedShop.txt",
				"Please enter a number between 1 and 4 inclusive."
				])
				.ThenInput("1\n")
				.CheckOutputContains([
				"Capstone Start Menu",
				"1. Exit Menu",
				"2. Tutorial Menu",
				"3. Capstone Menu",
				"Please enter a number between 1 and 3 inclusive."
				])
				.ThenInput("1\n")
				.ThenCheckFinished();
		}

		[Test]
        // In this test using the default shop check games stock, summary report and purchases report, then from the default supplier order 5 copies of chess, 6 copies of scrabble and 10 copies of monopoly, then recheck the games stock, summary report and purchases report
        public void Test19_UsingTheDefaultShopBuy5CopiesOfChess6CopiesOfScrabbleAnd10CopiesOfMonopolyThenCheckGamesStockAndSummaryAndPurchases()
        {
            new TestHelper("In this test using the default shop check games stock, summary report and purchases report, then from the default supplier order 5 copies of chess, 6 copies of scrabble and 10 copies of monopoly, then recheck the games stock, summary report and purchases report")
                .CheckOutputContains([
				"Capstone Start Menu",
				"1. Exit Menu",
				"2. Tutorial Menu",
				"3. Capstone Menu",
				"Please enter a number between 1 and 3 inclusive."
				])
                .ThenInput("3\n")
                .CheckOutputContains([
				"Capstone Menu",
				"Empty Shop",
				"1. Exit Menu",
				"2. Empty Shop",
				"3. Default Shop",
				"4. Load Shop From SavedShop.txt",
				"Please enter a number between 1 and 4 inclusive."
				])
                .ThenInput("3\n")
                .CheckOutputContains([
				"Go to Default Shop",
				"Welcome to Default Shop",
				"1. Exit Menu",
				"2. Set Prices of Games in Stock",
				"3. Order Games From Supplier",
				"4. Sell Games To Customer",
				"5. Membership Management",
				"6. Cafe Table Management",
				"7. View Business Reports",
				"8. Save Shop",
				"Please enter a number between 1 and 8 inclusive."
				])
                .ThenInput("2\n")
                .CheckOutputContains([
				"Set Prices of Games in Stock",
				"23 Games in Stock.",
				"1. Exit Menu",
				"2. Catan                                                     5       £40.00",
				"3. Chess                                                     4       £25.00",
				"4. Monopoly                                                  5       £34.00",
				"5. Scrabble                                                  4       £22.00",
				"6. Sushi Go!                                                 5       £12.00",
				"Please enter a number between 1 and 6 inclusive."
				])
                .ThenInput("1\n")
                .CheckOutputContains([
				"Go to Default Shop",
				"Welcome to Default Shop",
				"1. Exit Menu",
				"2. Set Prices of Games in Stock",
				"3. Order Games From Supplier",
				"4. Sell Games To Customer",
				"5. Membership Management",
				"6. Cafe Table Management",
				"7. View Business Reports",
				"8. Save Shop",
				"Please enter a number between 1 and 8 inclusive."
				])
                .ThenInput("7\n")
                .CheckOutputContains([
				"View Business Reports",
				"1. Exit Menu",
				"2. View Business Summary Report",
				"3. View Purchases Report",
				"4. View Sales Report",
				"5. View Cafe Report",
				"Please enter a number between 1 and 5 inclusive."
				])
                .ThenInput("2\n")
                .CheckOutputContains([
				"Business Summary Report:",
				"Total Cost of Purchases: £851.00",
				"Total Value of Game Sales: £0.00",
				"Total Value of Cafe Sales: £75.00",
				"Total Profit: -£776.00",
				"Total Current Stock Cost: £630.00",
				"Total Stock Value: £618.00",
				"Total Potential Revenue: £693.00",
				"Total Potential Profit: -£158.00",
				"Press enter to return to the previous menu."
				])
                .ThenInput("\n")
                .CheckOutputContains([
				"View Business Reports",
				"1. Exit Menu",
				"2. View Business Summary Report",
				"3. View Purchases Report",
				"4. View Sales Report",
				"5. View Cafe Report",
				"Please enter a number between 1 and 5 inclusive."
				])
                .ThenInput("3\n")
                .CheckOutputContains([
				"View Purchases Report",
				"1. Exit Menu",
				"2. Games Order of 30 games from Alex's Default Game Supplies - £851.00",
				"Please enter a number between 1 and 2 inclusive."
				])
                .ThenInput("1\n")
                .CheckOutputContains([
				"View Business Reports",
				"1. Exit Menu",
				"2. View Business Summary Report",
				"3. View Purchases Report",
				"4. View Sales Report",
				"5. View Cafe Report",
				"Please enter a number between 1 and 5 inclusive."
				])
                .ThenInput("1\n")
                .CheckOutputContains([
				"Go to Default Shop",
				"Welcome to Default Shop",
				"1. Exit Menu",
				"2. Set Prices of Games in Stock",
				"3. Order Games From Supplier",
				"4. Sell Games To Customer",
				"5. Membership Management",
				"6. Cafe Table Management",
				"7. View Business Reports",
				"8. Save Shop",
				"Please enter a number between 1 and 8 inclusive."
				])
                .ThenInput("3\n")
                .CheckOutputContains([
				"Order Games From Supplier",
				"1. Exit Menu",
				"2. Order From Default Supplier",
				"3. Order From DodgyDavesGamesWarehouse.txt",
				"4. Order From ErinsLuxuryGameEmporium.txt",
				"5. Order From FrancescasWholesaleGames.txt",
				"Please enter a number between 1 and 5 inclusive."
				])
                .ThenInput("2\n")
                .CheckOutputContains([
				"Order From Default Supplier",
				"Current Order",
				"Delivery £0.00",
				"Total £0.00",
				"1. Cancel Order",
				"2. Add Catan £40.00 to Order",
				"3. Add Chess £24.00 to Order",
				"4. Add Monopoly £36.00 to Order",
				"5. Add Scrabble £26.00 to Order",
				"6. Add Sushi Go! £10.00 to Order",
				"7. Complete Order",
				"Please enter a number between 1 and 7 inclusive."
				])
                .ThenInput("3\n")
                .CheckOutputContains([
				"How many copies of Chess would you like to add?",
				"Please enter a number between 1 and 25 inclusive."
				])
                .ThenInput("5\n")
                .CheckOutputContains([
				"Order From Default Supplier",
				"Current Order",
				"Chess 5 units £120.00",
				"Delivery £15.00",
				"Total £135.00",
				"1. Cancel Order",
				"2. Add Catan £40.00 to Order",
				"3. Add Chess £24.00 to Order",
				"4. Add Monopoly £36.00 to Order",
				"5. Add Scrabble £26.00 to Order",
				"6. Add Sushi Go! £10.00 to Order",
				"7. Complete Order",
				"Please enter a number between 1 and 7 inclusive."
				])
                .ThenInput("5\n")
                .CheckOutputContains([
				"How many copies of Scrabble would you like to add?",
				"Please enter a number between 1 and 25 inclusive."
				])
                .ThenInput("6\n")
                .CheckOutputContains([
				"Order From Default Supplier",
				"Current Order",
				"Chess 5 units £120.00",
				"Scrabble 6 units £156.00",
				"Delivery £30.00",
				"Total £306.00",
				"1. Cancel Order",
				"2. Add Catan £40.00 to Order",
				"3. Add Chess £24.00 to Order",
				"4. Add Monopoly £36.00 to Order",
				"5. Add Scrabble £26.00 to Order",
				"6. Add Sushi Go! £10.00 to Order",
				"7. Complete Order",
				"Please enter a number between 1 and 7 inclusive."
				])
                .ThenInput("4\n")
                .CheckOutputContains([
				"How many copies of Monopoly would you like to add?",
				"Please enter a number between 1 and 25 inclusive."
				])
                .ThenInput("10\n")
                .CheckOutputContains([
				"Order From Default Supplier",
				"Current Order",
				"Chess 5 units £120.00",
				"Scrabble 6 units £156.00",
				"Monopoly 10 units £360.00",
				"Delivery £30.00",
				"Total £666.00",
				"1. Cancel Order",
				"2. Add Catan £40.00 to Order",
				"3. Add Chess £24.00 to Order",
				"4. Add Monopoly £36.00 to Order",
				"5. Add Scrabble £26.00 to Order",
				"6. Add Sushi Go! £10.00 to Order",
				"7. Complete Order",
				"Please enter a number between 1 and 7 inclusive."
				])
                .ThenInput("7\n")
                .CheckOutputContains([
				"Order completed: games added to stock.",
				"Order Games From Supplier",
				"1. Exit Menu",
				"2. Order From Default Supplier",
				"3. Order From DodgyDavesGamesWarehouse.txt",
				"4. Order From ErinsLuxuryGameEmporium.txt",
				"5. Order From FrancescasWholesaleGames.txt",
				"Please enter a number between 1 and 5 inclusive."
				])
                .ThenInput("1\n")
                .CheckOutputContains([
				"Go to Default Shop",
				"Welcome to Default Shop",
				"1. Exit Menu",
				"2. Set Prices of Games in Stock",
				"3. Order Games From Supplier",
				"4. Sell Games To Customer",
				"5. Membership Management",
				"6. Cafe Table Management",
				"7. View Business Reports",
				"8. Save Shop",
				"Please enter a number between 1 and 8 inclusive."
				])
                .ThenInput("2\n")
                .CheckOutputContains([
				"Set Prices of Games in Stock",
				"44 Games in Stock.",
				"1. Exit Menu",
				"2. Catan                                                     5       £40.00",
				"3. Chess                                                     9       £25.00",
				"4. Monopoly                                                 15       £34.00",
				"5. Scrabble                                                 10       £22.00",
				"6. Sushi Go!                                                 5       £12.00",
				"Please enter a number between 1 and 6 inclusive."
				])
                .ThenInput("1\n")
                .CheckOutputContains([
				"Go to Default Shop",
				"Welcome to Default Shop",
				"1. Exit Menu",
				"2. Set Prices of Games in Stock",
				"3. Order Games From Supplier",
				"4. Sell Games To Customer",
				"5. Membership Management",
				"6. Cafe Table Management",
				"7. View Business Reports",
				"8. Save Shop",
				"Please enter a number between 1 and 8 inclusive."
				])
                .ThenInput("7\n")
                .CheckOutputContains([
				"View Business Reports",
				"1. Exit Menu",
				"2. View Business Summary Report",
				"3. View Purchases Report",
				"4. View Sales Report",
				"5. View Cafe Report",
				"Please enter a number between 1 and 5 inclusive."
				])
                .ThenInput("2\n")
                .CheckOutputContains([
				"Business Summary Report:",
				"Total Cost of Purchases: £1,517.00",
				"Total Value of Game Sales: £0.00",
				"Total Value of Cafe Sales: £75.00",
				"Total Profit: -£1,442.00",
				"Total Current Stock Cost: £1,266.00",
				"Total Stock Value: £1,215.00",
				"Total Potential Revenue: £1,290.00",
				"Total Potential Profit: -£227.00",
				"Press enter to return to the previous menu."
				])
                .ThenInput("\n")
                .CheckOutputContains([
				"View Business Reports",
				"1. Exit Menu",
				"2. View Business Summary Report",
				"3. View Purchases Report",
				"4. View Sales Report",
				"5. View Cafe Report",
				"Please enter a number between 1 and 5 inclusive."
				])
                .ThenInput("3\n")
                .CheckOutputContains([
				"View Purchases Report",
				"1. Exit Menu",
				"2. Games Order of 30 games from Alex's Default Game Supplies - £851.00",
				"3. Games Order of 21 games from Alex's Default Game Supplies - £666.00",
				"Please enter a number between 1 and 3 inclusive."
				])
                .ThenInput("2\n")
                .CheckOutputContains([
				"Games Order of 30 games from Alex's Default Game Supplies - £851.00",
				"Catan                                                     6 units at       £40.00 :      £240.00",
				"Chess                                                     6 units at       £24.00 :      £144.00",
				"Monopoly                                                  6 units at       £36.00 :      £216.00",
				"Scrabble                                                  6 units at       £26.00 :      £156.00",
				"Sushi Go!                                                 6 units at       £10.00 :       £60.00",
				"Delivery Fee:       £35.00",
				"Press enter to return to the previous menu."
				])
                .ThenInput("\n")
                .CheckOutputContains([
				"View Purchases Report",
				"1. Exit Menu",
				"2. Games Order of 30 games from Alex's Default Game Supplies - £851.00",
				"3. Games Order of 21 games from Alex's Default Game Supplies - £666.00",
				"Please enter a number between 1 and 3 inclusive."
				])
                .ThenInput("3\n")
                .CheckOutputContains([
				"Games Order of 21 games from Alex's Default Game Supplies - £666.00",
				"Chess                                                     5 units at       £24.00 :      £120.00",
				"Scrabble                                                  6 units at       £26.00 :      £156.00",
				"Monopoly                                                 10 units at       £36.00 :      £360.00",
				"Delivery Fee:       £30.00",
				"Press enter to return to the previous menu."
				])
                .ThenInput("\n")
                .CheckOutputContains([
				"View Purchases Report",
				"1. Exit Menu",
				"2. Games Order of 30 games from Alex's Default Game Supplies - £851.00",
				"3. Games Order of 21 games from Alex's Default Game Supplies - £666.00",
				"Please enter a number between 1 and 3 inclusive."
				])
                .ThenInput("1\n")
                .CheckOutputContains([
				"View Business Reports",
				"1. Exit Menu",
				"2. View Business Summary Report",
				"3. View Purchases Report",
				"4. View Sales Report",
				"5. View Cafe Report",
				"Please enter a number between 1 and 5 inclusive."
				])
                .ThenInput("1\n")
                .CheckOutputContains([
				"Go to Default Shop",
				"Welcome to Default Shop",
				"1. Exit Menu",
				"2. Set Prices of Games in Stock",
				"3. Order Games From Supplier",
				"4. Sell Games To Customer",
				"5. Membership Management",
				"6. Cafe Table Management",
				"7. View Business Reports",
				"8. Save Shop",
				"Please enter a number between 1 and 8 inclusive."
				])
                .ThenInput("1\n")
                .CheckOutputContains([
				"Capstone Menu",
				"Empty Shop",
				"1. Exit Menu",
				"2. Empty Shop",
				"3. Default Shop",
				"4. Load Shop From SavedShop.txt",
				"Please enter a number between 1 and 4 inclusive."
				])
                .ThenInput("1\n")
                .CheckOutputContains([
				"Capstone Start Menu",
				"1. Exit Menu",
				"2. Tutorial Menu",
				"3. Capstone Menu",
				"Please enter a number between 1 and 3 inclusive."
				])
                .ThenInput("1\n")
                .ThenCheckFinished();
        }


        [Test]
        // In this test from the default shop check the games in stock, summary report and purchases report, then make an order from Erin's Emporium and Dodgy Dave, then check stock, summary report and purchases report
        public void Test20_UsingTheDefaultShopPurchaseGamesFromErinsEmporiumAndDodgyDaveTheCheckSummaryAndPurchaseReports()
        {
            new TestHelper("In this test from the default shop check the games in stock, summary report and purchases report, then make an order from Erin's Emporium and Dodgy Dave, then check stock, summary report and purchases report")
                .CheckOutputContains([
				"Capstone Start Menu",
				"1. Exit Menu",
				"2. Tutorial Menu",
				"3. Capstone Menu",
				"Please enter a number between 1 and 3 inclusive."
				])
                .ThenInput("3\n")
                .CheckOutputContains([
				"Capstone Menu",
				"Empty Shop",
				"1. Exit Menu",
				"2. Empty Shop",
				"3. Default Shop",
				"4. Load Shop From SavedShop.txt",
				"Please enter a number between 1 and 4 inclusive."
				])
                .ThenInput("3\n")
                .CheckOutputContains([
				"Go to Default Shop",
				"Welcome to Default Shop",
				"1. Exit Menu",
				"2. Set Prices of Games in Stock",
				"3. Order Games From Supplier",
				"4. Sell Games To Customer",
				"5. Membership Management",
				"6. Cafe Table Management",
				"7. View Business Reports",
				"8. Save Shop",
				"Please enter a number between 1 and 8 inclusive."
				])
                .ThenInput("2\n")
                .CheckOutputContains([
				"Set Prices of Games in Stock",
				"23 Games in Stock.",
				"1. Exit Menu",
				"2. Catan                                                     5       £40.00",
				"3. Chess                                                     4       £25.00",
				"4. Monopoly                                                  5       £34.00",
				"5. Scrabble                                                  4       £22.00",
				"6. Sushi Go!                                                 5       £12.00",
				"Please enter a number between 1 and 6 inclusive."
				])
                .ThenInput("1\n")
                .CheckOutputContains([
				"Go to Default Shop",
				"Welcome to Default Shop",
				"1. Exit Menu",
				"2. Set Prices of Games in Stock",
				"3. Order Games From Supplier",
				"4. Sell Games To Customer",
				"5. Membership Management",
				"6. Cafe Table Management",
				"7. View Business Reports",
				"8. Save Shop",
				"Please enter a number between 1 and 8 inclusive."
				])
                .ThenInput("7\n")
                .CheckOutputContains([
				"View Business Reports",
				"1. Exit Menu",
				"2. View Business Summary Report",
				"3. View Purchases Report",
				"4. View Sales Report",
				"5. View Cafe Report",
				"Please enter a number between 1 and 5 inclusive."
				])
                .ThenInput("2\n")
                .CheckOutputContains([
				"Business Summary Report:",
				"Total Cost of Purchases: £851.00",
				"Total Value of Game Sales: £0.00",
				"Total Value of Cafe Sales: £75.00",
				"Total Profit: -£776.00",
				"Total Current Stock Cost: £630.00",
				"Total Stock Value: £618.00",
				"Total Potential Revenue: £693.00",
				"Total Potential Profit: -£158.00",
				"Press enter to return to the previous menu."
				])
                .ThenInput("\n")
                .CheckOutputContains([
				"View Business Reports",
				"1. Exit Menu",
				"2. View Business Summary Report",
				"3. View Purchases Report",
				"4. View Sales Report",
				"5. View Cafe Report",
				"Please enter a number between 1 and 5 inclusive."
				])
                .ThenInput("3\n")
                .CheckOutputContains([
				"View Purchases Report",
				"1. Exit Menu",
				"2. Games Order of 30 games from Alex's Default Game Supplies - £851.00",
				"Please enter a number between 1 and 2 inclusive."
				])
                .ThenInput("1\n")
                .CheckOutputContains([
				"View Business Reports",
				"1. Exit Menu",
				"2. View Business Summary Report",
				"3. View Purchases Report",
				"4. View Sales Report",
				"5. View Cafe Report",
				"Please enter a number between 1 and 5 inclusive."
				])
                .ThenInput("1\n")
                .CheckOutputContains([
				"Go to Default Shop",
				"Welcome to Default Shop",
				"1. Exit Menu",
				"2. Set Prices of Games in Stock",
				"3. Order Games From Supplier",
				"4. Sell Games To Customer",
				"5. Membership Management",
				"6. Cafe Table Management",
				"7. View Business Reports",
				"8. Save Shop",
				"Please enter a number between 1 and 8 inclusive."
				])
                .ThenInput("3\n")
                .CheckOutputContains([
				"Order Games From Supplier",
				"1. Exit Menu",
				"2. Order From Default Supplier",
				"3. Order From DodgyDavesGamesWarehouse.txt",
				"4. Order From ErinsLuxuryGameEmporium.txt",
				"5. Order From FrancescasWholesaleGames.txt",
				"Please enter a number between 1 and 5 inclusive."
				])
                .ThenInput("4\n")
                .CheckOutputContains([
				"Order From ErinsLuxuryGameEmporium.txt",
				"Current Order",
				"Delivery £0.00",
				"Total £0.00",
				"1. Cancel Order",
				"2. Add 7 Wonders Duel £15.00 to Order",
				"3. Add Azul £22.00 to Order",
				"4. Add Calico £28.00 to Order",
				"5. Add Cascadia £24.50 to Order",
				"6. Add Codenames Duet £14.50 to Order",
				"7. Add Dixit £25.00 to Order",
				"8. Add Everdell £36.50 to Order",
				"9. Add Hanabi £10.50 to Order",
				"10. Add Hive £17.00 to Order",
				"11. Add Jaipur £14.25 to Order",
				"12. Add Kingdomino £16.00 to Order",
				"13. Add Lost Cities £13.50 to Order",
				"14. Add Love Letter £4.00 to Order",
				"15. Add Meadow £31.00 to Order",
				"16. Add Parks £29.99 to Order",
				"17. Add Patchwork £18.50 to Order",
				"18. Add Photosynthesis £27.00 to Order",
				"19. Add Point Salad £12.75 to Order",
				"20. Add Sagrada £21.00 to Order",
				"21. Add Santorini £21.50 to Order",
				"22. Add Splendor £20.00 to Order",
				"23. Add Sushi Go! £6.00 to Order",
				"24. Add Takenoko £23.50 to Order",
				"25. Add The Crew £13.25 to Order",
				"26. Add Wingspan £28.00 to Order",
				"27. Complete Order",
				"Please enter a number between 1 and 27 inclusive."
				])
                .ThenInput("9\n")
                .CheckOutputContains([
				"How many copies of Hanabi would you like to add?",
				"Please enter a number between 1 and 25 inclusive."
				])
                .ThenInput("10\n")
                .CheckOutputContains([
				"Order From ErinsLuxuryGameEmporium.txt",
				"Current Order",
				"Hanabi 10 units £105.00",
				"Delivery £20.00",
				"Total £125.00",
				"1. Cancel Order",
				"2. Add 7 Wonders Duel £15.00 to Order",
				"3. Add Azul £22.00 to Order",
				"4. Add Calico £28.00 to Order",
				"5. Add Cascadia £24.50 to Order",
				"6. Add Codenames Duet £14.50 to Order",
				"7. Add Dixit £25.00 to Order",
				"8. Add Everdell £36.50 to Order",
				"9. Add Hanabi £10.50 to Order",
				"10. Add Hive £17.00 to Order",
				"11. Add Jaipur £14.25 to Order",
				"12. Add Kingdomino £16.00 to Order",
				"13. Add Lost Cities £13.50 to Order",
				"14. Add Love Letter £4.00 to Order",
				"15. Add Meadow £31.00 to Order",
				"16. Add Parks £29.99 to Order",
				"17. Add Patchwork £18.50 to Order",
				"18. Add Photosynthesis £27.00 to Order",
				"19. Add Point Salad £12.75 to Order",
				"20. Add Sagrada £21.00 to Order",
				"21. Add Santorini £21.50 to Order",
				"22. Add Splendor £20.00 to Order",
				"23. Add Sushi Go! £6.00 to Order",
				"24. Add Takenoko £23.50 to Order",
				"25. Add The Crew £13.25 to Order",
				"26. Add Wingspan £28.00 to Order",
				"27. Complete Order",
				"Please enter a number between 1 and 27 inclusive."
				])
                .ThenInput("16\n")
                .CheckOutputContains([
				"How many copies of Parks would you like to add?",
				"Please enter a number between 1 and 25 inclusive."
				])
                .ThenInput("10\n")
                .CheckOutputContains([
				"Order From ErinsLuxuryGameEmporium.txt",
				"Current Order",
				"Hanabi 10 units £105.00",
				"Parks 10 units £299.90",
				"Delivery £30.00",
				"Total £434.90",
				"1. Cancel Order",
				"2. Add 7 Wonders Duel £15.00 to Order",
				"3. Add Azul £22.00 to Order",
				"4. Add Calico £28.00 to Order",
				"5. Add Cascadia £24.50 to Order",
				"6. Add Codenames Duet £14.50 to Order",
				"7. Add Dixit £25.00 to Order",
				"8. Add Everdell £36.50 to Order",
				"9. Add Hanabi £10.50 to Order",
				"10. Add Hive £17.00 to Order",
				"11. Add Jaipur £14.25 to Order",
				"12. Add Kingdomino £16.00 to Order",
				"13. Add Lost Cities £13.50 to Order",
				"14. Add Love Letter £4.00 to Order",
				"15. Add Meadow £31.00 to Order",
				"16. Add Parks £29.99 to Order",
				"17. Add Patchwork £18.50 to Order",
				"18. Add Photosynthesis £27.00 to Order",
				"19. Add Point Salad £12.75 to Order",
				"20. Add Sagrada £21.00 to Order",
				"21. Add Santorini £21.50 to Order",
				"22. Add Splendor £20.00 to Order",
				"23. Add Sushi Go! £6.00 to Order",
				"24. Add Takenoko £23.50 to Order",
				"25. Add The Crew £13.25 to Order",
				"26. Add Wingspan £28.00 to Order",
				"27. Complete Order",
				"Please enter a number between 1 and 27 inclusive."
				])
                .ThenInput("21\n")
                .CheckOutputContains([
				"How many copies of Santorini would you like to add?",
				"Please enter a number between 1 and 25 inclusive."
				])
                .ThenInput("5\n")
                .CheckOutputContains([
				"Order From ErinsLuxuryGameEmporium.txt",
				"Current Order",
				"Hanabi 10 units £105.00",
				"Parks 10 units £299.90",
				"Santorini 5 units £107.50",
				"Delivery £35.00",
				"Total £547.40",
				"1. Cancel Order",
				"2. Add 7 Wonders Duel £15.00 to Order",
				"3. Add Azul £22.00 to Order",
				"4. Add Calico £28.00 to Order",
				"5. Add Cascadia £24.50 to Order",
				"6. Add Codenames Duet £14.50 to Order",
				"7. Add Dixit £25.00 to Order",
				"8. Add Everdell £36.50 to Order",
				"9. Add Hanabi £10.50 to Order",
				"10. Add Hive £17.00 to Order",
				"11. Add Jaipur £14.25 to Order",
				"12. Add Kingdomino £16.00 to Order",
				"13. Add Lost Cities £13.50 to Order",
				"14. Add Love Letter £4.00 to Order",
				"15. Add Meadow £31.00 to Order",
				"16. Add Parks £29.99 to Order",
				"17. Add Patchwork £18.50 to Order",
				"18. Add Photosynthesis £27.00 to Order",
				"19. Add Point Salad £12.75 to Order",
				"20. Add Sagrada £21.00 to Order",
				"21. Add Santorini £21.50 to Order",
				"22. Add Splendor £20.00 to Order",
				"23. Add Sushi Go! £6.00 to Order",
				"24. Add Takenoko £23.50 to Order",
				"25. Add The Crew £13.25 to Order",
				"26. Add Wingspan £28.00 to Order",
				"27. Complete Order",
				"Please enter a number between 1 and 27 inclusive."
				])
                .ThenInput("25\n")
                .CheckOutputContains([
				"How many copies of The Crew would you like to add?",
				"Please enter a number between 1 and 25 inclusive."
				])
                .ThenInput("12\n")
                .CheckOutputContains([
				"Order From ErinsLuxuryGameEmporium.txt",
				"Current Order",
				"Hanabi 10 units £105.00",
				"Parks 10 units £299.90",
				"Santorini 5 units £107.50",
				"The Crew 12 units £159.00",
				"Delivery £35.00",
				"Total £706.40",
				"1. Cancel Order",
				"2. Add 7 Wonders Duel £15.00 to Order",
				"3. Add Azul £22.00 to Order",
				"4. Add Calico £28.00 to Order",
				"5. Add Cascadia £24.50 to Order",
				"6. Add Codenames Duet £14.50 to Order",
				"7. Add Dixit £25.00 to Order",
				"8. Add Everdell £36.50 to Order",
				"9. Add Hanabi £10.50 to Order",
				"10. Add Hive £17.00 to Order",
				"11. Add Jaipur £14.25 to Order",
				"12. Add Kingdomino £16.00 to Order",
				"13. Add Lost Cities £13.50 to Order",
				"14. Add Love Letter £4.00 to Order",
				"15. Add Meadow £31.00 to Order",
				"16. Add Parks £29.99 to Order",
				"17. Add Patchwork £18.50 to Order",
				"18. Add Photosynthesis £27.00 to Order",
				"19. Add Point Salad £12.75 to Order",
				"20. Add Sagrada £21.00 to Order",
				"21. Add Santorini £21.50 to Order",
				"22. Add Splendor £20.00 to Order",
				"23. Add Sushi Go! £6.00 to Order",
				"24. Add Takenoko £23.50 to Order",
				"25. Add The Crew £13.25 to Order",
				"26. Add Wingspan £28.00 to Order",
				"27. Complete Order",
				"Please enter a number between 1 and 27 inclusive."
				])
                .ThenInput("27\n")
                .CheckOutputContains([
				"Order completed: games added to stock.",
				"Order Games From Supplier",
				"1. Exit Menu",
				"2. Order From Default Supplier",
				"3. Order From DodgyDavesGamesWarehouse.txt",
				"4. Order From ErinsLuxuryGameEmporium.txt",
				"5. Order From FrancescasWholesaleGames.txt",
				"Please enter a number between 1 and 5 inclusive."
				])
                .ThenInput("3\n")
                .CheckOutputContains([
				"Order From DodgyDavesGamesWarehouse.txt",
				"Current Order",
				"Delivery £0.00",
				"Total £0.00",
				"1. Cancel Order",
				"2. Add Battleship £11.00 to Order",
				"3. Add Carcassonne £21.50 to Order",
				"4. Add Catan £28.00 to Order",
				"5. Add Chess £28.00 to Order",
				"6. Add Cluedo £15.00 to Order",
				"7. Add Codenames £12.50 to Order",
				"8. Add Connect Four £8.00 to Order",
				"9. Add Dobble £7.99 to Order",
				"10. Add Guess Who £9.50 to Order",
				"11. Add Jaipur £13.50 to Order",
				"12. Add Monopoly £25.00 to Order",
				"13. Add Pandemic £23.00 to Order",
				"14. Add Risk £20.00 to Order",
				"15. Add Scrabble £30.00 to Order",
				"16. Add Ticket to Ride £24.00 to Order",
				"17. Add Uno £4.99 to Order",
				"18. Complete Order",
				"Please enter a number between 1 and 18 inclusive."
				])
                .ThenInput("10\n")
                .CheckOutputContains([
				"How many copies of Guess Who would you like to add?",
				"Please enter a number between 1 and 25 inclusive."
				])
                .ThenInput("5\n")
                .CheckOutputContains([
				"Order From DodgyDavesGamesWarehouse.txt",
				"Current Order",
				"Guess Who 5 units £47.50",
				"Delivery £15.00",
				"Total £62.50",
				"1. Cancel Order",
				"2. Add Battleship £11.00 to Order",
				"3. Add Carcassonne £21.50 to Order",
				"4. Add Catan £28.00 to Order",
				"5. Add Chess £28.00 to Order",
				"6. Add Cluedo £15.00 to Order",
				"7. Add Codenames £12.50 to Order",
				"8. Add Connect Four £8.00 to Order",
				"9. Add Dobble £7.99 to Order",
				"10. Add Guess Who £9.50 to Order",
				"11. Add Jaipur £13.50 to Order",
				"12. Add Monopoly £25.00 to Order",
				"13. Add Pandemic £23.00 to Order",
				"14. Add Risk £20.00 to Order",
				"15. Add Scrabble £30.00 to Order",
				"16. Add Ticket to Ride £24.00 to Order",
				"17. Add Uno £4.99 to Order",
				"18. Complete Order",
				"Please enter a number between 1 and 18 inclusive."
				])
                .ThenInput("14\n")
                .CheckOutputContains([
				"How many copies of Risk would you like to add?",
				"Please enter a number between 1 and 25 inclusive."
				])
                .ThenInput("8\n")
                .CheckOutputContains([
				"Order From DodgyDavesGamesWarehouse.txt",
				"Current Order",
				"Guess Who 5 units £47.50",
				"Risk 8 units £160.00",
				"Delivery £30.00",
				"Total £237.50",
				"1. Cancel Order",
				"2. Add Battleship £11.00 to Order",
				"3. Add Carcassonne £21.50 to Order",
				"4. Add Catan £28.00 to Order",
				"5. Add Chess £28.00 to Order",
				"6. Add Cluedo £15.00 to Order",
				"7. Add Codenames £12.50 to Order",
				"8. Add Connect Four £8.00 to Order",
				"9. Add Dobble £7.99 to Order",
				"10. Add Guess Who £9.50 to Order",
				"11. Add Jaipur £13.50 to Order",
				"12. Add Monopoly £25.00 to Order",
				"13. Add Pandemic £23.00 to Order",
				"14. Add Risk £20.00 to Order",
				"15. Add Scrabble £30.00 to Order",
				"16. Add Ticket to Ride £24.00 to Order",
				"17. Add Uno £4.99 to Order",
				"18. Complete Order",
				"Please enter a number between 1 and 18 inclusive."
				])
                .ThenInput("17\n")
                .CheckOutputContains([
				"How many copies of Uno would you like to add?",
				"Please enter a number between 1 and 25 inclusive."
				])
                .ThenInput("12\n")
                .CheckOutputContains([
				"Order From DodgyDavesGamesWarehouse.txt",
				"Current Order",
				"Guess Who 5 units £47.50",
				"Risk 8 units £160.00",
				"Uno 12 units £59.88",
				"Delivery £30.00",
				"Total £297.38",
				"1. Cancel Order",
				"2. Add Battleship £11.00 to Order",
				"3. Add Carcassonne £21.50 to Order",
				"4. Add Catan £28.00 to Order",
				"5. Add Chess £28.00 to Order",
				"6. Add Cluedo £15.00 to Order",
				"7. Add Codenames £12.50 to Order",
				"8. Add Connect Four £8.00 to Order",
				"9. Add Dobble £7.99 to Order",
				"10. Add Guess Who £9.50 to Order",
				"11. Add Jaipur £13.50 to Order",
				"12. Add Monopoly £25.00 to Order",
				"13. Add Pandemic £23.00 to Order",
				"14. Add Risk £20.00 to Order",
				"15. Add Scrabble £30.00 to Order",
				"16. Add Ticket to Ride £24.00 to Order",
				"17. Add Uno £4.99 to Order",
				"18. Complete Order",
				"Please enter a number between 1 and 18 inclusive."
				])
                .ThenInput("18\n")
                .CheckOutputContains([
				"Order completed: games added to stock.",
				"Order Games From Supplier",
				"1. Exit Menu",
				"2. Order From Default Supplier",
				"3. Order From DodgyDavesGamesWarehouse.txt",
				"4. Order From ErinsLuxuryGameEmporium.txt",
				"5. Order From FrancescasWholesaleGames.txt",
				"Please enter a number between 1 and 5 inclusive."
				])
                .ThenInput("1\n")
                .CheckOutputContains([
				"Go to Default Shop",
				"Welcome to Default Shop",
				"1. Exit Menu",
				"2. Set Prices of Games in Stock",
				"3. Order Games From Supplier",
				"4. Sell Games To Customer",
				"5. Membership Management",
				"6. Cafe Table Management",
				"7. View Business Reports",
				"8. Save Shop",
				"Please enter a number between 1 and 8 inclusive."
				])
                .ThenInput("2\n")
                .CheckOutputContains([
				"Set Prices of Games in Stock",
				"85 Games in Stock.",
				"1. Exit Menu",
				"2. Catan                                                     5       £40.00",
				"3. Chess                                                     4       £25.00",
				"4. Guess Who                                                 5      £150.00",
				"5. Hanabi                                                   10      £150.00",
				"6. Monopoly                                                  5       £34.00",
				"7. Parks                                                    10      £150.00",
				"8. Risk                                                      8      £150.00",
				"9. Santorini                                                 5      £150.00",
				"10. Scrabble                                                  4       £22.00",
				"11. Sushi Go!                                                 5       £12.00",
				"12. The Crew                                                 12      £150.00",
				"13. Uno                                                      12      £150.00",
				"Please enter a number between 1 and 13 inclusive."
				])
                .ThenInput("1\n")
                .CheckOutputContains([
				"Go to Default Shop",
				"Welcome to Default Shop",
				"1. Exit Menu",
				"2. Set Prices of Games in Stock",
				"3. Order Games From Supplier",
				"4. Sell Games To Customer",
				"5. Membership Management",
				"6. Cafe Table Management",
				"7. View Business Reports",
				"8. Save Shop",
				"Please enter a number between 1 and 8 inclusive."
				])
                .ThenInput("7\n")
                .CheckOutputContains([
				"View Business Reports",
				"1. Exit Menu",
				"2. View Business Summary Report",
				"3. View Purchases Report",
				"4. View Sales Report",
				"5. View Cafe Report",
				"Please enter a number between 1 and 5 inclusive."
				])
                .ThenInput("2\n")
                .CheckOutputContains([
				"Business Summary Report:",
				"Total Cost of Purchases: £1,854.78",
				"Total Value of Game Sales: £0.00",
				"Total Value of Cafe Sales: £75.00",
				"Total Profit: -£1,779.78",
				"Total Current Stock Cost: £1,568.78",
				"Total Stock Value: £9,918.00",
				"Total Potential Revenue: £9,993.00",
				"Total Potential Profit: £8,138.22",
				"Press enter to return to the previous menu."
				])
                .ThenInput("\n")
                .CheckOutputContains([
				"View Business Reports",
				"1. Exit Menu",
				"2. View Business Summary Report",
				"3. View Purchases Report",
				"4. View Sales Report",
				"5. View Cafe Report",
				"Please enter a number between 1 and 5 inclusive."
				])
                .ThenInput("3\n")
                .CheckOutputContains([
				"View Purchases Report",
				"1. Exit Menu",
				"2. Games Order of 30 games from Alex's Default Game Supplies - £851.00",
				"3. Games Order of 37 games from Erins Luxury Game Emporium - £706.40",
				"4. Games Order of 25 games from Dodgy Daves Games Warehouse - £297.38",
				"Please enter a number between 1 and 4 inclusive."
				])
                .ThenInput("3\n")
                .CheckOutputContains([
				"Games Order of 37 games from Erins Luxury Game Emporium - £706.40",
				"Hanabi                                                   10 units at       £10.50 :      £105.00",
				"Parks                                                    10 units at       £29.99 :      £299.90",
				"Santorini                                                 5 units at       £21.50 :      £107.50",
				"The Crew                                                 12 units at       £13.25 :      £159.00",
				"Delivery Fee:       £35.00",
				"Press enter to return to the previous menu."
				])
                .ThenInput("\n")
                .CheckOutputContains([
				"View Purchases Report",
				"1. Exit Menu",
				"2. Games Order of 30 games from Alex's Default Game Supplies - £851.00",
				"3. Games Order of 37 games from Erins Luxury Game Emporium - £706.40",
				"4. Games Order of 25 games from Dodgy Daves Games Warehouse - £297.38",
				"Please enter a number between 1 and 4 inclusive."
				])
                .ThenInput("4\n")
                .CheckOutputContains([
				"Games Order of 25 games from Dodgy Daves Games Warehouse - £297.38",
				"Guess Who                                                 5 units at        £9.50 :       £47.50",
				"Risk                                                      8 units at       £20.00 :      £160.00",
				"Uno                                                      12 units at        £4.99 :       £59.88",
				"Delivery Fee:       £30.00",
				"Press enter to return to the previous menu."
				])
                .ThenInput("\n")
                .CheckOutputContains([
				"View Purchases Report",
				"1. Exit Menu",
				"2. Games Order of 30 games from Alex's Default Game Supplies - £851.00",
				"3. Games Order of 37 games from Erins Luxury Game Emporium - £706.40",
				"4. Games Order of 25 games from Dodgy Daves Games Warehouse - £297.38",
				"Please enter a number between 1 and 4 inclusive."
				])
                .ThenInput("1\n")
                .CheckOutputContains([
				"View Business Reports",
				"1. Exit Menu",
				"2. View Business Summary Report",
				"3. View Purchases Report",
				"4. View Sales Report",
				"5. View Cafe Report",
				"Please enter a number between 1 and 5 inclusive."
				])
                .ThenInput("1\n")
                .CheckOutputContains([
				"Go to Default Shop",
				"Welcome to Default Shop",
				"1. Exit Menu",
				"2. Set Prices of Games in Stock",
				"3. Order Games From Supplier",
				"4. Sell Games To Customer",
				"5. Membership Management",
				"6. Cafe Table Management",
				"7. View Business Reports",
				"8. Save Shop",
				"Please enter a number between 1 and 8 inclusive."
				])
                .ThenInput("1\n")
                .CheckOutputContains([
				"Capstone Menu",
				"Empty Shop",
				"1. Exit Menu",
				"2. Empty Shop",
				"3. Default Shop",
				"4. Load Shop From SavedShop.txt",
				"Please enter a number between 1 and 4 inclusive."
				])
                .ThenInput("1\n")
                .CheckOutputContains([
				"Capstone Start Menu",
				"1. Exit Menu",
				"2. Tutorial Menu",
				"3. Capstone Menu",
				"Please enter a number between 1 and 3 inclusive."
				])
                .ThenInput("1\n")
                .ThenCheckFinished();
        }


	}
}
