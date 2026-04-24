namespace CapstoneTestProject.CapstoneTests.DetailedMarkingWorkflows
{
	[TestFixture]
	[NonParallelizable]
	internal class TestGroup2_SellingGamesToCustomersTests
	{
        [Test]
        // In the test using the default shop check stock, then sell one copy of chess, then check stock
        public void Test01_UsingDefaultShopSell1CopyOfChess()
        {
            new TestHelper("In the test using the default shop check stock, then sell one copy of chess, then check stock")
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
                .ThenInput("4\n")
                .CheckOutputContains([
				"Sell Games To Customer",
				"Order for Unknown Customer: Total = £0.00",
				"Games in Order:",
				"Total: £0.00",
				"1. Cancel Order",
				"2. Add Catan £40.00 to Order",
				"3. Add Chess £25.00 to Order",
				"4. Add Monopoly £34.00 to Order",
				"5. Add Scrabble £22.00 to Order",
				"6. Add Sushi Go! £12.00 to Order",
				"7. Add Member To Order",
				"8. Complete Order",
				"Please enter a number between 1 and 8 inclusive."
				])
                .ThenInput("3\n")
                .CheckOutputContains([
				"Chess added to order",
				"Sell Games To Customer",
				"Order for Unknown Customer: Total = £25.00",
				"Games in Order:",
				"Chess                                              :       £25.00",
				"Total: £25.00",
				"1. Cancel Order",
				"2. Add Catan £40.00 to Order",
				"3. Add Chess £25.00 to Order",
				"4. Add Monopoly £34.00 to Order",
				"5. Add Scrabble £22.00 to Order",
				"6. Add Sushi Go! £12.00 to Order",
				"7. Add Member To Order",
				"8. Complete Order",
				"Please enter a number between 1 and 8 inclusive."
				])
                .ThenInput("8\n")
                .CheckOutputContains([
				"Order completed. Games removed from stock",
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
				"22 Games in Stock.",
				"1. Exit Menu",
				"2. Catan                                                     5       £40.00",
				"3. Chess                                                     3       £25.00",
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
        // Using Default shop sell chess catan and monopoly to check discount applied
        public void Test02_UsingDefaultShopSellChessCatanAndMonopolyToCheckDiscount()
        {
            new TestHelper("Using Default shop sell chess catan and monopoly to check discount applied")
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
                .ThenInput("4\n")
                .CheckOutputContains([
				"Sell Games To Customer",
				"Order for Unknown Customer: Total = £0.00",
				"Games in Order:",
				"Total: £0.00",
				"1. Cancel Order",
				"2. Add Catan £40.00 to Order",
				"3. Add Chess £25.00 to Order",
				"4. Add Monopoly £34.00 to Order",
				"5. Add Scrabble £22.00 to Order",
				"6. Add Sushi Go! £12.00 to Order",
				"7. Add Member To Order",
				"8. Complete Order",
				"Please enter a number between 1 and 8 inclusive."
				])
                .ThenInput("2\n")
                .CheckOutputContains([
				"Catan added to order",
				"Sell Games To Customer",
				"Order for Unknown Customer: Total = £40.00",
				"Games in Order:",
				"Catan                                              :       £40.00",
				"Total: £40.00",
				"1. Cancel Order",
				"2. Add Catan £40.00 to Order",
				"3. Add Chess £25.00 to Order",
				"4. Add Monopoly £34.00 to Order",
				"5. Add Scrabble £22.00 to Order",
				"6. Add Sushi Go! £12.00 to Order",
				"7. Add Member To Order",
				"8. Complete Order",
				"Please enter a number between 1 and 8 inclusive."
				])
                .ThenInput("3\n")
                .CheckOutputContains([
				"Chess added to order",
				"Sell Games To Customer",
				"Order for Unknown Customer: Total = £65.00",
				"Games in Order:",
				"Catan                                              :       £40.00",
				"Chess                                              :       £25.00",
				"Total: £65.00",
				"1. Cancel Order",
				"2. Add Catan £40.00 to Order",
				"3. Add Chess £25.00 to Order",
				"4. Add Monopoly £34.00 to Order",
				"5. Add Scrabble £22.00 to Order",
				"6. Add Sushi Go! £12.00 to Order",
				"7. Add Member To Order",
				"8. Complete Order",
				"Please enter a number between 1 and 8 inclusive."
				])
                .ThenInput("4\n")
                .CheckOutputContains([
				"Monopoly added to order",
				"Sell Games To Customer",
				"Order for Unknown Customer: Total = £97.00",
				"Games in Order:",
				"Catan                                              :       £40.00",
				"Chess                                              :       £25.00",
				"Monopoly                                           :       £34.00",
				"3 or more games - £2.00 discount",
				"Total: £97.00",
				"1. Cancel Order",
				"2. Add Catan £40.00 to Order",
				"3. Add Chess £25.00 to Order",
				"4. Add Monopoly £34.00 to Order",
				"5. Add Scrabble £22.00 to Order",
				"6. Add Sushi Go! £12.00 to Order",
				"7. Add Member To Order",
				"8. Complete Order",
				"Please enter a number between 1 and 8 inclusive."
				])
                .ThenInput("8\n")
                .CheckOutputContains([
				"Order completed. Games removed from stock",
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
				"20 Games in Stock.",
				"1. Exit Menu",
				"2. Catan                                                     4       £40.00",
				"3. Chess                                                     3       £25.00",
				"4. Monopoly                                                  4       £34.00",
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
        // In this test start with the default shop, then check stock, then sell Chess, Catan, Monopoly, Scrabble and Sushi Go, check discount is applied, then check stock again
        public void Test03_UsingDefaultShopSellChessCatanMonopolyScrabbleAndSushiGoToCheckDiscount()
        {
            new TestHelper("In this test start with the default shop, then check stock, then sell Chess, Catan, Monopoly, Scrabble and Sushi Go, check discount is applied, then check stock again")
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
                .ThenInput("4\n")
                .CheckOutputContains([
				"Sell Games To Customer",
				"Order for Unknown Customer: Total = £0.00",
				"Games in Order:",
				"Total: £0.00",
				"1. Cancel Order",
				"2. Add Catan £40.00 to Order",
				"3. Add Chess £25.00 to Order",
				"4. Add Monopoly £34.00 to Order",
				"5. Add Scrabble £22.00 to Order",
				"6. Add Sushi Go! £12.00 to Order",
				"7. Add Member To Order",
				"8. Complete Order",
				"Please enter a number between 1 and 8 inclusive."
				])
                .ThenInput("2\n")
                .CheckOutputContains([
				"Catan added to order",
				"Sell Games To Customer",
				"Order for Unknown Customer: Total = £40.00",
				"Games in Order:",
				"Catan                                              :       £40.00",
				"Total: £40.00",
				"1. Cancel Order",
				"2. Add Catan £40.00 to Order",
				"3. Add Chess £25.00 to Order",
				"4. Add Monopoly £34.00 to Order",
				"5. Add Scrabble £22.00 to Order",
				"6. Add Sushi Go! £12.00 to Order",
				"7. Add Member To Order",
				"8. Complete Order",
				"Please enter a number between 1 and 8 inclusive."
				])
                .ThenInput("3\n")
                .CheckOutputContains([
				"Chess added to order",
				"Sell Games To Customer",
				"Order for Unknown Customer: Total = £65.00",
				"Games in Order:",
				"Catan                                              :       £40.00",
				"Chess                                              :       £25.00",
				"Total: £65.00",
				"1. Cancel Order",
				"2. Add Catan £40.00 to Order",
				"3. Add Chess £25.00 to Order",
				"4. Add Monopoly £34.00 to Order",
				"5. Add Scrabble £22.00 to Order",
				"6. Add Sushi Go! £12.00 to Order",
				"7. Add Member To Order",
				"8. Complete Order",
				"Please enter a number between 1 and 8 inclusive."
				])
                .ThenInput("4\n")
                .CheckOutputContains([
				"Monopoly added to order",
				"Sell Games To Customer",
				"Order for Unknown Customer: Total = £97.00",
				"Games in Order:",
				"Catan                                              :       £40.00",
				"Chess                                              :       £25.00",
				"Monopoly                                           :       £34.00",
				"3 or more games - £2.00 discount",
				"Total: £97.00",
				"1. Cancel Order",
				"2. Add Catan £40.00 to Order",
				"3. Add Chess £25.00 to Order",
				"4. Add Monopoly £34.00 to Order",
				"5. Add Scrabble £22.00 to Order",
				"6. Add Sushi Go! £12.00 to Order",
				"7. Add Member To Order",
				"8. Complete Order",
				"Please enter a number between 1 and 8 inclusive."
				])
                .ThenInput("5\n")
                .CheckOutputContains([
				"Scrabble added to order",
				"Sell Games To Customer",
				"Order for Unknown Customer: Total = £119.00",
				"Games in Order:",
				"Catan                                              :       £40.00",
				"Chess                                              :       £25.00",
				"Monopoly                                           :       £34.00",
				"Scrabble                                           :       £22.00",
				"3 or more games - £2.00 discount",
				"Total: £119.00",
				"1. Cancel Order",
				"2. Add Catan £40.00 to Order",
				"3. Add Chess £25.00 to Order",
				"4. Add Monopoly £34.00 to Order",
				"5. Add Scrabble £22.00 to Order",
				"6. Add Sushi Go! £12.00 to Order",
				"7. Add Member To Order",
				"8. Complete Order",
				"Please enter a number between 1 and 8 inclusive."
				])
                .ThenInput("6\n")
                .CheckOutputContains([
				"Sushi Go! added to order",
				"Sell Games To Customer",
				"Order for Unknown Customer: Total = £128.00",
				"Games in Order:",
				"Catan                                              :       £40.00",
				"Chess                                              :       £25.00",
				"Monopoly                                           :       £34.00",
				"Scrabble                                           :       £22.00",
				"Sushi Go!                                          :       £12.00",
				"5 or more games - £5.00 discount",
				"Total: £128.00",
				"1. Cancel Order",
				"2. Add Catan £40.00 to Order",
				"3. Add Chess £25.00 to Order",
				"4. Add Monopoly £34.00 to Order",
				"5. Add Scrabble £22.00 to Order",
				"6. Add Sushi Go! £12.00 to Order",
				"7. Add Member To Order",
				"8. Complete Order",
				"Please enter a number between 1 and 8 inclusive."
				])
                .ThenInput("8\n")
                .CheckOutputContains([
				"Order completed. Games removed from stock",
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
				"18 Games in Stock.",
				"1. Exit Menu",
				"2. Catan                                                     4       £40.00",
				"3. Chess                                                     3       £25.00",
				"4. Monopoly                                                  4       £34.00",
				"5. Scrabble                                                  3       £22.00",
				"6. Sushi Go!                                                 4       £12.00",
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
        // In this test from the default shop increase the price of Chess to £35, then sell a copy of chess, then check stock again
        public void Test04_UsingTheDefaultShopCheckTheStockChangeThePriceOfChessThenSellCopy()
        {
            new TestHelper("In this test from the default shop increase the price of Chess to £35, then sell a copy of chess, then check stock again")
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
                .ThenInput("3\n")
                .CheckOutputContains([
				"What is the new price for Chess?",
				"Please enter a number between 5 and 150 inclusive."
				])
                .ThenInput("35\n")
                .CheckOutputContains([
				"Set Prices of Games in Stock",
				"23 Games in Stock.",
				"1. Exit Menu",
				"2. Catan                                                     5       £40.00",
				"3. Chess                                                     4       £35.00",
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
                .ThenInput("4\n")
                .CheckOutputContains([
				"Sell Games To Customer",
				"Order for Unknown Customer: Total = £0.00",
				"Games in Order:",
				"Total: £0.00",
				"1. Cancel Order",
				"2. Add Catan £40.00 to Order",
				"3. Add Chess £35.00 to Order",
				"4. Add Monopoly £34.00 to Order",
				"5. Add Scrabble £22.00 to Order",
				"6. Add Sushi Go! £12.00 to Order",
				"7. Add Member To Order",
				"8. Complete Order",
				"Please enter a number between 1 and 8 inclusive."
				])
                .ThenInput("3\n")
                .CheckOutputContains([
				"Chess added to order",
				"Sell Games To Customer",
				"Order for Unknown Customer: Total = £35.00",
				"Games in Order:",
				"Chess                                              :       £35.00",
				"Total: £35.00",
				"1. Cancel Order",
				"2. Add Catan £40.00 to Order",
				"3. Add Chess £35.00 to Order",
				"4. Add Monopoly £34.00 to Order",
				"5. Add Scrabble £22.00 to Order",
				"6. Add Sushi Go! £12.00 to Order",
				"7. Add Member To Order",
				"8. Complete Order",
				"Please enter a number between 1 and 8 inclusive."
				])
                .ThenInput("8\n")
                .CheckOutputContains([
				"Order completed. Games removed from stock",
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
				"22 Games in Stock.",
				"1. Exit Menu",
				"2. Catan                                                     5       £40.00",
				"3. Chess                                                     3       £35.00",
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
        // In this test using the default shop check stock then sell two copies of monopoly and one copy of scrabble, check discount applied and then check stock
        public void Test05_UsingTheDefaultShopSellTwoCopiesOfMonopolyAndOneCopyOfScrabbleToCheckDiscount()
        {
            new TestHelper("In this test using the default shop check stock then sell two copies of monopoly and one copy of scrabble, check discount applied and then check stock")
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
                .ThenInput("4\n")
                .CheckOutputContains([
				"Sell Games To Customer",
				"Order for Unknown Customer: Total = £0.00",
				"Games in Order:",
				"Total: £0.00",
				"1. Cancel Order",
				"2. Add Catan £40.00 to Order",
				"3. Add Chess £25.00 to Order",
				"4. Add Monopoly £34.00 to Order",
				"5. Add Scrabble £22.00 to Order",
				"6. Add Sushi Go! £12.00 to Order",
				"7. Add Member To Order",
				"8. Complete Order",
				"Please enter a number between 1 and 8 inclusive."
				])
                .ThenInput("4\n")
                .CheckOutputContains([
				"Monopoly added to order",
				"Sell Games To Customer",
				"Order for Unknown Customer: Total = £34.00",
				"Games in Order:",
				"Monopoly                                           :       £34.00",
				"Total: £34.00",
				"1. Cancel Order",
				"2. Add Catan £40.00 to Order",
				"3. Add Chess £25.00 to Order",
				"4. Add Monopoly £34.00 to Order",
				"5. Add Scrabble £22.00 to Order",
				"6. Add Sushi Go! £12.00 to Order",
				"7. Add Member To Order",
				"8. Complete Order",
				"Please enter a number between 1 and 8 inclusive."
				])
                .ThenInput("4\n")
                .CheckOutputContains([
				"Monopoly added to order",
				"Sell Games To Customer",
				"Order for Unknown Customer: Total = £68.00",
				"Games in Order:",
				"Monopoly                                           :       £34.00",
				"Monopoly                                           :       £34.00",
				"Total: £68.00",
				"1. Cancel Order",
				"2. Add Catan £40.00 to Order",
				"3. Add Chess £25.00 to Order",
				"4. Add Monopoly £34.00 to Order",
				"5. Add Scrabble £22.00 to Order",
				"6. Add Sushi Go! £12.00 to Order",
				"7. Add Member To Order",
				"8. Complete Order",
				"Please enter a number between 1 and 8 inclusive."
				])
                .ThenInput("5\n")
                .CheckOutputContains([
				"Scrabble added to order",
				"Sell Games To Customer",
				"Order for Unknown Customer: Total = £88.00",
				"Games in Order:",
				"Monopoly                                           :       £34.00",
				"Monopoly                                           :       £34.00",
				"Scrabble                                           :       £22.00",
				"3 or more games - £2.00 discount",
				"Total: £88.00",
				"1. Cancel Order",
				"2. Add Catan £40.00 to Order",
				"3. Add Chess £25.00 to Order",
				"4. Add Monopoly £34.00 to Order",
				"5. Add Scrabble £22.00 to Order",
				"6. Add Sushi Go! £12.00 to Order",
				"7. Add Member To Order",
				"8. Complete Order",
				"Please enter a number between 1 and 8 inclusive."
				])
                .ThenInput("8\n")
                .CheckOutputContains([
				"Order completed. Games removed from stock",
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
				"20 Games in Stock.",
				"1. Exit Menu",
				"2. Catan                                                     5       £40.00",
				"3. Chess                                                     4       £25.00",
				"4. Monopoly                                                  3       £34.00",
				"5. Scrabble                                                  3       £22.00",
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
        // In this test using the default shop check stock then sell four copies of chess and three copies of monopoly, check discount then check stock
        public void Test06_UsingDefaultShopSellFourCopiesOfChessAndThreeCopiesOfMonopolyToCheckDiscount()
        {
            new TestHelper("In this test using the default shop check stock then sell four copies of chess and three copies of monopoly, check discount then check stock")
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
                .ThenInput("4\n")
                .CheckOutputContains([
				"Sell Games To Customer",
				"Order for Unknown Customer: Total = £0.00",
				"Games in Order:",
				"Total: £0.00",
				"1. Cancel Order",
				"2. Add Catan £40.00 to Order",
				"3. Add Chess £25.00 to Order",
				"4. Add Monopoly £34.00 to Order",
				"5. Add Scrabble £22.00 to Order",
				"6. Add Sushi Go! £12.00 to Order",
				"7. Add Member To Order",
				"8. Complete Order",
				"Please enter a number between 1 and 8 inclusive."
				])
                .ThenInput("3\n")
                .CheckOutputContains([
				"Chess added to order",
				"Sell Games To Customer",
				"Order for Unknown Customer: Total = £25.00",
				"Games in Order:",
				"Chess                                              :       £25.00",
				"Total: £25.00",
				"1. Cancel Order",
				"2. Add Catan £40.00 to Order",
				"3. Add Chess £25.00 to Order",
				"4. Add Monopoly £34.00 to Order",
				"5. Add Scrabble £22.00 to Order",
				"6. Add Sushi Go! £12.00 to Order",
				"7. Add Member To Order",
				"8. Complete Order",
				"Please enter a number between 1 and 8 inclusive."
				])
                .ThenInput("3\n")
                .CheckOutputContains([
				"Chess added to order",
				"Sell Games To Customer",
				"Order for Unknown Customer: Total = £50.00",
				"Games in Order:",
				"Chess                                              :       £25.00",
				"Chess                                              :       £25.00",
				"Total: £50.00",
				"1. Cancel Order",
				"2. Add Catan £40.00 to Order",
				"3. Add Chess £25.00 to Order",
				"4. Add Monopoly £34.00 to Order",
				"5. Add Scrabble £22.00 to Order",
				"6. Add Sushi Go! £12.00 to Order",
				"7. Add Member To Order",
				"8. Complete Order",
				"Please enter a number between 1 and 8 inclusive."
				])
                .ThenInput("3\n")
                .CheckOutputContains([
				"Chess added to order",
				"Sell Games To Customer",
				"Order for Unknown Customer: Total = £73.00",
				"Games in Order:",
				"Chess                                              :       £25.00",
				"Chess                                              :       £25.00",
				"Chess                                              :       £25.00",
				"3 or more games - £2.00 discount",
				"Total: £73.00",
				"1. Cancel Order",
				"2. Add Catan £40.00 to Order",
				"3. Add Chess £25.00 to Order",
				"4. Add Monopoly £34.00 to Order",
				"5. Add Scrabble £22.00 to Order",
				"6. Add Sushi Go! £12.00 to Order",
				"7. Add Member To Order",
				"8. Complete Order",
				"Please enter a number between 1 and 8 inclusive."
				])
                .ThenInput("3\n")
                .CheckOutputContains([
				"Chess added to order",
				"Sell Games To Customer",
				"Order for Unknown Customer: Total = £98.00",
				"Games in Order:",
				"Chess                                              :       £25.00",
				"Chess                                              :       £25.00",
				"Chess                                              :       £25.00",
				"Chess                                              :       £25.00",
				"3 or more games - £2.00 discount",
				"Total: £98.00",
				"1. Cancel Order",
				"2. Add Catan £40.00 to Order",
				"3. Add Monopoly £34.00 to Order",
				"4. Add Scrabble £22.00 to Order",
				"5. Add Sushi Go! £12.00 to Order",
				"6. Add Member To Order",
				"7. Complete Order",
				"Please enter a number between 1 and 7 inclusive."
				])
                .ThenInput("3\n")
                .CheckOutputContains([
				"Monopoly added to order",
				"Sell Games To Customer",
				"Order for Unknown Customer: Total = £129.00",
				"Games in Order:",
				"Chess                                              :       £25.00",
				"Chess                                              :       £25.00",
				"Chess                                              :       £25.00",
				"Chess                                              :       £25.00",
				"Monopoly                                           :       £34.00",
				"5 or more games - £5.00 discount",
				"Total: £129.00",
				"1. Cancel Order",
				"2. Add Catan £40.00 to Order",
				"3. Add Monopoly £34.00 to Order",
				"4. Add Scrabble £22.00 to Order",
				"5. Add Sushi Go! £12.00 to Order",
				"6. Add Member To Order",
				"7. Complete Order",
				"Please enter a number between 1 and 7 inclusive."
				])
                .ThenInput("3\n")
                .CheckOutputContains([
				"Monopoly added to order",
				"Sell Games To Customer",
				"Order for Unknown Customer: Total = £163.00",
				"Games in Order:",
				"Chess                                              :       £25.00",
				"Chess                                              :       £25.00",
				"Chess                                              :       £25.00",
				"Chess                                              :       £25.00",
				"Monopoly                                           :       £34.00",
				"Monopoly                                           :       £34.00",
				"5 or more games - £5.00 discount",
				"Total: £163.00",
				"1. Cancel Order",
				"2. Add Catan £40.00 to Order",
				"3. Add Monopoly £34.00 to Order",
				"4. Add Scrabble £22.00 to Order",
				"5. Add Sushi Go! £12.00 to Order",
				"6. Add Member To Order",
				"7. Complete Order",
				"Please enter a number between 1 and 7 inclusive."
				])
                .ThenInput("3\n")
                .CheckOutputContains([
				"Monopoly added to order",
				"Sell Games To Customer",
				"Order for Unknown Customer: Total = £197.00",
				"Games in Order:",
				"Chess                                              :       £25.00",
				"Chess                                              :       £25.00",
				"Chess                                              :       £25.00",
				"Chess                                              :       £25.00",
				"Monopoly                                           :       £34.00",
				"Monopoly                                           :       £34.00",
				"Monopoly                                           :       £34.00",
				"5 or more games - £5.00 discount",
				"Total: £197.00",
				"1. Cancel Order",
				"2. Add Catan £40.00 to Order",
				"3. Add Monopoly £34.00 to Order",
				"4. Add Scrabble £22.00 to Order",
				"5. Add Sushi Go! £12.00 to Order",
				"6. Add Member To Order",
				"7. Complete Order",
				"Please enter a number between 1 and 7 inclusive."
				])
                .ThenInput("7\n")
                .CheckOutputContains([
				"Order completed. Games removed from stock",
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
				"16 Games in Stock.",
				"1. Exit Menu",
				"2. Catan                                                     5       £40.00",
				"3. Chess                                                     0       £25.00",
				"4. Monopoly                                                  2       £34.00",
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
        // In this test check summary report then sell one copy of chess, then check summary report
        public void Test07_UsingTheDefaultShopSellOneCopyOfScrabbleThenCheckSummary()
        {
            new TestHelper("In this test check summary report then sell one copy of chess, then check summary report")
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
                .ThenInput("4\n")
                .CheckOutputContains([
				"Sell Games To Customer",
				"Order for Unknown Customer: Total = £0.00",
				"Games in Order:",
				"Total: £0.00",
				"1. Cancel Order",
				"2. Add Catan £40.00 to Order",
				"3. Add Chess £25.00 to Order",
				"4. Add Monopoly £34.00 to Order",
				"5. Add Scrabble £22.00 to Order",
				"6. Add Sushi Go! £12.00 to Order",
				"7. Add Member To Order",
				"8. Complete Order",
				"Please enter a number between 1 and 8 inclusive."
				])
                .ThenInput("5\n")
                .CheckOutputContains([
				"Scrabble added to order",
				"Sell Games To Customer",
				"Order for Unknown Customer: Total = £22.00",
				"Games in Order:",
				"Scrabble                                           :       £22.00",
				"Total: £22.00",
				"1. Cancel Order",
				"2. Add Catan £40.00 to Order",
				"3. Add Chess £25.00 to Order",
				"4. Add Monopoly £34.00 to Order",
				"5. Add Scrabble £22.00 to Order",
				"6. Add Sushi Go! £12.00 to Order",
				"7. Add Member To Order",
				"8. Complete Order",
				"Please enter a number between 1 and 8 inclusive."
				])
                .ThenInput("8\n")
                .CheckOutputContains([
				"Order completed. Games removed from stock",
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
				"Total Value of Game Sales: £22.00",
				"Total Value of Cafe Sales: £75.00",
				"Total Profit: -£754.00",
				"Total Current Stock Cost: £604.00",
				"Total Stock Value: £596.00",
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
        // Using the default shop check summary report, the sell one copy of Chess, then sell one copy of Catan, then check summary report again
        public void Test08_UsingDefaultShopSellOneCopyOfChessThenSellOneCopyOfCatanThenCheckSummary()
        {
            new TestHelper("Using the default shop check summary report, the sell one copy of Chess, then sell one copy of Catan, then check summary report again")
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
                .ThenInput("4\n")
                .CheckOutputContains([
				"Sell Games To Customer",
				"Order for Unknown Customer: Total = £0.00",
				"Games in Order:",
				"Total: £0.00",
				"1. Cancel Order",
				"2. Add Catan £40.00 to Order",
				"3. Add Chess £25.00 to Order",
				"4. Add Monopoly £34.00 to Order",
				"5. Add Scrabble £22.00 to Order",
				"6. Add Sushi Go! £12.00 to Order",
				"7. Add Member To Order",
				"8. Complete Order",
				"Please enter a number between 1 and 8 inclusive."
				])
                .ThenInput("3\n")
                .CheckOutputContains([
				"Chess added to order",
				"Sell Games To Customer",
				"Order for Unknown Customer: Total = £25.00",
				"Games in Order:",
				"Chess                                              :       £25.00",
				"Total: £25.00",
				"1. Cancel Order",
				"2. Add Catan £40.00 to Order",
				"3. Add Chess £25.00 to Order",
				"4. Add Monopoly £34.00 to Order",
				"5. Add Scrabble £22.00 to Order",
				"6. Add Sushi Go! £12.00 to Order",
				"7. Add Member To Order",
				"8. Complete Order",
				"Please enter a number between 1 and 8 inclusive."
				])
                .ThenInput("8\n")
                .CheckOutputContains([
				"Order completed. Games removed from stock",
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
                .ThenInput("4\n")
                .CheckOutputContains([
				"Sell Games To Customer",
				"Order for Unknown Customer: Total = £0.00",
				"Games in Order:",
				"Total: £0.00",
				"1. Cancel Order",
				"2. Add Catan £40.00 to Order",
				"3. Add Chess £25.00 to Order",
				"4. Add Monopoly £34.00 to Order",
				"5. Add Scrabble £22.00 to Order",
				"6. Add Sushi Go! £12.00 to Order",
				"7. Add Member To Order",
				"8. Complete Order",
				"Please enter a number between 1 and 8 inclusive."
				])
                .ThenInput("2\n")
                .CheckOutputContains([
				"Catan added to order",
				"Sell Games To Customer",
				"Order for Unknown Customer: Total = £40.00",
				"Games in Order:",
				"Catan                                              :       £40.00",
				"Total: £40.00",
				"1. Cancel Order",
				"2. Add Catan £40.00 to Order",
				"3. Add Chess £25.00 to Order",
				"4. Add Monopoly £34.00 to Order",
				"5. Add Scrabble £22.00 to Order",
				"6. Add Sushi Go! £12.00 to Order",
				"7. Add Member To Order",
				"8. Complete Order",
				"Please enter a number between 1 and 8 inclusive."
				])
                .ThenInput("8\n")
                .CheckOutputContains([
				"Order completed. Games removed from stock",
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
				"Total Value of Game Sales: £65.00",
				"Total Value of Cafe Sales: £75.00",
				"Total Profit: -£711.00",
				"Total Current Stock Cost: £566.00",
				"Total Stock Value: £553.00",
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
        // In this test from the default shop check the summary report that has no sales, and the sales report that has no sales, then sell one copy of chess and one copy of scrabble, then check summary report and sales report
        public void Test09_UsingDefaultShopSell1CopyOfChessAndOneCopyOfScrabbleThenCheckSummaryAndSalesReport()
        {
            new TestHelper("In this test from the default shop check the summary report that has no sales, and the sales report that has no sales, then sell one copy of chess and one copy of scrabble, then check summary report and sales report")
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
                .ThenInput("4\n")
                .CheckOutputContains([
				"View Sales Report",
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
                .ThenInput("4\n")
                .CheckOutputContains([
				"Sell Games To Customer",
				"Order for Unknown Customer: Total = £0.00",
				"Games in Order:",
				"Total: £0.00",
				"1. Cancel Order",
				"2. Add Catan £40.00 to Order",
				"3. Add Chess £25.00 to Order",
				"4. Add Monopoly £34.00 to Order",
				"5. Add Scrabble £22.00 to Order",
				"6. Add Sushi Go! £12.00 to Order",
				"7. Add Member To Order",
				"8. Complete Order",
				"Please enter a number between 1 and 8 inclusive."
				])
                .ThenInput("3\n")
                .CheckOutputContains([
				"Chess added to order",
				"Sell Games To Customer",
				"Order for Unknown Customer: Total = £25.00",
				"Games in Order:",
				"Chess                                              :       £25.00",
				"Total: £25.00",
				"1. Cancel Order",
				"2. Add Catan £40.00 to Order",
				"3. Add Chess £25.00 to Order",
				"4. Add Monopoly £34.00 to Order",
				"5. Add Scrabble £22.00 to Order",
				"6. Add Sushi Go! £12.00 to Order",
				"7. Add Member To Order",
				"8. Complete Order",
				"Please enter a number between 1 and 8 inclusive."
				])
                .ThenInput("5\n")
                .CheckOutputContains([
				"Scrabble added to order",
				"Sell Games To Customer",
				"Order for Unknown Customer: Total = £47.00",
				"Games in Order:",
				"Chess                                              :       £25.00",
				"Scrabble                                           :       £22.00",
				"Total: £47.00",
				"1. Cancel Order",
				"2. Add Catan £40.00 to Order",
				"3. Add Chess £25.00 to Order",
				"4. Add Monopoly £34.00 to Order",
				"5. Add Scrabble £22.00 to Order",
				"6. Add Sushi Go! £12.00 to Order",
				"7. Add Member To Order",
				"8. Complete Order",
				"Please enter a number between 1 and 8 inclusive."
				])
                .ThenInput("8\n")
                .CheckOutputContains([
				"Order completed. Games removed from stock",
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
				"Total Value of Game Sales: £47.00",
				"Total Value of Cafe Sales: £75.00",
				"Total Profit: -£729.00",
				"Total Current Stock Cost: £580.00",
				"Total Stock Value: £571.00",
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
                .ThenInput("4\n")
                .CheckOutputContains([
				"View Sales Report",
				"1. Exit Menu",
				"2. Order for Unknown Customer: Total = £47.00",
				"Please enter a number between 1 and 2 inclusive."
				])
                .ThenInput("2\n")
                .CheckOutputContains([
				"Order for Unknown Customer: Total = £47.00",
				"Games in Order:",
				"Chess                                              :       £25.00",
				"Scrabble                                           :       £22.00",
				"Total: £47.00",
				"Press enter to return to the previous menu."
				])
                .ThenInput("\n")
                .CheckOutputContains([
				"View Sales Report",
				"1. Exit Menu",
				"2. Order for Unknown Customer: Total = £47.00",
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
        // From the default shop check that there are no sales in the summary report or the sales report, then sell one copy of catan, chess and monopoly, check discount applied, then check summary report and sales report
        public void Test10_UsingDefaultShopSellOneCopyOfCatanOneCopyOfChessAndOneCopyOfMonopolyThenCheckSummaryAndSalesReport()
        {
            new TestHelper("From the default shop check that there are no sales in the summary report or the sales report, then sell one copy of catan, chess and monopoly, check discount applied, then check summary report and sales report")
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
                .ThenInput("4\n")
                .CheckOutputContains([
				"View Sales Report",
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
                .ThenInput("4\n")
                .CheckOutputContains([
				"Sell Games To Customer",
				"Order for Unknown Customer: Total = £0.00",
				"Games in Order:",
				"Total: £0.00",
				"1. Cancel Order",
				"2. Add Catan £40.00 to Order",
				"3. Add Chess £25.00 to Order",
				"4. Add Monopoly £34.00 to Order",
				"5. Add Scrabble £22.00 to Order",
				"6. Add Sushi Go! £12.00 to Order",
				"7. Add Member To Order",
				"8. Complete Order",
				"Please enter a number between 1 and 8 inclusive."
				])
                .ThenInput("2\n")
                .CheckOutputContains([
				"Catan added to order",
				"Sell Games To Customer",
				"Order for Unknown Customer: Total = £40.00",
				"Games in Order:",
				"Catan                                              :       £40.00",
				"Total: £40.00",
				"1. Cancel Order",
				"2. Add Catan £40.00 to Order",
				"3. Add Chess £25.00 to Order",
				"4. Add Monopoly £34.00 to Order",
				"5. Add Scrabble £22.00 to Order",
				"6. Add Sushi Go! £12.00 to Order",
				"7. Add Member To Order",
				"8. Complete Order",
				"Please enter a number between 1 and 8 inclusive."
				])
                .ThenInput("3\n")
                .CheckOutputContains([
				"Chess added to order",
				"Sell Games To Customer",
				"Order for Unknown Customer: Total = £65.00",
				"Games in Order:",
				"Catan                                              :       £40.00",
				"Chess                                              :       £25.00",
				"Total: £65.00",
				"1. Cancel Order",
				"2. Add Catan £40.00 to Order",
				"3. Add Chess £25.00 to Order",
				"4. Add Monopoly £34.00 to Order",
				"5. Add Scrabble £22.00 to Order",
				"6. Add Sushi Go! £12.00 to Order",
				"7. Add Member To Order",
				"8. Complete Order",
				"Please enter a number between 1 and 8 inclusive."
				])
                .ThenInput("4\n")
                .CheckOutputContains([
				"Monopoly added to order",
				"Sell Games To Customer",
				"Order for Unknown Customer: Total = £97.00",
				"Games in Order:",
				"Catan                                              :       £40.00",
				"Chess                                              :       £25.00",
				"Monopoly                                           :       £34.00",
				"3 or more games - £2.00 discount",
				"Total: £97.00",
				"1. Cancel Order",
				"2. Add Catan £40.00 to Order",
				"3. Add Chess £25.00 to Order",
				"4. Add Monopoly £34.00 to Order",
				"5. Add Scrabble £22.00 to Order",
				"6. Add Sushi Go! £12.00 to Order",
				"7. Add Member To Order",
				"8. Complete Order",
				"Please enter a number between 1 and 8 inclusive."
				])
                .ThenInput("8\n")
                .CheckOutputContains([
				"Order completed. Games removed from stock",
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
				"Total Value of Game Sales: £97.00",
				"Total Value of Cafe Sales: £75.00",
				"Total Profit: -£679.00",
				"Total Current Stock Cost: £530.00",
				"Total Stock Value: £519.00",
				"Total Potential Revenue: £691.00",
				"Total Potential Profit: -£160.00",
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
                .ThenInput("4\n")
                .CheckOutputContains([
				"View Sales Report",
				"1. Exit Menu",
				"2. Order for Unknown Customer: Total = £97.00",
				"Please enter a number between 1 and 2 inclusive."
				])
                .ThenInput("2\n")
                .CheckOutputContains([
				"Order for Unknown Customer: Total = £97.00",
				"Games in Order:",
				"Catan                                              :       £40.00",
				"Chess                                              :       £25.00",
				"Monopoly                                           :       £34.00",
				"3 or more games - £2.00 discount",
				"Total: £97.00",
				"Press enter to return to the previous menu."
				])
                .ThenInput("\n")
                .CheckOutputContains([
				"View Sales Report",
				"1. Exit Menu",
				"2. Order for Unknown Customer: Total = £97.00",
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
        // In this test using the empty shop check the summary report then from dodgy dave order 10 copies of chess then check game stock and summaty report then sell one copy of chess to a customer and check summary report and sales report. Then change the price of chess and check summary report and sales report
        public void Test11_UsingEmptyShopOrder10CopiesOfChessFromDodgyDaveSellToCustomerThenChangePrice()
        {
            new TestHelper("In this test using the empty shop check the summary report then from dodgy dave order 10 copies of chess then check game stock and summaty report then sell one copy of chess to a customer and check summary report and sales report. Then change the price of chess and check summary report and sales report")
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
				"10 Games in Stock.",
				"1. Exit Menu",
				"2. Chess                                                    10      £150.00",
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
				"Total Cost of Purchases: £295.00",
				"Total Value of Game Sales: £0.00",
				"Total Value of Cafe Sales: £0.00",
				"Total Profit: -£295.00",
				"Total Current Stock Cost: £280.00",
				"Total Stock Value: £1,500.00",
				"Total Potential Revenue: £1,500.00",
				"Total Potential Profit: £1,205.00",
				"Press enter to return to the previous menu."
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
                .ThenInput("4\n")
                .CheckOutputContains([
				"Sell Games To Customer",
				"Order for Unknown Customer: Total = £0.00",
				"Games in Order:",
				"Total: £0.00",
				"1. Cancel Order",
				"2. Add Chess £150.00 to Order",
				"3. Add Member To Order",
				"4. Complete Order",
				"Please enter a number between 1 and 4 inclusive."
				])
                .ThenInput("2\n")
                .CheckOutputContains([
				"Chess added to order",
				"Sell Games To Customer",
				"Order for Unknown Customer: Total = £150.00",
				"Games in Order:",
				"Chess                                              :      £150.00",
				"Total: £150.00",
				"1. Cancel Order",
				"2. Add Chess £150.00 to Order",
				"3. Add Member To Order",
				"4. Complete Order",
				"Please enter a number between 1 and 4 inclusive."
				])
                .ThenInput("4\n")
                .CheckOutputContains([
				"Order completed. Games removed from stock",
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
				"Total Cost of Purchases: £295.00",
				"Total Value of Game Sales: £150.00",
				"Total Value of Cafe Sales: £0.00",
				"Total Profit: -£145.00",
				"Total Current Stock Cost: £252.00",
				"Total Stock Value: £1,350.00",
				"Total Potential Revenue: £1,500.00",
				"Total Potential Profit: £1,205.00",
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
                .ThenInput("4\n")
                .CheckOutputContains([
				"View Sales Report",
				"1. Exit Menu",
				"2. Order for Unknown Customer: Total = £150.00",
				"Please enter a number between 1 and 2 inclusive."
				])
                .ThenInput("2\n")
                .CheckOutputContains([
				"Order for Unknown Customer: Total = £150.00",
				"Games in Order:",
				"Chess                                              :      £150.00",
				"Total: £150.00",
				"Press enter to return to the previous menu."
				])
                .ThenInput("\n")
                .CheckOutputContains([
				"View Sales Report",
				"1. Exit Menu",
				"2. Order for Unknown Customer: Total = £150.00",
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
                .ThenInput("2\n")
                .CheckOutputContains([
				"Set Prices of Games in Stock",
				"9 Games in Stock.",
				"1. Exit Menu",
				"2. Chess                                                     9      £150.00",
				"Please enter a number between 1 and 2 inclusive."
				])
                .ThenInput("2\n")
                .CheckOutputContains([
				"What is the new price for Chess?",
				"Please enter a number between 5 and 150 inclusive."
				])
                .ThenInput("30\n")
                .CheckOutputContains([
				"Set Prices of Games in Stock",
				"9 Games in Stock.",
				"1. Exit Menu",
				"2. Chess                                                     9       £30.00",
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
				"Total Cost of Purchases: £295.00",
				"Total Value of Game Sales: £150.00",
				"Total Value of Cafe Sales: £0.00",
				"Total Profit: -£145.00",
				"Total Current Stock Cost: £252.00",
				"Total Stock Value: £270.00",
				"Total Potential Revenue: £420.00",
				"Total Potential Profit: £125.00",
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
                .ThenInput("4\n")
                .CheckOutputContains([
				"View Sales Report",
				"1. Exit Menu",
				"2. Order for Unknown Customer: Total = £150.00",
				"Please enter a number between 1 and 2 inclusive."
				])
                .ThenInput("2\n")
                .CheckOutputContains([
				"Order for Unknown Customer: Total = £150.00",
				"Games in Order:",
				"Chess                                              :      £150.00",
				"Total: £150.00",
				"Press enter to return to the previous menu."
				])
                .ThenInput("\n")
                .CheckOutputContains([
				"View Sales Report",
				"1. Exit Menu",
				"2. Order for Unknown Customer: Total = £150.00",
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
        // In this test using the default shop check the summary report, then buy 8 copies of chess from Dodgy Dave and check the summary report, then sell a copy of chess to a customer and check summary report to ensure that the cheaper copy of chess was sold
        public void Test12_UsingDefaultShopBuy8CopiesOfChessFromDodgyDaveThenSellACopyAndEnsureThatTheCheapestCopyWasSold()
        {
            new TestHelper("In this test using the default shop check the summary report, then buy 8 copies of chess from Dodgy Dave and check the summary report, then sell a copy of chess to a customer and check summary report to ensure that the cheaper copy of chess was sold")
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
                .ThenInput("8\n")
                .CheckOutputContains([
				"Order From DodgyDavesGamesWarehouse.txt",
				"Current Order",
				"Chess 8 units £224.00",
				"Delivery £15.00",
				"Total £239.00",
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
				"Total Cost of Purchases: £1,090.00",
				"Total Value of Game Sales: £0.00",
				"Total Value of Cafe Sales: £75.00",
				"Total Profit: -£1,015.00",
				"Total Current Stock Cost: £854.00",
				"Total Stock Value: £818.00",
				"Total Potential Revenue: £893.00",
				"Total Potential Profit: -£197.00",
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
                .ThenInput("4\n")
                .CheckOutputContains([
				"Sell Games To Customer",
				"Order for Unknown Customer: Total = £0.00",
				"Games in Order:",
				"Total: £0.00",
				"1. Cancel Order",
				"2. Add Catan £40.00 to Order",
				"3. Add Chess £25.00 to Order",
				"4. Add Monopoly £34.00 to Order",
				"5. Add Scrabble £22.00 to Order",
				"6. Add Sushi Go! £12.00 to Order",
				"7. Add Member To Order",
				"8. Complete Order",
				"Please enter a number between 1 and 8 inclusive."
				])
                .ThenInput("3\n")
                .CheckOutputContains([
				"Chess added to order",
				"Sell Games To Customer",
				"Order for Unknown Customer: Total = £25.00",
				"Games in Order:",
				"Chess                                              :       £25.00",
				"Total: £25.00",
				"1. Cancel Order",
				"2. Add Catan £40.00 to Order",
				"3. Add Chess £25.00 to Order",
				"4. Add Monopoly £34.00 to Order",
				"5. Add Scrabble £22.00 to Order",
				"6. Add Sushi Go! £12.00 to Order",
				"7. Add Member To Order",
				"8. Complete Order",
				"Please enter a number between 1 and 8 inclusive."
				])
                .ThenInput("8\n")
                .CheckOutputContains([
				"Order completed. Games removed from stock",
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
				"Total Cost of Purchases: £1,090.00",
				"Total Value of Game Sales: £25.00",
				"Total Value of Cafe Sales: £75.00",
				"Total Profit: -£990.00",
				"Total Current Stock Cost: £830.00",
				"Total Stock Value: £793.00",
				"Total Potential Revenue: £893.00",
				"Total Potential Profit: -£197.00",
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
        // In this test using the default shop check the summary report, then order 7 copies of monopoly from dodgy dave, then check summary report, then sell one copy of monopoly to customer, then check summary report
        public void Test13_UsingDefaultShopBuy7CopiesOfMonopolyFromDodgyDaveThenSellACopyOfMonopolyAndEnsureThatTheCheapestCopyIsSold()
        {
            new TestHelper("In this test using the default shop check the summary report, then order 7 copies of monopoly from dodgy dave, then check summary report, then sell one copy of monopoly to customer, then check summary report")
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
                .ThenInput("12\n")
                .CheckOutputContains([
				"How many copies of Monopoly would you like to add?",
				"Please enter a number between 1 and 25 inclusive."
				])
                .ThenInput("7\n")
                .CheckOutputContains([
				"Order From DodgyDavesGamesWarehouse.txt",
				"Current Order",
				"Monopoly 7 units £175.00",
				"Delivery £15.00",
				"Total £190.00",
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
				"Total Cost of Purchases: £1,041.00",
				"Total Value of Game Sales: £0.00",
				"Total Value of Cafe Sales: £75.00",
				"Total Profit: -£966.00",
				"Total Current Stock Cost: £805.00",
				"Total Stock Value: £856.00",
				"Total Potential Revenue: £931.00",
				"Total Potential Profit: -£110.00",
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
                .ThenInput("4\n")
                .CheckOutputContains([
				"Sell Games To Customer",
				"Order for Unknown Customer: Total = £0.00",
				"Games in Order:",
				"Total: £0.00",
				"1. Cancel Order",
				"2. Add Catan £40.00 to Order",
				"3. Add Chess £25.00 to Order",
				"4. Add Monopoly £34.00 to Order",
				"5. Add Scrabble £22.00 to Order",
				"6. Add Sushi Go! £12.00 to Order",
				"7. Add Member To Order",
				"8. Complete Order",
				"Please enter a number between 1 and 8 inclusive."
				])
                .ThenInput("4\n")
                .CheckOutputContains([
				"Monopoly added to order",
				"Sell Games To Customer",
				"Order for Unknown Customer: Total = £34.00",
				"Games in Order:",
				"Monopoly                                           :       £34.00",
				"Total: £34.00",
				"1. Cancel Order",
				"2. Add Catan £40.00 to Order",
				"3. Add Chess £25.00 to Order",
				"4. Add Monopoly £34.00 to Order",
				"5. Add Scrabble £22.00 to Order",
				"6. Add Sushi Go! £12.00 to Order",
				"7. Add Member To Order",
				"8. Complete Order",
				"Please enter a number between 1 and 8 inclusive."
				])
                .ThenInput("8\n")
                .CheckOutputContains([
				"Order completed. Games removed from stock",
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
				"Total Cost of Purchases: £1,041.00",
				"Total Value of Game Sales: £34.00",
				"Total Value of Cafe Sales: £75.00",
				"Total Profit: -£932.00",
				"Total Current Stock Cost: £780.00",
				"Total Stock Value: £822.00",
				"Total Potential Revenue: £931.00",
				"Total Potential Profit: -£110.00",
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
        // In this test using the default shop check the summary report, then order 5 copies of Monopoly and 5 copies of Chess from Dodgy Dave, then check the summary report, then sell 1 copy of monopoly and 1 copy of chess to a customer, then check summary report
        public void Test14_UsingDefaultShopOrder5CopiesFoMonopolyAnd5CopiesOfChessFromDodgyDaveThenSelllACopyOfMonopolyAndACopyOfChessAndEnsureCheapestCopiesAreSold()
        {
            new TestHelper("In this test using the default shop check the summary report, then order 5 copies of Monopoly and 5 copies of Chess from Dodgy Dave, then check the summary report, then sell 1 copy of monopoly and 1 copy of chess to a customer, then check summary report")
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
                .ThenInput("12\n")
                .CheckOutputContains([
				"How many copies of Monopoly would you like to add?",
				"Please enter a number between 1 and 25 inclusive."
				])
                .ThenInput("5\n")
                .CheckOutputContains([
				"Order From DodgyDavesGamesWarehouse.txt",
				"Current Order",
				"Monopoly 5 units £125.00",
				"Delivery £15.00",
				"Total £140.00",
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
                .ThenInput("5\n")
                .CheckOutputContains([
				"Order From DodgyDavesGamesWarehouse.txt",
				"Current Order",
				"Monopoly 5 units £125.00",
				"Chess 5 units £140.00",
				"Delivery £15.00",
				"Total £280.00",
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
				"Total Cost of Purchases: £1,131.00",
				"Total Value of Game Sales: £0.00",
				"Total Value of Cafe Sales: £75.00",
				"Total Profit: -£1,056.00",
				"Total Current Stock Cost: £895.00",
				"Total Stock Value: £913.00",
				"Total Potential Revenue: £988.00",
				"Total Potential Profit: -£143.00",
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
                .ThenInput("4\n")
                .CheckOutputContains([
				"Sell Games To Customer",
				"Order for Unknown Customer: Total = £0.00",
				"Games in Order:",
				"Total: £0.00",
				"1. Cancel Order",
				"2. Add Catan £40.00 to Order",
				"3. Add Chess £25.00 to Order",
				"4. Add Monopoly £34.00 to Order",
				"5. Add Scrabble £22.00 to Order",
				"6. Add Sushi Go! £12.00 to Order",
				"7. Add Member To Order",
				"8. Complete Order",
				"Please enter a number between 1 and 8 inclusive."
				])
                .ThenInput("4\n")
                .CheckOutputContains([
				"Monopoly added to order",
				"Sell Games To Customer",
				"Order for Unknown Customer: Total = £34.00",
				"Games in Order:",
				"Monopoly                                           :       £34.00",
				"Total: £34.00",
				"1. Cancel Order",
				"2. Add Catan £40.00 to Order",
				"3. Add Chess £25.00 to Order",
				"4. Add Monopoly £34.00 to Order",
				"5. Add Scrabble £22.00 to Order",
				"6. Add Sushi Go! £12.00 to Order",
				"7. Add Member To Order",
				"8. Complete Order",
				"Please enter a number between 1 and 8 inclusive."
				])
                .ThenInput("3\n")
                .CheckOutputContains([
				"Chess added to order",
				"Sell Games To Customer",
				"Order for Unknown Customer: Total = £59.00",
				"Games in Order:",
				"Monopoly                                           :       £34.00",
				"Chess                                              :       £25.00",
				"Total: £59.00",
				"1. Cancel Order",
				"2. Add Catan £40.00 to Order",
				"3. Add Chess £25.00 to Order",
				"4. Add Monopoly £34.00 to Order",
				"5. Add Scrabble £22.00 to Order",
				"6. Add Sushi Go! £12.00 to Order",
				"7. Add Member To Order",
				"8. Complete Order",
				"Please enter a number between 1 and 8 inclusive."
				])
                .ThenInput("8\n")
                .CheckOutputContains([
				"Order completed. Games removed from stock",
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
				"Total Cost of Purchases: £1,131.00",
				"Total Value of Game Sales: £59.00",
				"Total Value of Cafe Sales: £75.00",
				"Total Profit: -£997.00",
				"Total Current Stock Cost: £846.00",
				"Total Stock Value: £854.00",
				"Total Potential Revenue: £988.00",
				"Total Potential Profit: -£143.00",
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
        // In this test using the default shop check summary report, then sell one copy of sushi go to customer and check summary report, then buy 5 copies of sushi go from Erin's Emporium and check summary report, then selll one copy of sushi go to customer and check summary report
        public void Test15_UsingTheDefaultShopSell1CopyOfSushiGoThenBuy5CopiesOfSushiGoFromErinsEmporiumThenSellL1CopyOfSushiGoAndEnsureCheapestCopiesAreSold()
        {
            new TestHelper("In this test using the default shop check summary report, then sell one copy of sushi go to customer and check summary report, then buy 5 copies of sushi go from Erin's Emporium and check summary report, then selll one copy of sushi go to customer and check summary report")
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
                .ThenInput("4\n")
                .CheckOutputContains([
				"Sell Games To Customer",
				"Order for Unknown Customer: Total = £0.00",
				"Games in Order:",
				"Total: £0.00",
				"1. Cancel Order",
				"2. Add Catan £40.00 to Order",
				"3. Add Chess £25.00 to Order",
				"4. Add Monopoly £34.00 to Order",
				"5. Add Scrabble £22.00 to Order",
				"6. Add Sushi Go! £12.00 to Order",
				"7. Add Member To Order",
				"8. Complete Order",
				"Please enter a number between 1 and 8 inclusive."
				])
                .ThenInput("6\n")
                .CheckOutputContains([
				"Sushi Go! added to order",
				"Sell Games To Customer",
				"Order for Unknown Customer: Total = £12.00",
				"Games in Order:",
				"Sushi Go!                                          :       £12.00",
				"Total: £12.00",
				"1. Cancel Order",
				"2. Add Catan £40.00 to Order",
				"3. Add Chess £25.00 to Order",
				"4. Add Monopoly £34.00 to Order",
				"5. Add Scrabble £22.00 to Order",
				"6. Add Sushi Go! £12.00 to Order",
				"7. Add Member To Order",
				"8. Complete Order",
				"Please enter a number between 1 and 8 inclusive."
				])
                .ThenInput("8\n")
                .CheckOutputContains([
				"Order completed. Games removed from stock",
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
				"Total Value of Game Sales: £12.00",
				"Total Value of Cafe Sales: £75.00",
				"Total Profit: -£764.00",
				"Total Current Stock Cost: £620.00",
				"Total Stock Value: £606.00",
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
                .ThenInput("23\n")
                .CheckOutputContains([
				"How many copies of Sushi Go! would you like to add?",
				"Please enter a number between 1 and 25 inclusive."
				])
                .ThenInput("5\n")
                .CheckOutputContains([
				"Order From ErinsLuxuryGameEmporium.txt",
				"Current Order",
				"Sushi Go! 5 units £30.00",
				"Delivery £20.00",
				"Total £50.00",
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
				"Total Cost of Purchases: £901.00",
				"Total Value of Game Sales: £12.00",
				"Total Value of Cafe Sales: £75.00",
				"Total Profit: -£814.00",
				"Total Current Stock Cost: £650.00",
				"Total Stock Value: £666.00",
				"Total Potential Revenue: £753.00",
				"Total Potential Profit: -£148.00",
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
                .ThenInput("4\n")
                .CheckOutputContains([
				"Sell Games To Customer",
				"Order for Unknown Customer: Total = £0.00",
				"Games in Order:",
				"Total: £0.00",
				"1. Cancel Order",
				"2. Add Catan £40.00 to Order",
				"3. Add Chess £25.00 to Order",
				"4. Add Monopoly £34.00 to Order",
				"5. Add Scrabble £22.00 to Order",
				"6. Add Sushi Go! £12.00 to Order",
				"7. Add Member To Order",
				"8. Complete Order",
				"Please enter a number between 1 and 8 inclusive."
				])
                .ThenInput("6\n")
                .CheckOutputContains([
				"Sushi Go! added to order",
				"Sell Games To Customer",
				"Order for Unknown Customer: Total = £12.00",
				"Games in Order:",
				"Sushi Go!                                          :       £12.00",
				"Total: £12.00",
				"1. Cancel Order",
				"2. Add Catan £40.00 to Order",
				"3. Add Chess £25.00 to Order",
				"4. Add Monopoly £34.00 to Order",
				"5. Add Scrabble £22.00 to Order",
				"6. Add Sushi Go! £12.00 to Order",
				"7. Add Member To Order",
				"8. Complete Order",
				"Please enter a number between 1 and 8 inclusive."
				])
                .ThenInput("8\n")
                .CheckOutputContains([
				"Order completed. Games removed from stock",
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
				"Total Cost of Purchases: £901.00",
				"Total Value of Game Sales: £24.00",
				"Total Value of Cafe Sales: £75.00",
				"Total Profit: -£802.00",
				"Total Current Stock Cost: £644.00",
				"Total Stock Value: £654.00",
				"Total Potential Revenue: £753.00",
				"Total Potential Profit: -£148.00",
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


	}
}
