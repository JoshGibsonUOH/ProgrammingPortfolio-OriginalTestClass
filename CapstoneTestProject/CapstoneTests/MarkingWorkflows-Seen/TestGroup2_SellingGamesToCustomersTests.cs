namespace CapstoneTestProject.CapstoneTests.SeenWorkflows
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
                .ThenSelect("3. Capstone Menu")
                .ThenSelect("3. Default Shop")
                .ThenSelect("2. Set Prices of Games in Stock")
                .CheckOutputContains([
				"23 Games in Stock.",
				"1. Exit Menu",
				"2. Catan                                                     5       £40.00",
				"3. Chess                                                     4       £25.00",
				"4. Monopoly                                                  5       £34.00",
				"5. Scrabble                                                  4       £22.00",
				"6. Sushi Go!                                                 5       £12.00"
				])
				.ThenInput("1\n")
                .ThenSelect("4. Sell Games To Customer")
                .CheckOutputContains([
				"Order for Unknown Customer: Total = £0.00",
				"Total: £0.00",
				"3. Add Chess £25.00 to Order"
				])
				.ThenInput("3\n")
                .CheckOutputContains([
				"Chess added to order",
				"Order for Unknown Customer: Total = £25.00",
				"Chess                                              :       £25.00",
				"Total: £25.00",
				"8. Complete Order"
				])
				.ThenInput("8\n")
                .CheckOutputContains([
				"Order completed. Games removed from stock",
				"2. Set Prices of Games in Stock"
				])
				.ThenInput("2\n")
                .CheckOutputContains([
				"22 Games in Stock.",
				"1. Exit Menu",
				"2. Catan                                                     5       £40.00",
				"3. Chess                                                     3       £25.00",
				"4. Monopoly                                                  5       £34.00",
				"5. Scrabble                                                  4       £22.00",
				"6. Sushi Go!                                                 5       £12.00"
				])
				.ThenInput("1\n")
                .ThenExitApplication();
        }

        [Test]
        // Using Default shop sell chess catan and monopoly to check discount applied
        public void Test02_UsingDefaultShopSellChessCatanAndMonopolyToCheckDiscount()
        {
            new TestHelper("Using Default shop sell chess catan and monopoly to check discount applied")
                .ThenSelect("3. Capstone Menu")
                .ThenSelect("3. Default Shop")
                .ThenSelect("2. Set Prices of Games in Stock")
                .CheckOutputContains([
				"23 Games in Stock.",
				"1. Exit Menu",
				"2. Catan                                                     5       £40.00",
				"3. Chess                                                     4       £25.00",
				"4. Monopoly                                                  5       £34.00",
				"5. Scrabble                                                  4       £22.00",
				"6. Sushi Go!                                                 5       £12.00"
				])
				.ThenInput("1\n")
                .ThenSelect("4. Sell Games To Customer")
                .CheckOutputContains([
				"Order for Unknown Customer: Total = £0.00",
				"Total: £0.00",
				"2. Add Catan £40.00 to Order"
				])
				.ThenInput("2\n")
                .CheckOutputContains([
				"Catan added to order",
				"Order for Unknown Customer: Total = £40.00",
				"Catan                                              :       £40.00",
				"Total: £40.00",
				"3. Add Chess £25.00 to Order"
				])
				.ThenInput("3\n")
                .CheckOutputContains([
				"Chess added to order",
				"Order for Unknown Customer: Total = £65.00",
				"Catan                                              :       £40.00",
				"Chess                                              :       £25.00",
				"Total: £65.00",
				"4. Add Monopoly £34.00 to Order"
				])
				.ThenInput("4\n")
                .CheckOutputContains([
				"Monopoly added to order",
				"Order for Unknown Customer: Total = £97.00",
				"Catan                                              :       £40.00",
				"Chess                                              :       £25.00",
				"Monopoly                                           :       £34.00",
				"3 or more games - £2.00 discount",
				"Total: £97.00",
				"8. Complete Order"
				])
				.ThenInput("8\n")
                .CheckOutputContains([
				"Order completed. Games removed from stock",
				"2. Set Prices of Games in Stock"
				])
				.ThenInput("2\n")
                .CheckOutputContains([
				"20 Games in Stock.",
				"1. Exit Menu",
				"2. Catan                                                     4       £40.00",
				"3. Chess                                                     3       £25.00",
				"4. Monopoly                                                  4       £34.00",
				"5. Scrabble                                                  4       £22.00",
				"6. Sushi Go!                                                 5       £12.00"
				])
				.ThenInput("1\n")
                .ThenExitApplication();
        }


        [Test]
        // In this test start with the default shop, then check stock, then sell Chess, Catan, Monopoly, Scrabble and Sushi Go, check discount is applied, then check stock again
        public void Test03_UsingDefaultShopSellChessCatanMonopolyScrabbleAndSushiGoToCheckDiscount()
        {
            new TestHelper("In this test start with the default shop, then check stock, then sell Chess, Catan, Monopoly, Scrabble and Sushi Go, check discount is applied, then check stock again")
                .ThenSelect("3. Capstone Menu")
                .ThenSelect("3. Default Shop")
                .ThenSelect("2. Set Prices of Games in Stock")
                .CheckOutputContains([
				"23 Games in Stock.",
				"1. Exit Menu",
				"2. Catan                                                     5       £40.00",
				"3. Chess                                                     4       £25.00",
				"4. Monopoly                                                  5       £34.00",
				"5. Scrabble                                                  4       £22.00",
				"6. Sushi Go!                                                 5       £12.00"
				])
				.ThenInput("1\n")
                .ThenSelect("4. Sell Games To Customer")
                .CheckOutputContains([
				"Order for Unknown Customer: Total = £0.00",
				"Total: £0.00",
				"2. Add Catan £40.00 to Order"
				])
				.ThenInput("2\n")
                .CheckOutputContains([
				"Catan added to order",
				"Order for Unknown Customer: Total = £40.00",
				"Catan                                              :       £40.00",
				"Total: £40.00",
				"3. Add Chess £25.00 to Order"
				])
				.ThenInput("3\n")
                .CheckOutputContains([
				"Chess added to order",
				"Order for Unknown Customer: Total = £65.00",
				"Catan                                              :       £40.00",
				"Chess                                              :       £25.00",
				"Total: £65.00",
				"4. Add Monopoly £34.00 to Order"
				])
				.ThenInput("4\n")
                .CheckOutputContains([
				"Monopoly added to order",
				"Order for Unknown Customer: Total = £97.00",
				"Catan                                              :       £40.00",
				"Chess                                              :       £25.00",
				"Monopoly                                           :       £34.00",
				"3 or more games - £2.00 discount",
				"Total: £97.00",
				"5. Add Scrabble £22.00 to Order"
				])
				.ThenInput("5\n")
                .CheckOutputContains([
				"Scrabble added to order",
				"Order for Unknown Customer: Total = £119.00",
				"Catan                                              :       £40.00",
				"Chess                                              :       £25.00",
				"Monopoly                                           :       £34.00",
				"Scrabble                                           :       £22.00",
				"3 or more games - £2.00 discount",
				"Total: £119.00",
				"6. Add Sushi Go! £12.00 to Order"
				])
				.ThenInput("6\n")
                .CheckOutputContains([
				"Sushi Go! added to order",
				"Order for Unknown Customer: Total = £128.00",
				"Catan                                              :       £40.00",
				"Chess                                              :       £25.00",
				"Monopoly                                           :       £34.00",
				"Scrabble                                           :       £22.00",
				"Sushi Go!                                          :       £12.00",
				"5 or more games - £5.00 discount",
				"Total: £128.00",
				"8. Complete Order"
				])
				.ThenInput("8\n")
                .CheckOutputContains([
				"Order completed. Games removed from stock",
				"2. Set Prices of Games in Stock"
				])
				.ThenInput("2\n")
                .CheckOutputContains([
				"18 Games in Stock.",
				"1. Exit Menu",
				"2. Catan                                                     4       £40.00",
				"3. Chess                                                     3       £25.00",
				"4. Monopoly                                                  4       £34.00",
				"5. Scrabble                                                  3       £22.00",
				"6. Sushi Go!                                                 4       £12.00"
				])
				.ThenInput("1\n")
                .ThenExitApplication();
        }


        [Test]
        // In this test from the default shop increase the price of Chess to £35, then sell a copy of chess, then check stock again
        public void Test04_UsingTheDefaultShopCheckTheStockChangeThePriceOfChessThenSellCopy()
        {
            new TestHelper("In this test from the default shop increase the price of Chess to £35, then sell a copy of chess, then check stock again")
                .ThenSelect("3. Capstone Menu")
                .ThenSelect("3. Default Shop")
                .ThenSelect("2. Set Prices of Games in Stock")
                .CheckOutputContains([
				"23 Games in Stock.",
				"2. Catan                                                     5       £40.00",
				"3. Chess                                                     4       £25.00",
				"4. Monopoly                                                  5       £34.00",
				"5. Scrabble                                                  4       £22.00",
				"6. Sushi Go!                                                 5       £12.00"
				])
				.ThenInput("3\n")
                .CheckOutputContains([
				"What is the new price for Chess?"
				])
				.ThenInput("35\n")
                .CheckOutputContains([
				"23 Games in Stock.",
				"1. Exit Menu",
				"2. Catan                                                     5       £40.00",
				"3. Chess                                                     4       £35.00",
				"4. Monopoly                                                  5       £34.00",
				"5. Scrabble                                                  4       £22.00",
				"6. Sushi Go!                                                 5       £12.00"
				])
				.ThenInput("1\n")
                .ThenSelect("4. Sell Games To Customer")
                .CheckOutputContains([
				"Order for Unknown Customer: Total = £0.00",
				"Total: £0.00",
				"3. Add Chess £35.00 to Order"
				])
				.ThenInput("3\n")
                .CheckOutputContains([
				"Chess added to order",
				"Order for Unknown Customer: Total = £35.00",
				"Chess                                              :       £35.00",
				"Total: £35.00",
				"8. Complete Order"
				])
				.ThenInput("8\n")
                .CheckOutputContains([
				"Order completed. Games removed from stock",
				"2. Set Prices of Games in Stock"
				])
				.ThenInput("2\n")
                .CheckOutputContains([
				"22 Games in Stock.",
				"1. Exit Menu",
				"2. Catan                                                     5       £40.00",
				"3. Chess                                                     3       £35.00",
				"4. Monopoly                                                  5       £34.00",
				"5. Scrabble                                                  4       £22.00",
				"6. Sushi Go!                                                 5       £12.00"
				])
				.ThenInput("1\n")
                .ThenExitApplication();
        }

        [Test]
        // In this test using the default shop check stock then sell two copies of monopoly and one copy of scrabble, check discount applied and then check stock
        public void Test05_UsingTheDefaultShopSellTwoCopiesOfMonopolyAndOneCopyOfScrabbleToCheckDiscount()
        {
            new TestHelper("In this test using the default shop check stock then sell two copies of monopoly and one copy of scrabble, check discount applied and then check stock")
                .ThenSelect("3. Capstone Menu")
                .ThenSelect("3. Default Shop")
                .ThenSelect("2. Set Prices of Games in Stock")
                .CheckOutputContains([
				"23 Games in Stock.",
				"1. Exit Menu",
				"2. Catan                                                     5       £40.00",
				"3. Chess                                                     4       £25.00",
				"4. Monopoly                                                  5       £34.00",
				"5. Scrabble                                                  4       £22.00",
				"6. Sushi Go!                                                 5       £12.00"
				])
				.ThenInput("1\n")
                .ThenSelect("4. Sell Games To Customer")
                .CheckOutputContains([
				"Order for Unknown Customer: Total = £0.00",
				"Total: £0.00",
				"4. Add Monopoly £34.00 to Order"
				])
				.ThenInput("4\n")
                .CheckOutputContains([
				"Monopoly added to order",
				"Order for Unknown Customer: Total = £34.00",
				"Monopoly                                           :       £34.00",
				"Total: £34.00",
				"4. Add Monopoly £34.00 to Order"
				])
				.ThenInput("4\n")
                .CheckOutputContains([
				"Monopoly added to order",
				"Order for Unknown Customer: Total = £68.00",
				"Monopoly                                           :       £34.00",
				"Monopoly                                           :       £34.00",
				"Total: £68.00",
				"5. Add Scrabble £22.00 to Order"
				])
				.ThenInput("5\n")
                .CheckOutputContains([
				"Scrabble added to order",
				"Order for Unknown Customer: Total = £88.00",
				"Monopoly                                           :       £34.00",
				"Monopoly                                           :       £34.00",
				"Scrabble                                           :       £22.00",
				"3 or more games - £2.00 discount",
				"Total: £88.00",
				"8. Complete Order"
				])
				.ThenInput("8\n")
                .CheckOutputContains([
				"Order completed. Games removed from stock",
				"2. Set Prices of Games in Stock"
				])
				.ThenInput("2\n")
                .CheckOutputContains([
				"20 Games in Stock.",
				"1. Exit Menu",
				"2. Catan                                                     5       £40.00",
				"3. Chess                                                     4       £25.00",
				"4. Monopoly                                                  3       £34.00",
				"5. Scrabble                                                  3       £22.00",
				"6. Sushi Go!                                                 5       £12.00"
				])
				.ThenInput("1\n")
                .ThenExitApplication();
        }

        [Test]
        // In this test using the default shop check stock then sell four copies of chess and three copies of monopoly, check discount then check stock
        public void Test06_UsingDefaultShopSellFourCopiesOfChessAndThreeCopiesOfMonopolyToCheckDiscount()
        {
            new TestHelper("In this test using the default shop check stock then sell four copies of chess and three copies of monopoly, check discount then check stock")
                .ThenSelect("3. Capstone Menu")
                .ThenSelect("3. Default Shop")
                .ThenSelect("2. Set Prices of Games in Stock")
                .CheckOutputContains([
				"23 Games in Stock.",
				"1. Exit Menu",
				"2. Catan                                                     5       £40.00",
				"3. Chess                                                     4       £25.00",
				"4. Monopoly                                                  5       £34.00",
				"5. Scrabble                                                  4       £22.00",
				"6. Sushi Go!                                                 5       £12.00"
				])
				.ThenInput("1\n")
                .ThenSelect("4. Sell Games To Customer")
                .CheckOutputContains([
				"Order for Unknown Customer: Total = £0.00",
				"Total: £0.00",
				"3. Add Chess £25.00 to Order"
				])
				.ThenInput("3\n")
                .CheckOutputContains([
				"Chess added to order",
				"Order for Unknown Customer: Total = £25.00",
				"Chess                                              :       £25.00",
				"Total: £25.00",
				"3. Add Chess £25.00 to Order"
				])
				.ThenInput("3\n")
                .CheckOutputContains([
				"Chess added to order",
				"Order for Unknown Customer: Total = £50.00",
				"Chess                                              :       £25.00",
				"Chess                                              :       £25.00",
				"Total: £50.00",
				"3. Add Chess £25.00 to Order"
				])
				.ThenInput("3\n")
                .CheckOutputContains([
				"Chess added to order",
				"Order for Unknown Customer: Total = £73.00",
				"Chess                                              :       £25.00",
				"Chess                                              :       £25.00",
				"Chess                                              :       £25.00",
				"3 or more games - £2.00 discount",
				"Total: £73.00",
				"3. Add Chess £25.00 to Order"
				])
				.ThenInput("3\n")
                .CheckOutputContains([
				"Chess added to order",
				"Order for Unknown Customer: Total = £98.00",
				"Chess                                              :       £25.00",
				"Chess                                              :       £25.00",
				"Chess                                              :       £25.00",
				"Chess                                              :       £25.00",
				"3 or more games - £2.00 discount",
				"Total: £98.00",
				"3. Add Monopoly £34.00 to Order"
				])
				.ThenInput("3\n")
                .CheckOutputContains([
				"Monopoly added to order",
				"Order for Unknown Customer: Total = £129.00",
				"Chess                                              :       £25.00",
				"Chess                                              :       £25.00",
				"Chess                                              :       £25.00",
				"Chess                                              :       £25.00",
				"Monopoly                                           :       £34.00",
				"5 or more games - £5.00 discount",
				"Total: £129.00",
				"3. Add Monopoly £34.00 to Order"
				])
				.ThenInput("3\n")
                .CheckOutputContains([
				"Monopoly added to order",
				"Order for Unknown Customer: Total = £163.00",
				"Chess                                              :       £25.00",
				"Chess                                              :       £25.00",
				"Chess                                              :       £25.00",
				"Chess                                              :       £25.00",
				"Monopoly                                           :       £34.00",
				"Monopoly                                           :       £34.00",
				"5 or more games - £5.00 discount",
				"Total: £163.00",
				"3. Add Monopoly £34.00 to Order"
				])
				.ThenInput("3\n")
                .CheckOutputContains([
				"Monopoly added to order",
				"Order for Unknown Customer: Total = £197.00",
				"Chess                                              :       £25.00",
				"Chess                                              :       £25.00",
				"Chess                                              :       £25.00",
				"Chess                                              :       £25.00",
				"Monopoly                                           :       £34.00",
				"Monopoly                                           :       £34.00",
				"Monopoly                                           :       £34.00",
				"5 or more games - £5.00 discount",
				"Total: £197.00",
				"7. Complete Order"
				])
				.ThenInput("7\n")
                .CheckOutputContains([
				"Order completed. Games removed from stock",
				"2. Set Prices of Games in Stock"
				])
				.ThenInput("2\n")
                .CheckOutputContains([
				"16 Games in Stock.",
				"1. Exit Menu",
				"2. Catan                                                     5       £40.00",
				"3. Chess                                                     0       £25.00",
				"4. Monopoly                                                  2       £34.00",
				"5. Scrabble                                                  4       £22.00",
				"6. Sushi Go!                                                 5       £12.00"
				])
				.ThenInput("1\n")
                .ThenExitApplication();
        }


        [Test]
        // In this test check summary report then sell one copy of chess, then check summary report
        public void Test07_UsingTheDefaultShopSellOneCopyOfScrabbleThenCheckSummary()
        {
            new TestHelper("In this test check summary report then sell one copy of chess, then check summary report")
                .ThenSelect("3. Capstone Menu")
                .ThenSelect("3. Default Shop")
                .ThenSelect("7. View Business Reports")
                .ThenSelect("2. View Business Summary Report")
                .CheckOutputContains([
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
                .ThenSelect("1. Exit Menu")
                .ThenSelect("4. Sell Games To Customer")
                .CheckOutputContains([
				"Order for Unknown Customer: Total = £0.00",
				"Total: £0.00",
				"5. Add Scrabble £22.00 to Order"
				])
				.ThenInput("5\n")
                .CheckOutputContains([
				"Scrabble added to order",
				"Order for Unknown Customer: Total = £22.00",
				"Scrabble                                           :       £22.00",
				"Total: £22.00",
				"8. Complete Order"
				])
				.ThenInput("8\n")
                .CheckOutputContains([
				"Order completed. Games removed from stock",
				"7. View Business Reports"
				])
				.ThenInput("7\n")
                .ThenSelect("2. View Business Summary Report")
                .CheckOutputContains([
				"",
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
                .ThenExitApplication();
        }


        [Test]
        // Using the default shop check summary report, the sell one copy of Chess, then sell one copy of Catan, then check summary report again
        public void Test08_UsingDefaultShopSellOneCopyOfChessThenSellOneCopyOfCatanThenCheckSummary()
        {
            new TestHelper("Using the default shop check summary report, the sell one copy of Chess, then sell one copy of Catan, then check summary report again")
                .ThenSelect("3. Capstone Menu")
                .ThenSelect("3. Default Shop")
                .ThenSelect("7. View Business Reports")
                .ThenSelect("2. View Business Summary Report")
                .CheckOutputContains([
 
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
                .ThenSelect("1. Exit Menu")
                .ThenSelect("4. Sell Games To Customer")
                .CheckOutputContains([
				"Order for Unknown Customer: Total = £0.00",
				"Total: £0.00",
				"3. Add Chess £25.00 to Order"
				])
				.ThenInput("3\n")
                .CheckOutputContains([
				"Chess added to order",
				"Order for Unknown Customer: Total = £25.00",
				"Chess                                              :       £25.00",
				"Total: £25.00",
				"8. Complete Order"
				])
				.ThenInput("8\n")
                .CheckOutputContains([
				"Order completed. Games removed from stock",
				"4. Sell Games To Customer"
				])
				.ThenInput("4\n")
                .CheckOutputContains([
				"Order for Unknown Customer: Total = £0.00",
				"Total: £0.00",
				"2. Add Catan £40.00 to Order"
				])
				.ThenInput("2\n")
                .CheckOutputContains([
				"Catan added to order",
				"Order for Unknown Customer: Total = £40.00",
				"Catan                                              :       £40.00",
				"Total: £40.00",
				"8. Complete Order"
				])
				.ThenInput("8\n")
                .CheckOutputContains([
				"Order completed. Games removed from stock",
				"7. View Business Reports"
				])
				.ThenInput("7\n")
                .ThenSelect("2. View Business Summary Report")
                .CheckOutputContains([
 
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
                .ThenExitApplication();
        }


        [Test]
        // In this test from the default shop check the summary report that has no sales, and the sales report that has no sales, then sell one copy of chess and one copy of scrabble, then check summary report and sales report
        public void Test09_UsingDefaultShopSell1CopyOfChessAndOneCopyOfScrabbleThenCheckSummaryAndSalesReport()
        {
            new TestHelper("In this test from the default shop check the summary report that has no sales, and the sales report that has no sales, then sell one copy of chess and one copy of scrabble, then check summary report and sales report")
                .ThenSelect("3. Capstone Menu")
                .ThenSelect("3. Default Shop")
                .ThenSelect("7. View Business Reports")
                .ThenSelect("2. View Business Summary Report")
                .CheckOutputContains([
 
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
                .ThenSelect("4. View Sales Report")
                .CheckOutputContains([
				"View Sales Report",
				"1. Exit Menu"
				])
				.ThenInput("1\n")
                .ThenSelect("1. Exit Menu")
                .ThenSelect("4. Sell Games To Customer")
                .CheckOutputContains([
				"Order for Unknown Customer: Total = £0.00",
				"Total: £0.00",
				"3. Add Chess £25.00 to Order"
				])
				.ThenInput("3\n")
                .CheckOutputContains([
				"Chess added to order",
				"Order for Unknown Customer: Total = £25.00",
				"Chess                                              :       £25.00",
				"Total: £25.00",
				"5. Add Scrabble £22.00 to Order"
				])
				.ThenInput("5\n")
                .CheckOutputContains([
				"Scrabble added to order",
				"Order for Unknown Customer: Total = £47.00",
				"Chess                                              :       £25.00",
				"Scrabble                                           :       £22.00",
				"Total: £47.00",
				"8. Complete Order"
				])
				.ThenInput("8\n")
                .CheckOutputContains([
				"Order completed. Games removed from stock",
				"7. View Business Reports"
				])
				.ThenInput("7\n")
                .ThenSelect("2. View Business Summary Report")
                .CheckOutputContains([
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
                .ThenSelect("4. View Sales Report")
                .CheckOutputContains([
				"View Sales Report",
				"2. Order for Unknown Customer: Total = £47.00"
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
				"1. Exit Menu"
				])
				.ThenInput("1\n")
                .ThenExitApplication();
        }


        [Test]
        // From the default shop check that there are no sales in the summary report or the sales report, then sell one copy of catan, chess and monopoly, check discount applied, then check summary report and sales report
        public void Test10_UsingDefaultShopSellOneCopyOfCatanOneCopyOfChessAndOneCopyOfMonopolyThenCheckSummaryAndSalesReport()
        {
            new TestHelper("From the default shop check that there are no sales in the summary report or the sales report, then sell one copy of catan, chess and monopoly, check discount applied, then check summary report and sales report")
                .ThenSelect("3. Capstone Menu")
                .ThenSelect("3. Default Shop")
                .ThenSelect("7. View Business Reports")
                .ThenSelect("2. View Business Summary Report")
                .CheckOutputContains([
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
                .ThenSelect("4. View Sales Report")
                .CheckOutputContains([
				"View Sales Report",
				"1. Exit Menu"
				])
				.ThenInput("1\n")
                .ThenSelect("1. Exit Menu")
                .ThenSelect("4. Sell Games To Customer")
                .CheckOutputContains([
				"Order for Unknown Customer: Total = £0.00",
				"Total: £0.00",
				"2. Add Catan £40.00 to Order"
				])
				.ThenInput("2\n")
                .CheckOutputContains([
				"Catan added to order",
				"Order for Unknown Customer: Total = £40.00",
				"Catan                                              :       £40.00",
				"Total: £40.00",
				"3. Add Chess £25.00 to Order"
				])
				.ThenInput("3\n")
                .CheckOutputContains([
				"Chess added to order",
				"Order for Unknown Customer: Total = £65.00",
				"Catan                                              :       £40.00",
				"Chess                                              :       £25.00",
				"Total: £65.00",
				"4. Add Monopoly £34.00 to Order"
				])
				.ThenInput("4\n")
                .CheckOutputContains([
				"Monopoly added to order",
				"Order for Unknown Customer: Total = £97.00",
				"Catan                                              :       £40.00",
				"Chess                                              :       £25.00",
				"Monopoly                                           :       £34.00",
				"3 or more games - £2.00 discount",
				"Total: £97.00",
				"8. Complete Order"
				])
				.ThenInput("8\n")
                .CheckOutputContains([
				"Order completed. Games removed from stock",
				"7. View Business Reports"
				])
				.ThenInput("7\n")
                .ThenSelect("2. View Business Summary Report")
                .CheckOutputContains([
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
                .ThenSelect("4. View Sales Report")
                .CheckOutputContains([
				"View Sales Report",
				"2. Order for Unknown Customer: Total = £97.00"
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
				"1. Exit Menu"
				])
				.ThenInput("1\n")
                .ThenExitApplication();
        }


        [Test]
        // In this test using the empty shop check the summary report then from dodgy dave order 10 copies of chess then check game stock and summaty report then sell one copy of chess to a customer and check summary report and sales report. Then change the price of chess and check summary report and sales report
        public void Test11_UsingEmptyShopOrder10CopiesOfChessFromDodgyDaveSellToCustomerThenChangePrice()
        {
            new TestHelper("In this test using the empty shop check the summary report then from dodgy dave order 10 copies of chess then check game stock and summaty report then sell one copy of chess to a customer and check summary report and sales report. Then change the price of chess and check summary report and sales report")
                .ThenSelect("3. Capstone Menu")
                .ThenSelect("2. Empty Shop")
                .ThenSelect("2. Set Prices of Games in Stock")
                .CheckOutputContains([
				"0 Games in Stock.",
				"1. Exit Menu"
				])
				.ThenInput("1\n")
                .ThenSelect("7. View Business Reports")
                .ThenSelect("2. View Business Summary Report")
                .CheckOutputContains([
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
                .ThenSelect("1. Exit Menu")
                .ThenSelect("3. Order Games From Supplier")
                .ThenSelect("3. Order From DodgyDavesGamesWarehouse.txt")
                .CheckOutputContains([
				"Delivery £0.00",
				"Total £0.00",
				"5. Add Chess £28.00 to Order"
				])
				.ThenInput("5\n")
                .CheckOutputContains([
				"How many copies of Chess would you like to add?"
				])
				.ThenInput("10\n")
                .CheckOutputContains([
				"Chess 10 units £280.00",
				"Delivery £15.00",
				"Total £295.00",
				"18. Complete Order"
				])
				.ThenInput("18\n")
                .CheckOutputContains([
				"Order completed: games added to stock.",
				"1. Exit Menu"
				])
				.ThenInput("1\n")
                .ThenSelect("2. Set Prices of Games in Stock")
                .CheckOutputContains([
				"10 Games in Stock.",
				"1. Exit Menu",
				"2. Chess                                                    10      £150.00"
				])
				.ThenInput("1\n")
                .ThenSelect("7. View Business Reports")
                .ThenSelect("2. View Business Summary Report")
                .CheckOutputContains([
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
                .ThenSelect("1. Exit Menu")
                .ThenSelect("4. Sell Games To Customer")
                .CheckOutputContains([
				"Order for Unknown Customer: Total = £0.00",
				"Total: £0.00",
				"2. Add Chess £150.00 to Order"
				])
				.ThenInput("2\n")
                .CheckOutputContains([
				"Chess added to order",
				"Order for Unknown Customer: Total = £150.00",
				"Chess                                              :      £150.00",
				"Total: £150.00",
				"4. Complete Order"
				])
				.ThenInput("4\n")
                .CheckOutputContains([
				"Order completed. Games removed from stock",
				"7. View Business Reports"
				])
				.ThenInput("7\n")
                .ThenSelect("2. View Business Summary Report")
                .CheckOutputContains([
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
                .ThenSelect("4. View Sales Report")
                .CheckOutputContains([
				"View Sales Report",
				"2. Order for Unknown Customer: Total = £150.00"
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
				"1. Exit Menu"
				])
				.ThenInput("1\n")
                .ThenSelect("1. Exit Menu")
                .ThenSelect("2. Set Prices of Games in Stock")
                .CheckOutputContains([
				"9 Games in Stock.",
				"2. Chess                                                     9      £150.00"
				])
				.ThenInput("2\n")
                .CheckOutputContains([
				"What is the new price for Chess?"
				])
				.ThenInput("30\n")
                .CheckOutputContains([
				"9 Games in Stock.",
				"1. Exit Menu",
				"2. Chess                                                     9       £30.00"
				])
				.ThenInput("1\n")
                .ThenSelect("7. View Business Reports")
                .ThenSelect("2. View Business Summary Report")
                .CheckOutputContains([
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
                .ThenSelect("4. View Sales Report")
                .CheckOutputContains([
				"View Sales Report",
				"2. Order for Unknown Customer: Total = £150.00"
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
				"1. Exit Menu"
				])
				.ThenInput("1\n")
                .ThenExitApplication();
        }


        [Test]
        // In this test using the default shop check the summary report, then buy 8 copies of chess from Dodgy Dave and check the summary report, then sell a copy of chess to a customer and check summary report to ensure that the cheaper copy of chess was sold
        public void Test12_UsingDefaultShopBuy8CopiesOfChessFromDodgyDaveThenSellACopyAndEnsureThatTheCheapestCopyWasSold()
        {
            new TestHelper("In this test using the default shop check the summary report, then buy 8 copies of chess from Dodgy Dave and check the summary report, then sell a copy of chess to a customer and check summary report to ensure that the cheaper copy of chess was sold")
                .ThenSelect("3. Capstone Menu")
                .ThenSelect("3. Default Shop")
                .ThenSelect("7. View Business Reports")
                .ThenSelect("2. View Business Summary Report")
                .CheckOutputContains([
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
                .ThenSelect("1. Exit Menu")
                .ThenSelect("3. Order Games From Supplier")
                .ThenSelect("3. Order From DodgyDavesGamesWarehouse.txt")
                .CheckOutputContains([
				"Delivery £0.00",
				"Total £0.00",
				"5. Add Chess £28.00 to Order"
				])
				.ThenInput("5\n")
                .CheckOutputContains([
				"How many copies of Chess would you like to add?"
				])
				.ThenInput("8\n")
                .CheckOutputContains([
				"Chess 8 units £224.00",
				"Delivery £15.00",
				"Total £239.00",
				"18. Complete Order"
				])
				.ThenInput("18\n")
                .CheckOutputContains([
				"Order completed: games added to stock.",
				"1. Exit Menu"
				])
				.ThenInput("1\n")
                .ThenSelect("7. View Business Reports")
                .ThenSelect("2. View Business Summary Report")
                .CheckOutputContains([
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
                .ThenSelect("1. Exit Menu")
                .ThenSelect("4. Sell Games To Customer")
                .CheckOutputContains([
				"Order for Unknown Customer: Total = £0.00",
				"Total: £0.00",
				"3. Add Chess £25.00 to Order"
				])
				.ThenInput("3\n")
                .CheckOutputContains([
				"Chess added to order",
				"Order for Unknown Customer: Total = £25.00",
				"Chess                                              :       £25.00",
				"Total: £25.00",
				"8. Complete Order"
				])
				.ThenInput("8\n")
                .CheckOutputContains([
				"Order completed. Games removed from stock",
				"7. View Business Reports"
				])
				.ThenInput("7\n")
                .ThenSelect("2. View Business Summary Report")
                .CheckOutputContains([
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
                .ThenExitApplication();
        }


        [Test]
        // In this test using the default shop check the summary report, then order 7 copies of monopoly from dodgy dave, then check summary report, then sell one copy of monopoly to customer, then check summary report
        public void Test13_UsingDefaultShopBuy7CopiesOfMonopolyFromDodgyDaveThenSellACopyOfMonopolyAndEnsureThatTheCheapestCopyIsSold()
        {
            new TestHelper("In this test using the default shop check the summary report, then order 7 copies of monopoly from dodgy dave, then check summary report, then sell one copy of monopoly to customer, then check summary report")
                .ThenSelect("3. Capstone Menu")
                .ThenSelect("3. Default Shop")
                .ThenSelect("7. View Business Reports")
                .ThenSelect("2. View Business Summary Report")
                .CheckOutputContains([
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
                .ThenSelect("1. Exit Menu")
                .ThenSelect("3. Order Games From Supplier")
                .ThenSelect("3. Order From DodgyDavesGamesWarehouse.txt")
                .CheckOutputContains([
				"Delivery £0.00",
				"Total £0.00",
				"12. Add Monopoly £25.00 to Order"
				])
				.ThenInput("12\n")
                .CheckOutputContains([
				"How many copies of Monopoly would you like to add?"
				])
				.ThenInput("7\n")
                .CheckOutputContains([
				"Monopoly 7 units £175.00",
				"Delivery £15.00",
				"Total £190.00",
				"18. Complete Order"
				])
				.ThenInput("18\n")
                .CheckOutputContains([
				"Order completed: games added to stock.",
				"1. Exit Menu"
				])
				.ThenInput("1\n")
                .ThenSelect("7. View Business Reports")
                .ThenSelect("2. View Business Summary Report")
                .CheckOutputContains([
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
                .ThenSelect("1. Exit Menu")
                .ThenSelect("4. Sell Games To Customer")
                .CheckOutputContains([
				"Order for Unknown Customer: Total = £0.00",
				"Total: £0.00",
				"4. Add Monopoly £34.00 to Order"
				])
				.ThenInput("4\n")
                .CheckOutputContains([
				"Monopoly added to order",
				"Order for Unknown Customer: Total = £34.00",
				"Monopoly                                           :       £34.00",
				"Total: £34.00",
				"8. Complete Order"
				])
				.ThenInput("8\n")
                .CheckOutputContains([
				"Order completed. Games removed from stock",
				"7. View Business Reports"
				])
				.ThenInput("7\n")
                .ThenSelect("2. View Business Summary Report")
                .CheckOutputContains([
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
                .ThenExitApplication();
        }


        [Test]
        // In this test using the default shop check the summary report, then order 5 copies of Monopoly and 5 copies of Chess from Dodgy Dave, then check the summary report, then sell 1 copy of monopoly and 1 copy of chess to a customer, then check summary report
        public void Test14_UsingDefaultShopOrder5CopiesFoMonopolyAnd5CopiesOfChessFromDodgyDaveThenSelllACopyOfMonopolyAndACopyOfChessAndEnsureCheapestCopiesAreSold()
        {
            new TestHelper("In this test using the default shop check the summary report, then order 5 copies of Monopoly and 5 copies of Chess from Dodgy Dave, then check the summary report, then sell 1 copy of monopoly and 1 copy of chess to a customer, then check summary report")
                .ThenSelect("3. Capstone Menu")
                .ThenSelect("3. Default Shop")
                .ThenSelect("7. View Business Reports")
                .ThenSelect("2. View Business Summary Report")
                .CheckOutputContains([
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
                .ThenSelect("1. Exit Menu")
                .ThenSelect("3. Order Games From Supplier")
                .ThenSelect("3. Order From DodgyDavesGamesWarehouse.txt")
                .CheckOutputContains([
				"Delivery £0.00",
				"Total £0.00",
				"12. Add Monopoly £25.00 to Order"
				])
				.ThenInput("12\n")
                .CheckOutputContains([
				"How many copies of Monopoly would you like to add?"
				])
				.ThenInput("5\n")
                .CheckOutputContains([
				"Monopoly 5 units £125.00",
				"Delivery £15.00",
				"Total £140.00",
				"5. Add Chess £28.00 to Order"
				])
				.ThenInput("5\n")
                .CheckOutputContains([
				"How many copies of Chess would you like to add?"
				])
				.ThenInput("5\n")
                .CheckOutputContains([
				"Monopoly 5 units £125.00",
				"Chess 5 units £140.00",
				"Delivery £15.00",
				"Total £280.00",
				"18. Complete Order"
				])
				.ThenInput("18\n")
                .CheckOutputContains([
				"Order completed: games added to stock.",
				"1. Exit Menu"
				])
				.ThenInput("1\n")
                .ThenSelect("7. View Business Reports")
                .ThenSelect("2. View Business Summary Report")
                .CheckOutputContains([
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
                .ThenSelect("1. Exit Menu")
                .ThenSelect("4. Sell Games To Customer")
                .CheckOutputContains([
				"Order for Unknown Customer: Total = £0.00",
				"Total: £0.00",
				"4. Add Monopoly £34.00 to Order"
				])
				.ThenInput("4\n")
                .CheckOutputContains([
				"Monopoly added to order",
				"Order for Unknown Customer: Total = £34.00",
				"Monopoly                                           :       £34.00",
				"Total: £34.00",
				"3. Add Chess £25.00 to Order"
				])
				.ThenInput("3\n")
                .CheckOutputContains([
				"Chess added to order",
				"Order for Unknown Customer: Total = £59.00",
				"Monopoly                                           :       £34.00",
				"Chess                                              :       £25.00",
				"Total: £59.00",
				"8. Complete Order"
				])
				.ThenInput("8\n")
                .CheckOutputContains([
				"Order completed. Games removed from stock",
				"7. View Business Reports"
				])
				.ThenInput("7\n")
                .ThenSelect("2. View Business Summary Report")
                .CheckOutputContains([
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
                .ThenExitApplication();
        }


		[Test]
		// In this test using the default shop check summary report, then sell one copy of sushi go to customer and check summary report, then buy 5 copies of sushi go from Erin's Emporium and check summary report, then selll one copy of sushi go to customer and check summary report
		public void Test15_UsingTheDefaultShopSell1CopyOfSushiGoThenBuy5CopiesOfSushiGoFromErinsEmporiumThenSellL1CopyOfSushiGoAndEnsureCheapestCopiesAreSold()
		{
			new TestHelper("In this test using the default shop check summary report, then sell one copy of sushi go to customer and check summary report, then buy 5 copies of sushi go from Erin's Emporium and check summary report, then selll one copy of sushi go to customer and check summary report")
				.ThenSelect("3. Capstone Menu")
				.ThenSelect("3. Default Shop")
				.ThenSelect("7. View Business Reports")
				.ThenSelect("2. View Business Summary Report")
				.CheckOutputContains([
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
				.ThenSelect("1. Exit Menu")
				.ThenSelect("4. Sell Games To Customer")
				.CheckOutputContains([
				"Order for Unknown Customer: Total = £0.00",
				"Total: £0.00",
				"6. Add Sushi Go! £12.00 to Order"
				])
				.ThenInput("6\n")
				.CheckOutputContains([
				"Sushi Go! added to order",
				"Order for Unknown Customer: Total = £12.00",
				"Sushi Go!                                          :       £12.00",
				"Total: £12.00",
				"8. Complete Order"
				])
				.ThenInput("8\n")
				.CheckOutputContains([
				"Order completed. Games removed from stock",
				"7. View Business Reports"
				])
				.ThenInput("7\n")
				.ThenSelect("2. View Business Summary Report")
				.CheckOutputContains([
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
				.ThenSelect("1. Exit Menu")
				.ThenSelect("3. Order Games From Supplier")
				.ThenSelect("4. Order From ErinsLuxuryGameEmporium.txt")
				.CheckOutputContains([
				"Delivery £0.00",
				"Total £0.00",
				"23. Add Sushi Go! £6.00 to Order"
				])
				.ThenInput("23\n")
				.CheckOutputContains([
				"How many copies of Sushi Go! would you like to add?"
				])
				.ThenInput("5\n")
				.CheckOutputContains([
				"Sushi Go! 5 units £30.00",
				"Delivery £20.00",
				"Total £50.00",
				"27. Complete Order"
				])
				.ThenInput("27\n")
				.CheckOutputContains([
				"Order completed: games added to stock.",
				"1. Exit Menu"
				])
				.ThenInput("1\n")
				.ThenSelect("7. View Business Reports")
				.ThenSelect("2. View Business Summary Report")
				.CheckOutputContains([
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
				.ThenSelect("1. Exit Menu")
				.ThenSelect("4. Sell Games To Customer")
				.CheckOutputContains([
				"Order for Unknown Customer: Total = £0.00",
				"Total: £0.00",
				"6. Add Sushi Go! £12.00 to Order"
				])
				.ThenInput("6\n")
				.CheckOutputContains([
				"Sushi Go! added to order",
				"Order for Unknown Customer: Total = £12.00",
				"Sushi Go!                                          :       £12.00",
				"Total: £12.00",
				"8. Complete Order"
				])
				.ThenInput("8\n")
				.CheckOutputContains([
				"Order completed. Games removed from stock",
				"7. View Business Reports"
				])
				.ThenInput("7\n")
				.ThenSelect("2. View Business Summary Report")
				.CheckOutputContains([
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
				.ThenExitApplication();
		}
	}
}
