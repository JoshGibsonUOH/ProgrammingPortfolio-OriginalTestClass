
namespace CapstoneTestProject.CapstoneTests.DetailedMarkingWorkflows
{
	[TestFixture]
	[NonParallelizable]
	internal class TestGroup4_HiringCafeTablesTests
	{
        [Test]
        // In this test using the default shop a bronze member hires a table for 2, then orders refreshments then closes the tab, then check summary report and cafe sales report
        public void Test01_UsingDefaultShopBronzeMemberCanHireATableForTwo()
        {
            new TestHelper("In this test using the default shop a bronze member hires a table for 2, then orders refreshments then closes the tab, then check summary report and cafe sales report")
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
                .ThenInput("6\n")
                .CheckOutputContains([
				"Cafe Table Management",
				"1. Exit Menu",
				"2. Allocate Game Copy to Cafe",
				"3. Hire Table : [2 seats][2 seats][4 seats][6 seats]",
				"4. Manage Open Tab",
				"Please enter a number between 1 and 4 inclusive."
				])
                .ThenInput("3\n")
                .CheckOutputContains(["Please enter member email address."])
                .ThenInput("amber.autumn@example.com\n")
                .CheckOutputContains([
				"Found member Amber Autumn",
				"How many players are there in your group?"
				])
                .ThenInput("2\n")
                .CheckOutputContains([
				"Select Game",
				"1. Exit Menu",
				"2. Chess (40 minutes for 2 players)",
				"3. Monopoly (40 minutes for 2 players)",
				"4. Scrabble (30 minutes for 2 players)",
				"5. Sushi Go! (8 minutes for 2 players)",
				"Please enter a number between 1 and 5 inclusive."
				])
                .ThenInput("3\n")
                .CheckOutputContains([
				"Cafe Table Management",
				"1. Exit Menu",
				"2. Allocate Game Copy to Cafe",
				"3. Hire Table : [2 seats][4 seats][6 seats]",
				"4. Manage Open Tab",
				"Please enter a number between 1 and 4 inclusive."
				])
                .ThenInput("4\n")
                .CheckOutputContains([
				"Manage Open Tab",
				"1. Exit Menu",
				"2. Amber Autumn (amber.autumn@example.com)",
				"Please enter a number between 1 and 2 inclusive."
				])
                .ThenInput("2\n")
                .CheckOutputContains([
				"Amber Autumn (amber.autumn@example.com)",
				"Table for Amber Autumn (amber.autumn@example.com) and 2 guests : £5.00",
				"Table Hire for 2: £5.00",
				"Total: £5.00",
				"1. Exit Menu",
				"2. Coffee : £1.50",
				"3. Tea : £1.00",
				"4. Muffin : £2.50",
				"5. Chocolate Bar : £1.20",
				"6. Close tab for Amber Autumn (amber.autumn@example.com).",
				"Please enter a number between 1 and 6 inclusive."
				])
                .ThenInput("2\n")
                .CheckOutputContains([
				"Amber Autumn (amber.autumn@example.com)",
				"Table for Amber Autumn (amber.autumn@example.com) and 2 guests : £6.50",
				"Table Hire for 2: £5.00",
				"Coffee: £1.50",
				"Total: £6.50",
				"1. Exit Menu",
				"2. Coffee : £1.50",
				"3. Tea : £1.00",
				"4. Muffin : £2.50",
				"5. Chocolate Bar : £1.20",
				"6. Close tab for Amber Autumn (amber.autumn@example.com).",
				"Please enter a number between 1 and 6 inclusive."
				])
                .ThenInput("2\n")
                .CheckOutputContains([
				"Amber Autumn (amber.autumn@example.com)",
				"Table for Amber Autumn (amber.autumn@example.com) and 2 guests : £8.00",
				"Table Hire for 2: £5.00",
				"Coffee: £1.50",
				"Coffee: £1.50",
				"Total: £8.00",
				"1. Exit Menu",
				"2. Coffee : £1.50",
				"3. Tea : £1.00",
				"4. Muffin : £2.50",
				"5. Chocolate Bar : £1.20",
				"6. Close tab for Amber Autumn (amber.autumn@example.com).",
				"Please enter a number between 1 and 6 inclusive."
				])
                .ThenInput("6\n")
                .CheckOutputContains([
				"Manage Open Tab",
				"1. Exit Menu",
				"Please enter a number between 1 and 1 inclusive."
				])
                .ThenInput("1\n")
                .CheckOutputContains([
				"Cafe Table Management",
				"1. Exit Menu",
				"2. Allocate Game Copy to Cafe",
				"3. Hire Table : [2 seats][2 seats][4 seats][6 seats]",
				"4. Manage Open Tab",
				"Please enter a number between 1 and 4 inclusive."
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
				"Total Value of Cafe Sales: £83.00",
				"Total Profit: -£768.00",
				"Total Current Stock Cost: £630.00",
				"Total Stock Value: £618.00",
				"Total Potential Revenue: £701.00",
				"Total Potential Profit: -£150.00",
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
                .ThenInput("5\n")
                .CheckOutputContains([
				"View Cafe Report",
				"1. Exit Menu",
				"2. Table for Amber Autumn (amber.autumn@example.com) and 2 guests : £8.00",
				"Please enter a number between 1 and 2 inclusive."
				])
                .ThenInput("2\n")
                .CheckOutputContains([
				"Table for Amber Autumn (amber.autumn@example.com) and 2 guests : £8.00",
				"Table Hire for 2: £5.00",
				"Coffee: £1.50",
				"Coffee: £1.50",
				"Total: £8.00",
				"Press enter to return to the previous menu."
				])
                .ThenInput("\n")
                .CheckOutputContains([
				"View Cafe Report",
				"1. Exit Menu",
				"2. Table for Amber Autumn (amber.autumn@example.com) and 2 guests : £8.00",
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
        // In this test using the default shop bronze member hires a table for 3, orders refreshments, then checks summary report and cafe sales report
        public void Test02_UsingDefaultShopBronzeMemberHiresATableFor3People()
        {
            new TestHelper("In this test using the default shop bronze member hires a table for 3, orders refreshments, then checks summary report and cafe sales report")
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
                .ThenInput("6\n")
                .CheckOutputContains([
				"Cafe Table Management",
				"1. Exit Menu",
				"2. Allocate Game Copy to Cafe",
				"3. Hire Table : [2 seats][2 seats][4 seats][6 seats]",
				"4. Manage Open Tab",
				"Please enter a number between 1 and 4 inclusive."
				])
                .ThenInput("3\n")
                .CheckOutputContains(["Please enter member email address."])
                .ThenInput("amber.autumn@example.com\n")
                .CheckOutputContains([
				"Found member Amber Autumn",
				"How many players are there in your group?"
				])
                .ThenInput("3\n")
                .CheckOutputContains([
				"Select Game",
				"1. Exit Menu",
				"2. Catan (45 minutes for 3 players)",
				"3. Monopoly (60 minutes for 3 players)",
				"4. Scrabble (45 minutes for 3 players)",
				"5. Sushi Go! (12 minutes for 3 players)",
				"Please enter a number between 1 and 5 inclusive."
				])
                .ThenInput("5\n")
                .CheckOutputContains([
				"Cafe Table Management",
				"1. Exit Menu",
				"2. Allocate Game Copy to Cafe",
				"3. Hire Table : [2 seats][2 seats][6 seats]",
				"4. Manage Open Tab",
				"Please enter a number between 1 and 4 inclusive."
				])
                .ThenInput("4\n")
                .CheckOutputContains([
				"Manage Open Tab",
				"1. Exit Menu",
				"2. Amber Autumn (amber.autumn@example.com)",
				"Please enter a number between 1 and 2 inclusive."
				])
                .ThenInput("2\n")
                .CheckOutputContains([
				"Amber Autumn (amber.autumn@example.com)",
				"Table for Amber Autumn (amber.autumn@example.com) and 3 guests : £7.50",
				"Table Hire for 3: £7.50",
				"Total: £7.50",
				"1. Exit Menu",
				"2. Coffee : £1.50",
				"3. Tea : £1.00",
				"4. Muffin : £2.50",
				"5. Chocolate Bar : £1.20",
				"6. Close tab for Amber Autumn (amber.autumn@example.com).",
				"Please enter a number between 1 and 6 inclusive."
				])
                .ThenInput("3\n")
                .CheckOutputContains([
				"Amber Autumn (amber.autumn@example.com)",
				"Table for Amber Autumn (amber.autumn@example.com) and 3 guests : £8.50",
				"Table Hire for 3: £7.50",
				"Tea: £1.00",
				"Total: £8.50",
				"1. Exit Menu",
				"2. Coffee : £1.50",
				"3. Tea : £1.00",
				"4. Muffin : £2.50",
				"5. Chocolate Bar : £1.20",
				"6. Close tab for Amber Autumn (amber.autumn@example.com).",
				"Please enter a number between 1 and 6 inclusive."
				])
                .ThenInput("4\n")
                .CheckOutputContains([
				"Amber Autumn (amber.autumn@example.com)",
				"Table for Amber Autumn (amber.autumn@example.com) and 3 guests : £11.00",
				"Table Hire for 3: £7.50",
				"Tea: £1.00",
				"Muffin: £2.50",
				"Total: £11.00",
				"1. Exit Menu",
				"2. Coffee : £1.50",
				"3. Tea : £1.00",
				"4. Muffin : £2.50",
				"5. Chocolate Bar : £1.20",
				"6. Close tab for Amber Autumn (amber.autumn@example.com).",
				"Please enter a number between 1 and 6 inclusive."
				])
                .ThenInput("6\n")
                .CheckOutputContains([
				"Manage Open Tab",
				"1. Exit Menu",
				"Please enter a number between 1 and 1 inclusive."
				])
                .ThenInput("1\n")
                .CheckOutputContains([
				"Cafe Table Management",
				"1. Exit Menu",
				"2. Allocate Game Copy to Cafe",
				"3. Hire Table : [2 seats][2 seats][4 seats][6 seats]",
				"4. Manage Open Tab",
				"Please enter a number between 1 and 4 inclusive."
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
				"Total Value of Cafe Sales: £86.00",
				"Total Profit: -£765.00",
				"Total Current Stock Cost: £630.00",
				"Total Stock Value: £618.00",
				"Total Potential Revenue: £704.00",
				"Total Potential Profit: -£147.00",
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
                .ThenInput("5\n")
                .CheckOutputContains([
				"View Cafe Report",
				"1. Exit Menu",
				"2. Table for Amber Autumn (amber.autumn@example.com) and 3 guests : £11.00",
				"Please enter a number between 1 and 2 inclusive."
				])
                .ThenInput("2\n")
                .CheckOutputContains([
				"Table for Amber Autumn (amber.autumn@example.com) and 3 guests : £11.00",
				"Table Hire for 3: £7.50",
				"Tea: £1.00",
				"Muffin: £2.50",
				"Total: £11.00",
				"Press enter to return to the previous menu."
				])
                .ThenInput("\n")
                .CheckOutputContains([
				"View Cafe Report",
				"1. Exit Menu",
				"2. Table for Amber Autumn (amber.autumn@example.com) and 3 guests : £11.00",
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
        // In this test using the default shop bronze member hires a table for 5 players, orders refreshment then check summary report and cafe sales report
        public void Test03_UsingDefaultShopBronzeMemberCanHireATableFor5Players()
        {
            new TestHelper("In this test using the default shop bronze member hires a table for 5 players, orders refreshment then check summary report and cafe sales report")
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
                .ThenInput("6\n")
                .CheckOutputContains([
				"Cafe Table Management",
				"1. Exit Menu",
				"2. Allocate Game Copy to Cafe",
				"3. Hire Table : [2 seats][2 seats][4 seats][6 seats]",
				"4. Manage Open Tab",
				"Please enter a number between 1 and 4 inclusive."
				])
                .ThenInput("3\n")
                .CheckOutputContains(["Please enter member email address."])
                .ThenInput("amber.autumn@example.com\n")
                .CheckOutputContains([
				"Found member Amber Autumn",
				"How many players are there in your group?"
				])
                .ThenInput("5\n")
                .CheckOutputContains([
				"Select Game",
				"1. Exit Menu",
				"2. Monopoly (100 minutes for 5 players)",
				"3. Sushi Go! (20 minutes for 5 players)",
				"Please enter a number between 1 and 3 inclusive."
				])
                .ThenInput("3\n")
                .CheckOutputContains([
				"Cafe Table Management",
				"1. Exit Menu",
				"2. Allocate Game Copy to Cafe",
				"3. Hire Table : [2 seats][2 seats][4 seats]",
				"4. Manage Open Tab",
				"Please enter a number between 1 and 4 inclusive."
				])
                .ThenInput("4\n")
                .CheckOutputContains([
				"Manage Open Tab",
				"1. Exit Menu",
				"2. Amber Autumn (amber.autumn@example.com)",
				"Please enter a number between 1 and 2 inclusive."
				])
                .ThenInput("2\n")
                .CheckOutputContains([
				"Amber Autumn (amber.autumn@example.com)",
				"Table for Amber Autumn (amber.autumn@example.com) and 5 guests : £12.50",
				"Table Hire for 5: £12.50",
				"Total: £12.50",
				"1. Exit Menu",
				"2. Coffee : £1.50",
				"3. Tea : £1.00",
				"4. Muffin : £2.50",
				"5. Chocolate Bar : £1.20",
				"6. Close tab for Amber Autumn (amber.autumn@example.com).",
				"Please enter a number between 1 and 6 inclusive."
				])
                .ThenInput("4\n")
                .CheckOutputContains([
				"Amber Autumn (amber.autumn@example.com)",
				"Table for Amber Autumn (amber.autumn@example.com) and 5 guests : £15.00",
				"Table Hire for 5: £12.50",
				"Muffin: £2.50",
				"Total: £15.00",
				"1. Exit Menu",
				"2. Coffee : £1.50",
				"3. Tea : £1.00",
				"4. Muffin : £2.50",
				"5. Chocolate Bar : £1.20",
				"6. Close tab for Amber Autumn (amber.autumn@example.com).",
				"Please enter a number between 1 and 6 inclusive."
				])
                .ThenInput("6\n")
                .CheckOutputContains([
				"Manage Open Tab",
				"1. Exit Menu",
				"Please enter a number between 1 and 1 inclusive."
				])
                .ThenInput("1\n")
                .CheckOutputContains([
				"Cafe Table Management",
				"1. Exit Menu",
				"2. Allocate Game Copy to Cafe",
				"3. Hire Table : [2 seats][2 seats][4 seats][6 seats]",
				"4. Manage Open Tab",
				"Please enter a number between 1 and 4 inclusive."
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
				"Total Value of Cafe Sales: £90.00",
				"Total Profit: -£761.00",
				"Total Current Stock Cost: £630.00",
				"Total Stock Value: £618.00",
				"Total Potential Revenue: £708.00",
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
                .ThenInput("5\n")
                .CheckOutputContains([
				"View Cafe Report",
				"1. Exit Menu",
				"2. Table for Amber Autumn (amber.autumn@example.com) and 5 guests : £15.00",
				"Please enter a number between 1 and 2 inclusive."
				])
                .ThenInput("2\n")
                .CheckOutputContains([
				"Table for Amber Autumn (amber.autumn@example.com) and 5 guests : £15.00",
				"Table Hire for 5: £12.50",
				"Muffin: £2.50",
				"Total: £15.00",
				"Press enter to return to the previous menu."
				])
                .ThenInput("\n")
                .CheckOutputContains([
				"View Cafe Report",
				"1. Exit Menu",
				"2. Table for Amber Autumn (amber.autumn@example.com) and 5 guests : £15.00",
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
        // In this test using the default shop bronze member hires room 6 times to ensure 6th visit is free
        public void Test04_UsingDefaultShopBronzeMemberHiresTable6TimesToEnsure6thVisitIsFree()
        {
            new TestHelper("In this test using the default shop bronze member hires room 6 times to ensure 6th visit is free")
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
                .ThenInput("6\n")
                .CheckOutputContains([
				"Cafe Table Management",
				"1. Exit Menu",
				"2. Allocate Game Copy to Cafe",
				"3. Hire Table : [2 seats][2 seats][4 seats][6 seats]",
				"4. Manage Open Tab",
				"Please enter a number between 1 and 4 inclusive."
				])
                .ThenInput("3\n")
                .CheckOutputContains(["Please enter member email address."])
                .ThenInput("amber.autumn@example.com\n")
                .CheckOutputContains([
				"Found member Amber Autumn",
				"How many players are there in your group?"
				])
                .ThenInput("2\n")
                .CheckOutputContains([
				"Select Game",
				"1. Exit Menu",
				"2. Chess (40 minutes for 2 players)",
				"3. Monopoly (40 minutes for 2 players)",
				"4. Scrabble (30 minutes for 2 players)",
				"5. Sushi Go! (8 minutes for 2 players)",
				"Please enter a number between 1 and 5 inclusive."
				])
                .ThenInput("2\n")
                .CheckOutputContains([
				"Cafe Table Management",
				"1. Exit Menu",
				"2. Allocate Game Copy to Cafe",
				"3. Hire Table : [2 seats][4 seats][6 seats]",
				"4. Manage Open Tab",
				"Please enter a number between 1 and 4 inclusive."
				])
                .ThenInput("4\n")
                .CheckOutputContains([
				"Manage Open Tab",
				"1. Exit Menu",
				"2. Amber Autumn (amber.autumn@example.com)",
				"Please enter a number between 1 and 2 inclusive."
				])
                .ThenInput("2\n")
                .CheckOutputContains([
				"Amber Autumn (amber.autumn@example.com)",
				"Table for Amber Autumn (amber.autumn@example.com) and 2 guests : £5.00",
				"Table Hire for 2: £5.00",
				"Total: £5.00",
				"1. Exit Menu",
				"2. Coffee : £1.50",
				"3. Tea : £1.00",
				"4. Muffin : £2.50",
				"5. Chocolate Bar : £1.20",
				"6. Close tab for Amber Autumn (amber.autumn@example.com).",
				"Please enter a number between 1 and 6 inclusive."
				])
                .ThenInput("6\n")
                .CheckOutputContains([
				"Manage Open Tab",
				"1. Exit Menu",
				"Please enter a number between 1 and 1 inclusive."
				])
                .ThenInput("1\n")
                .CheckOutputContains([
				"Cafe Table Management",
				"1. Exit Menu",
				"2. Allocate Game Copy to Cafe",
				"3. Hire Table : [2 seats][2 seats][4 seats][6 seats]",
				"4. Manage Open Tab",
				"Please enter a number between 1 and 4 inclusive."
				])
                .ThenInput("3\n")
                .CheckOutputContains(["Please enter member email address."])
                .ThenInput("amber.autumn@example.com\n")
                .CheckOutputContains([
				"Found member Amber Autumn",
				"How many players are there in your group?"
				])
                .ThenInput("4\n")
                .CheckOutputContains([
				"Select Game",
				"1. Exit Menu",
				"2. Catan (60 minutes for 4 players)",
				"3. Monopoly (80 minutes for 4 players)",
				"4. Scrabble (60 minutes for 4 players)",
				"5. Sushi Go! (16 minutes for 4 players)",
				"Please enter a number between 1 and 5 inclusive."
				])
                .ThenInput("4\n")
                .CheckOutputContains([
				"Cafe Table Management",
				"1. Exit Menu",
				"2. Allocate Game Copy to Cafe",
				"3. Hire Table : [2 seats][2 seats][6 seats]",
				"4. Manage Open Tab",
				"Please enter a number between 1 and 4 inclusive."
				])
                .ThenInput("4\n")
                .CheckOutputContains([
				"Manage Open Tab",
				"1. Exit Menu",
				"2. Amber Autumn (amber.autumn@example.com)",
				"Please enter a number between 1 and 2 inclusive."
				])
                .ThenInput("2\n")
                .CheckOutputContains([
				"Amber Autumn (amber.autumn@example.com)",
				"Table for Amber Autumn (amber.autumn@example.com) and 4 guests : £10.00",
				"Table Hire for 4: £10.00",
				"Total: £10.00",
				"1. Exit Menu",
				"2. Coffee : £1.50",
				"3. Tea : £1.00",
				"4. Muffin : £2.50",
				"5. Chocolate Bar : £1.20",
				"6. Close tab for Amber Autumn (amber.autumn@example.com).",
				"Please enter a number between 1 and 6 inclusive."
				])
                .ThenInput("6\n")
                .CheckOutputContains([
				"Manage Open Tab",
				"1. Exit Menu",
				"Please enter a number between 1 and 1 inclusive."
				])
                .ThenInput("1\n")
                .CheckOutputContains([
				"Cafe Table Management",
				"1. Exit Menu",
				"2. Allocate Game Copy to Cafe",
				"3. Hire Table : [2 seats][2 seats][4 seats][6 seats]",
				"4. Manage Open Tab",
				"Please enter a number between 1 and 4 inclusive."
				])
                .ThenInput("3\n")
                .CheckOutputContains(["Please enter member email address."])
                .ThenInput("amber.autumn@example.com\n")
                .CheckOutputContains([
				"Found member Amber Autumn",
				"How many players are there in your group?"
				])
                .ThenInput("6\n")
                .CheckOutputContains([
				"Select Game",
				"1. Exit Menu",
				"2. Monopoly (120 minutes for 6 players)",
				"Please enter a number between 1 and 2 inclusive."
				])
                .ThenInput("2\n")
                .CheckOutputContains([
				"Cafe Table Management",
				"1. Exit Menu",
				"2. Allocate Game Copy to Cafe",
				"3. Hire Table : [2 seats][2 seats][4 seats]",
				"4. Manage Open Tab",
				"Please enter a number between 1 and 4 inclusive."
				])
                .ThenInput("4\n")
                .CheckOutputContains([
				"Manage Open Tab",
				"1. Exit Menu",
				"2. Amber Autumn (amber.autumn@example.com)",
				"Please enter a number between 1 and 2 inclusive."
				])
                .ThenInput("2\n")
                .CheckOutputContains([
				"Amber Autumn (amber.autumn@example.com)",
				"Table for Amber Autumn (amber.autumn@example.com) and 6 guests : £15.00",
				"Table Hire for 6: £15.00",
				"Total: £15.00",
				"1. Exit Menu",
				"2. Coffee : £1.50",
				"3. Tea : £1.00",
				"4. Muffin : £2.50",
				"5. Chocolate Bar : £1.20",
				"6. Close tab for Amber Autumn (amber.autumn@example.com).",
				"Please enter a number between 1 and 6 inclusive."
				])
                .ThenInput("6\n")
                .CheckOutputContains([
				"Manage Open Tab",
				"1. Exit Menu",
				"Please enter a number between 1 and 1 inclusive."
				])
                .ThenInput("1\n")
                .CheckOutputContains([
				"Cafe Table Management",
				"1. Exit Menu",
				"2. Allocate Game Copy to Cafe",
				"3. Hire Table : [2 seats][2 seats][4 seats][6 seats]",
				"4. Manage Open Tab",
				"Please enter a number between 1 and 4 inclusive."
				])
                .ThenInput("3\n")
                .CheckOutputContains(["Please enter member email address."])
                .ThenInput("amber.autumn@example.com\n")
                .CheckOutputContains([
				"Found member Amber Autumn",
				"How many players are there in your group?"
				])
                .ThenInput("3\n")
                .CheckOutputContains([
				"Select Game",
				"1. Exit Menu",
				"2. Catan (45 minutes for 3 players)",
				"3. Monopoly (60 minutes for 3 players)",
				"4. Scrabble (45 minutes for 3 players)",
				"5. Sushi Go! (12 minutes for 3 players)",
				"Please enter a number between 1 and 5 inclusive."
				])
                .ThenInput("2\n")
                .CheckOutputContains([
				"Cafe Table Management",
				"1. Exit Menu",
				"2. Allocate Game Copy to Cafe",
				"3. Hire Table : [2 seats][2 seats][6 seats]",
				"4. Manage Open Tab",
				"Please enter a number between 1 and 4 inclusive."
				])
                .ThenInput("4\n")
                .CheckOutputContains([
				"Manage Open Tab",
				"1. Exit Menu",
				"2. Amber Autumn (amber.autumn@example.com)",
				"Please enter a number between 1 and 2 inclusive."
				])
                .ThenInput("2\n")
                .CheckOutputContains([
				"Amber Autumn (amber.autumn@example.com)",
				"Table for Amber Autumn (amber.autumn@example.com) and 3 guests : £7.50",
				"Table Hire for 3: £7.50",
				"Total: £7.50",
				"1. Exit Menu",
				"2. Coffee : £1.50",
				"3. Tea : £1.00",
				"4. Muffin : £2.50",
				"5. Chocolate Bar : £1.20",
				"6. Close tab for Amber Autumn (amber.autumn@example.com).",
				"Please enter a number between 1 and 6 inclusive."
				])
                .ThenInput("6\n")
                .CheckOutputContains([
				"Manage Open Tab",
				"1. Exit Menu",
				"Please enter a number between 1 and 1 inclusive."
				])
                .ThenInput("1\n")
                .CheckOutputContains([
				"Cafe Table Management",
				"1. Exit Menu",
				"2. Allocate Game Copy to Cafe",
				"3. Hire Table : [2 seats][2 seats][4 seats][6 seats]",
				"4. Manage Open Tab",
				"Please enter a number between 1 and 4 inclusive."
				])
                .ThenInput("3\n")
                .CheckOutputContains(["Please enter member email address."])
                .ThenInput("amber.autumn@example.com\n")
                .CheckOutputContains([
				"Found member Amber Autumn",
				"How many players are there in your group?"
				])
                .ThenInput("4\n")
                .CheckOutputContains([
				"Select Game",
				"1. Exit Menu",
				"2. Catan (60 minutes for 4 players)",
				"3. Monopoly (80 minutes for 4 players)",
				"4. Scrabble (60 minutes for 4 players)",
				"5. Sushi Go! (16 minutes for 4 players)",
				"Please enter a number between 1 and 5 inclusive."
				])
                .ThenInput("4\n")
                .CheckOutputContains([
				"Cafe Table Management",
				"1. Exit Menu",
				"2. Allocate Game Copy to Cafe",
				"3. Hire Table : [2 seats][2 seats][6 seats]",
				"4. Manage Open Tab",
				"Please enter a number between 1 and 4 inclusive."
				])
                .ThenInput("4\n")
                .CheckOutputContains([
				"Manage Open Tab",
				"1. Exit Menu",
				"2. Amber Autumn (amber.autumn@example.com)",
				"Please enter a number between 1 and 2 inclusive."
				])
                .ThenInput("2\n")
                .CheckOutputContains([
				"Amber Autumn (amber.autumn@example.com)",
				"Table for Amber Autumn (amber.autumn@example.com) and 4 guests : £10.00",
				"Table Hire for 4: £10.00",
				"Total: £10.00",
				"1. Exit Menu",
				"2. Coffee : £1.50",
				"3. Tea : £1.00",
				"4. Muffin : £2.50",
				"5. Chocolate Bar : £1.20",
				"6. Close tab for Amber Autumn (amber.autumn@example.com).",
				"Please enter a number between 1 and 6 inclusive."
				])
                .ThenInput("6\n")
                .CheckOutputContains([
				"Manage Open Tab",
				"1. Exit Menu",
				"Please enter a number between 1 and 1 inclusive."
				])
                .ThenInput("1\n")
                .CheckOutputContains([
				"Cafe Table Management",
				"1. Exit Menu",
				"2. Allocate Game Copy to Cafe",
				"3. Hire Table : [2 seats][2 seats][4 seats][6 seats]",
				"4. Manage Open Tab",
				"Please enter a number between 1 and 4 inclusive."
				])
                .ThenInput("3\n")
                .CheckOutputContains(["Please enter member email address."])
                .ThenInput("amber.autumn@example.com\n")
                .CheckOutputContains([
				"Found member Amber Autumn",
				"How many players are there in your group?"
				])
                .ThenInput("2\n")
                .CheckOutputContains([
				"Select Game",
				"1. Exit Menu",
				"2. Chess (40 minutes for 2 players)",
				"3. Monopoly (40 minutes for 2 players)",
				"4. Scrabble (30 minutes for 2 players)",
				"5. Sushi Go! (8 minutes for 2 players)",
				"Please enter a number between 1 and 5 inclusive."
				])
                .ThenInput("2\n")
                .CheckOutputContains([
				"Cafe Table Management",
				"1. Exit Menu",
				"2. Allocate Game Copy to Cafe",
				"3. Hire Table : [2 seats][4 seats][6 seats]",
				"4. Manage Open Tab",
				"Please enter a number between 1 and 4 inclusive."
				])
                .ThenInput("4\n")
                .CheckOutputContains([
				"Manage Open Tab",
				"1. Exit Menu",
				"2. Amber Autumn (amber.autumn@example.com)",
				"Please enter a number between 1 and 2 inclusive."
				])
                .ThenInput("2\n")
                .CheckOutputContains([
				"Amber Autumn (amber.autumn@example.com)",
				"Table for Amber Autumn (amber.autumn@example.com) and 2 guests : £0.00",
				"Free Table Hire (Loyalty Reward): £0.00",
				"Total: £0.00",
				"1. Exit Menu",
				"2. Coffee : £1.50",
				"3. Tea : £1.00",
				"4. Muffin : £2.50",
				"5. Chocolate Bar : £1.20",
				"6. Close tab for Amber Autumn (amber.autumn@example.com).",
				"Please enter a number between 1 and 6 inclusive."
				])
                .ThenInput("6\n")
                .CheckOutputContains([
				"Manage Open Tab",
				"1. Exit Menu",
				"Please enter a number between 1 and 1 inclusive."
				])
                .ThenInput("1\n")
                .CheckOutputContains([
				"Cafe Table Management",
				"1. Exit Menu",
				"2. Allocate Game Copy to Cafe",
				"3. Hire Table : [2 seats][2 seats][4 seats][6 seats]",
				"4. Manage Open Tab",
				"Please enter a number between 1 and 4 inclusive."
				])
                .ThenInput("3\n")
                .CheckOutputContains(["Please enter member email address."])
                .ThenInput("amber.autumn@example.com\n")
                .CheckOutputContains([
				"Found member Amber Autumn",
				"How many players are there in your group?"
				])
                .ThenInput("2\n")
                .CheckOutputContains([
				"Select Game",
				"1. Exit Menu",
				"2. Chess (40 minutes for 2 players)",
				"3. Monopoly (40 minutes for 2 players)",
				"4. Scrabble (30 minutes for 2 players)",
				"5. Sushi Go! (8 minutes for 2 players)",
				"Please enter a number between 1 and 5 inclusive."
				])
                .ThenInput("2\n")
                .CheckOutputContains([
				"Cafe Table Management",
				"1. Exit Menu",
				"2. Allocate Game Copy to Cafe",
				"3. Hire Table : [2 seats][4 seats][6 seats]",
				"4. Manage Open Tab",
				"Please enter a number between 1 and 4 inclusive."
				])
                .ThenInput("4\n")
                .CheckOutputContains([
				"Manage Open Tab",
				"1. Exit Menu",
				"2. Amber Autumn (amber.autumn@example.com)",
				"Please enter a number between 1 and 2 inclusive."
				])
                .ThenInput("2\n")
                .CheckOutputContains([
				"Amber Autumn (amber.autumn@example.com)",
				"Table for Amber Autumn (amber.autumn@example.com) and 2 guests : £5.00",
				"Table Hire for 2: £5.00",
				"Total: £5.00",
				"1. Exit Menu",
				"2. Coffee : £1.50",
				"3. Tea : £1.00",
				"4. Muffin : £2.50",
				"5. Chocolate Bar : £1.20",
				"6. Close tab for Amber Autumn (amber.autumn@example.com).",
				"Please enter a number between 1 and 6 inclusive."
				])
                .ThenInput("6\n")
                .CheckOutputContains([
				"Manage Open Tab",
				"1. Exit Menu",
				"Please enter a number between 1 and 1 inclusive."
				])
                .ThenInput("1\n")
                .CheckOutputContains([
				"Cafe Table Management",
				"1. Exit Menu",
				"2. Allocate Game Copy to Cafe",
				"3. Hire Table : [2 seats][2 seats][4 seats][6 seats]",
				"4. Manage Open Tab",
				"Please enter a number between 1 and 4 inclusive."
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
        // In this test silver member hires table from default shop to check discount applied
        public void Test05_UsingDefaultShopSilverMemberHiresTableToCheckDiscountApplied()
        {
            new TestHelper("In this test silver member hires table from default shop to check discount applied")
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
                .ThenInput("6\n")
                .CheckOutputContains([
				"Cafe Table Management",
				"1. Exit Menu",
				"2. Allocate Game Copy to Cafe",
				"3. Hire Table : [2 seats][2 seats][4 seats][6 seats]",
				"4. Manage Open Tab",
				"Please enter a number between 1 and 4 inclusive."
				])
                .ThenInput("3\n")
                .CheckOutputContains(["Please enter member email address."])
                .ThenInput("sterling.grey@example.com\n")
                .CheckOutputContains([
				"Found member Sterling Grey",
				"How many players are there in your group?"
				])
                .ThenInput("3\n")
                .CheckOutputContains([
				"Select Game",
				"1. Exit Menu",
				"2. Catan (45 minutes for 3 players)",
				"3. Monopoly (60 minutes for 3 players)",
				"4. Scrabble (45 minutes for 3 players)",
				"5. Sushi Go! (12 minutes for 3 players)",
				"Please enter a number between 1 and 5 inclusive."
				])
                .ThenInput("4\n")
                .CheckOutputContains([
				"Cafe Table Management",
				"1. Exit Menu",
				"2. Allocate Game Copy to Cafe",
				"3. Hire Table : [2 seats][2 seats][6 seats]",
				"4. Manage Open Tab",
				"Please enter a number between 1 and 4 inclusive."
				])
                .ThenInput("4\n")
                .CheckOutputContains([
				"Manage Open Tab",
				"1. Exit Menu",
				"2. Sterling Grey (sterling.grey@example.com)",
				"Please enter a number between 1 and 2 inclusive."
				])
                .ThenInput("2\n")
                .CheckOutputContains([
				"Sterling Grey (sterling.grey@example.com)",
				"Table for Sterling Grey (sterling.grey@example.com) and 3 guests : £6.00",
				"Table Hire for 3: £7.50",
				"Silver member - 20% discount applied to total",
				"Total: £6.00",
				"1. Exit Menu",
				"2. Coffee : £1.50",
				"3. Tea : £1.00",
				"4. Muffin : £2.50",
				"5. Chocolate Bar : £1.20",
				"6. Close tab for Sterling Grey (sterling.grey@example.com).",
				"Please enter a number between 1 and 6 inclusive."
				])
                .ThenInput("6\n")
                .CheckOutputContains([
				"Manage Open Tab",
				"1. Exit Menu",
				"Please enter a number between 1 and 1 inclusive."
				])
                .ThenInput("1\n")
                .CheckOutputContains([
				"Cafe Table Management",
				"1. Exit Menu",
				"2. Allocate Game Copy to Cafe",
				"3. Hire Table : [2 seats][2 seats][4 seats][6 seats]",
				"4. Manage Open Tab",
				"Please enter a number between 1 and 4 inclusive."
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
                .ThenInput("5\n")
                .CheckOutputContains([
				"View Cafe Report",
				"1. Exit Menu",
				"2. Table for Sterling Grey (sterling.grey@example.com) and 3 guests : £6.00",
				"Please enter a number between 1 and 2 inclusive."
				])
                .ThenInput("2\n")
                .CheckOutputContains([
				"Table for Sterling Grey (sterling.grey@example.com) and 3 guests : £6.00",
				"Table Hire for 3: £7.50",
				"Silver member - 20% discount applied to total",
				"Total: £6.00",
				"Press enter to return to the previous menu."
				])
                .ThenInput("\n")
                .CheckOutputContains([
				"View Cafe Report",
				"1. Exit Menu",
				"2. Table for Sterling Grey (sterling.grey@example.com) and 3 guests : £6.00",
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
        // In this test gold member hires table from default shop to check discount
        public void Test06_UsingDefaultShopGoldMemberHiresTableToCheckDiscount()
        {
            new TestHelper("In this test gold member hires table from default shop to check discount")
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
                .ThenInput("6\n")
                .CheckOutputContains([
				"Cafe Table Management",
				"1. Exit Menu",
				"2. Allocate Game Copy to Cafe",
				"3. Hire Table : [2 seats][2 seats][4 seats][6 seats]",
				"4. Manage Open Tab",
				"Please enter a number between 1 and 4 inclusive."
				])
                .ThenInput("3\n")
                .CheckOutputContains(["Please enter member email address."])
                .ThenInput("sol.bright@example.com\n")
                .CheckOutputContains([
				"Found member Sol Bright",
				"How many players are there in your group?"
				])
                .ThenInput("5\n")
                .CheckOutputContains([
				"Select Game",
				"1. Exit Menu",
				"2. Monopoly (100 minutes for 5 players)",
				"3. Sushi Go! (20 minutes for 5 players)",
				"Please enter a number between 1 and 3 inclusive."
				])
                .ThenInput("3\n")
                .CheckOutputContains([
				"Cafe Table Management",
				"1. Exit Menu",
				"2. Allocate Game Copy to Cafe",
				"3. Hire Table : [2 seats][2 seats][4 seats]",
				"4. Manage Open Tab",
				"Please enter a number between 1 and 4 inclusive."
				])
                .ThenInput("4\n")
                .CheckOutputContains([
				"Manage Open Tab",
				"1. Exit Menu",
				"2. Sol Bright (sol.bright@example.com)",
				"Please enter a number between 1 and 2 inclusive."
				])
                .ThenInput("2\n")
                .CheckOutputContains([
				"Sol Bright (sol.bright@example.com)",
				"Table for Sol Bright (sol.bright@example.com) and 5 guests : £6.25",
				"Table Hire for 5: £12.50",
				"Gold member - 50% discount applied to total",
				"Total: £6.25",
				"1. Exit Menu",
				"2. Coffee : £1.50",
				"3. Tea : £1.00",
				"4. Muffin : £2.50",
				"5. Chocolate Bar : £1.20",
				"6. Close tab for Sol Bright (sol.bright@example.com).",
				"Please enter a number between 1 and 6 inclusive."
				])
                .ThenInput("6\n")
                .CheckOutputContains([
				"Manage Open Tab",
				"1. Exit Menu",
				"Please enter a number between 1 and 1 inclusive."
				])
                .ThenInput("1\n")
                .CheckOutputContains([
				"Cafe Table Management",
				"1. Exit Menu",
				"2. Allocate Game Copy to Cafe",
				"3. Hire Table : [2 seats][2 seats][4 seats][6 seats]",
				"4. Manage Open Tab",
				"Please enter a number between 1 and 4 inclusive."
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
                .ThenInput("5\n")
                .CheckOutputContains([
				"View Cafe Report",
				"1. Exit Menu",
				"2. Table for Sol Bright (sol.bright@example.com) and 5 guests : £6.25",
				"Please enter a number between 1 and 2 inclusive."
				])
                .ThenInput("2\n")
                .CheckOutputContains([
				"Table for Sol Bright (sol.bright@example.com) and 5 guests : £6.25",
				"Table Hire for 5: £12.50",
				"Gold member - 50% discount applied to total",
				"Total: £6.25",
				"Press enter to return to the previous menu."
				])
                .ThenInput("\n")
                .CheckOutputContains([
				"View Cafe Report",
				"1. Exit Menu",
				"2. Table for Sol Bright (sol.bright@example.com) and 5 guests : £6.25",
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
        // In this test gold member hires table and orders refreshments to ensure appropriate discount is applied
        public void Test07_UsingDefaultShopGoldMemberHiresTableAndOrdersRefreshmentsToEnsureDiscountApplied()
        {
            new TestHelper("In this test gold member hires table and orders refreshments to ensure appropriate discount is applied")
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
                .ThenInput("6\n")
                .CheckOutputContains([
				"Cafe Table Management",
				"1. Exit Menu",
				"2. Allocate Game Copy to Cafe",
				"3. Hire Table : [2 seats][2 seats][4 seats][6 seats]",
				"4. Manage Open Tab",
				"Please enter a number between 1 and 4 inclusive."
				])
                .ThenInput("3\n")
                .CheckOutputContains(["Please enter member email address."])
                .ThenInput("sol.bright@example.com\n")
                .CheckOutputContains([
				"Found member Sol Bright",
				"How many players are there in your group?"
				])
                .ThenInput("3\n")
                .CheckOutputContains([
				"Select Game",
				"1. Exit Menu",
				"2. Catan (45 minutes for 3 players)",
				"3. Monopoly (60 minutes for 3 players)",
				"4. Scrabble (45 minutes for 3 players)",
				"5. Sushi Go! (12 minutes for 3 players)",
				"Please enter a number between 1 and 5 inclusive."
				])
                .ThenInput("2\n")
                .CheckOutputContains([
				"Cafe Table Management",
				"1. Exit Menu",
				"2. Allocate Game Copy to Cafe",
				"3. Hire Table : [2 seats][2 seats][6 seats]",
				"4. Manage Open Tab",
				"Please enter a number between 1 and 4 inclusive."
				])
                .ThenInput("4\n")
                .CheckOutputContains([
				"Manage Open Tab",
				"1. Exit Menu",
				"2. Sol Bright (sol.bright@example.com)",
				"Please enter a number between 1 and 2 inclusive."
				])
                .ThenInput("2\n")
                .CheckOutputContains([
				"Sol Bright (sol.bright@example.com)",
				"Table for Sol Bright (sol.bright@example.com) and 3 guests : £3.75",
				"Table Hire for 3: £7.50",
				"Gold member - 50% discount applied to total",
				"Total: £3.75",
				"1. Exit Menu",
				"2. Coffee : £1.50",
				"3. Tea : £1.00",
				"4. Muffin : £2.50",
				"5. Chocolate Bar : £1.20",
				"6. Close tab for Sol Bright (sol.bright@example.com).",
				"Please enter a number between 1 and 6 inclusive."
				])
                .ThenInput("2\n")
                .CheckOutputContains([
				"Sol Bright (sol.bright@example.com)",
				"Table for Sol Bright (sol.bright@example.com) and 3 guests : £4.50",
				"Table Hire for 3: £7.50",
				"Coffee: £1.50",
				"Gold member - 50% discount applied to total",
				"Total: £4.50",
				"1. Exit Menu",
				"2. Coffee : £1.50",
				"3. Tea : £1.00",
				"4. Muffin : £2.50",
				"5. Chocolate Bar : £1.20",
				"6. Close tab for Sol Bright (sol.bright@example.com).",
				"Please enter a number between 1 and 6 inclusive."
				])
                .ThenInput("5\n")
                .CheckOutputContains([
				"Sol Bright (sol.bright@example.com)",
				"Table for Sol Bright (sol.bright@example.com) and 3 guests : £5.10",
				"Table Hire for 3: £7.50",
				"Coffee: £1.50",
				"Chocolate Bar: £1.20",
				"Gold member - 50% discount applied to total",
				"Total: £5.10",
				"1. Exit Menu",
				"2. Coffee : £1.50",
				"3. Tea : £1.00",
				"4. Muffin : £2.50",
				"5. Chocolate Bar : £1.20",
				"6. Close tab for Sol Bright (sol.bright@example.com).",
				"Please enter a number between 1 and 6 inclusive."
				])
                .ThenInput("6\n")
                .CheckOutputContains([
				"Manage Open Tab",
				"1. Exit Menu",
				"Please enter a number between 1 and 1 inclusive."
				])
                .ThenInput("1\n")
                .CheckOutputContains([
				"Cafe Table Management",
				"1. Exit Menu",
				"2. Allocate Game Copy to Cafe",
				"3. Hire Table : [2 seats][2 seats][4 seats][6 seats]",
				"4. Manage Open Tab",
				"Please enter a number between 1 and 4 inclusive."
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
                .ThenInput("5\n")
                .CheckOutputContains([
				"View Cafe Report",
				"1. Exit Menu",
				"2. Table for Sol Bright (sol.bright@example.com) and 3 guests : £5.10",
				"Please enter a number between 1 and 2 inclusive."
				])
                .ThenInput("2\n")
                .CheckOutputContains([
				"Table for Sol Bright (sol.bright@example.com) and 3 guests : £5.10",
				"Table Hire for 3: £7.50",
				"Coffee: £1.50",
				"Chocolate Bar: £1.20",
				"Gold member - 50% discount applied to total",
				"Total: £5.10",
				"Press enter to return to the previous menu."
				])
                .ThenInput("\n")
                .CheckOutputContains([
				"View Cafe Report",
				"1. Exit Menu",
				"2. Table for Sol Bright (sol.bright@example.com) and 3 guests : £5.10",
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
        // In this test using the default shop gold and silver members hire a table at the same time, ordering refreshements at both
        public void Test08_UsingDefaultShopGoldAndSilverMembersHireTablesAtTheSameTime()
        {
            new TestHelper("In this test using the default shop gold and silver members hire a table at the same time, ordering refreshements at both")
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
                .ThenInput("6\n")
                .CheckOutputContains([
				"Cafe Table Management",
				"1. Exit Menu",
				"2. Allocate Game Copy to Cafe",
				"3. Hire Table : [2 seats][2 seats][4 seats][6 seats]",
				"4. Manage Open Tab",
				"Please enter a number between 1 and 4 inclusive."
				])
                .ThenInput("3\n")
                .CheckOutputContains(["Please enter member email address."])
                .ThenInput("sterling.grey@example.com\n")
                .CheckOutputContains([
				"Found member Sterling Grey",
				"How many players are there in your group?"
				])
                .ThenInput("4\n")
                .CheckOutputContains([
				"Select Game",
				"1. Exit Menu",
				"2. Catan (60 minutes for 4 players)",
				"3. Monopoly (80 minutes for 4 players)",
				"4. Scrabble (60 minutes for 4 players)",
				"5. Sushi Go! (16 minutes for 4 players)",
				"Please enter a number between 1 and 5 inclusive."
				])
                .ThenInput("4\n")
                .CheckOutputContains([
				"Cafe Table Management",
				"1. Exit Menu",
				"2. Allocate Game Copy to Cafe",
				"3. Hire Table : [2 seats][2 seats][6 seats]",
				"4. Manage Open Tab",
				"Please enter a number between 1 and 4 inclusive."
				])
                .ThenInput("3\n")
                .CheckOutputContains(["Please enter member email address."])
                .ThenInput("sol.bright@example.com\n")
                .CheckOutputContains([
				"Found member Sol Bright",
				"How many players are there in your group?"
				])
                .ThenInput("2\n")
                .CheckOutputContains([
				"Select Game",
				"1. Exit Menu",
				"2. Chess (40 minutes for 2 players)",
				"3. Monopoly (40 minutes for 2 players)",
				"4. Scrabble (30 minutes for 2 players)",
				"5. Sushi Go! (8 minutes for 2 players)",
				"Please enter a number between 1 and 5 inclusive."
				])
                .ThenInput("2\n")
                .CheckOutputContains([
				"Cafe Table Management",
				"1. Exit Menu",
				"2. Allocate Game Copy to Cafe",
				"3. Hire Table : [2 seats][6 seats]",
				"4. Manage Open Tab",
				"Please enter a number between 1 and 4 inclusive."
				])
                .ThenInput("4\n")
                .CheckOutputContains([
				"Manage Open Tab",
				"1. Exit Menu",
				"2. Sterling Grey (sterling.grey@example.com)",
				"3. Sol Bright (sol.bright@example.com)",
				"Please enter a number between 1 and 3 inclusive."
				])
                .ThenInput("3\n")
                .CheckOutputContains([
				"Sol Bright (sol.bright@example.com)",
				"Table for Sol Bright (sol.bright@example.com) and 2 guests : £2.50",
				"Table Hire for 2: £5.00",
				"Gold member - 50% discount applied to total",
				"Total: £2.50",
				"1. Exit Menu",
				"2. Coffee : £1.50",
				"3. Tea : £1.00",
				"4. Muffin : £2.50",
				"5. Chocolate Bar : £1.20",
				"6. Close tab for Sol Bright (sol.bright@example.com).",
				"Please enter a number between 1 and 6 inclusive."
				])
                .ThenInput("3\n")
                .CheckOutputContains([
				"Sol Bright (sol.bright@example.com)",
				"Table for Sol Bright (sol.bright@example.com) and 2 guests : £3.00",
				"Table Hire for 2: £5.00",
				"Tea: £1.00",
				"Gold member - 50% discount applied to total",
				"Total: £3.00",
				"1. Exit Menu",
				"2. Coffee : £1.50",
				"3. Tea : £1.00",
				"4. Muffin : £2.50",
				"5. Chocolate Bar : £1.20",
				"6. Close tab for Sol Bright (sol.bright@example.com).",
				"Please enter a number between 1 and 6 inclusive."
				])
                .ThenInput("1\n")
                .CheckOutputContains([
				"Manage Open Tab",
				"1. Exit Menu",
				"2. Sterling Grey (sterling.grey@example.com)",
				"3. Sol Bright (sol.bright@example.com)",
				"Please enter a number between 1 and 3 inclusive."
				])
                .ThenInput("2\n")
                .CheckOutputContains([
				"Sterling Grey (sterling.grey@example.com)",
				"Table for Sterling Grey (sterling.grey@example.com) and 4 guests : £8.00",
				"Table Hire for 4: £10.00",
				"Silver member - 20% discount applied to total",
				"Total: £8.00",
				"1. Exit Menu",
				"2. Coffee : £1.50",
				"3. Tea : £1.00",
				"4. Muffin : £2.50",
				"5. Chocolate Bar : £1.20",
				"6. Close tab for Sterling Grey (sterling.grey@example.com).",
				"Please enter a number between 1 and 6 inclusive."
				])
                .ThenInput("5\n")
                .CheckOutputContains([
				"Sterling Grey (sterling.grey@example.com)",
				"Table for Sterling Grey (sterling.grey@example.com) and 4 guests : £8.96",
				"Table Hire for 4: £10.00",
				"Chocolate Bar: £1.20",
				"Silver member - 20% discount applied to total",
				"Total: £8.96",
				"1. Exit Menu",
				"2. Coffee : £1.50",
				"3. Tea : £1.00",
				"4. Muffin : £2.50",
				"5. Chocolate Bar : £1.20",
				"6. Close tab for Sterling Grey (sterling.grey@example.com).",
				"Please enter a number between 1 and 6 inclusive."
				])
                .ThenInput("1\n")
                .CheckOutputContains([
				"Manage Open Tab",
				"1. Exit Menu",
				"2. Sterling Grey (sterling.grey@example.com)",
				"3. Sol Bright (sol.bright@example.com)",
				"Please enter a number between 1 and 3 inclusive."
				])
                .ThenInput("3\n")
                .CheckOutputContains([
				"Sol Bright (sol.bright@example.com)",
				"Table for Sol Bright (sol.bright@example.com) and 2 guests : £3.00",
				"Table Hire for 2: £5.00",
				"Tea: £1.00",
				"Gold member - 50% discount applied to total",
				"Total: £3.00",
				"1. Exit Menu",
				"2. Coffee : £1.50",
				"3. Tea : £1.00",
				"4. Muffin : £2.50",
				"5. Chocolate Bar : £1.20",
				"6. Close tab for Sol Bright (sol.bright@example.com).",
				"Please enter a number between 1 and 6 inclusive."
				])
                .ThenInput("6\n")
                .CheckOutputContains([
				"Manage Open Tab",
				"1. Exit Menu",
				"2. Sterling Grey (sterling.grey@example.com)",
				"Please enter a number between 1 and 2 inclusive."
				])
                .ThenInput("2\n")
                .CheckOutputContains([
				"Sterling Grey (sterling.grey@example.com)",
				"Table for Sterling Grey (sterling.grey@example.com) and 4 guests : £8.96",
				"Table Hire for 4: £10.00",
				"Chocolate Bar: £1.20",
				"Silver member - 20% discount applied to total",
				"Total: £8.96",
				"1. Exit Menu",
				"2. Coffee : £1.50",
				"3. Tea : £1.00",
				"4. Muffin : £2.50",
				"5. Chocolate Bar : £1.20",
				"6. Close tab for Sterling Grey (sterling.grey@example.com).",
				"Please enter a number between 1 and 6 inclusive."
				])
                .ThenInput("6\n")
                .CheckOutputContains([
				"Manage Open Tab",
				"1. Exit Menu",
				"Please enter a number between 1 and 1 inclusive."
				])
                .ThenInput("1\n")
                .CheckOutputContains([
				"Cafe Table Management",
				"1. Exit Menu",
				"2. Allocate Game Copy to Cafe",
				"3. Hire Table : [2 seats][2 seats][4 seats][6 seats]",
				"4. Manage Open Tab",
				"Please enter a number between 1 and 4 inclusive."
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
                .ThenInput("5\n")
                .CheckOutputContains([
				"View Cafe Report",
				"1. Exit Menu",
				"2. Table for Sol Bright (sol.bright@example.com) and 2 guests : £3.00",
				"3. Table for Sterling Grey (sterling.grey@example.com) and 4 guests : £8.96",
				"Please enter a number between 1 and 3 inclusive."
				])
                .ThenInput("2\n")
                .CheckOutputContains([
				"Table for Sol Bright (sol.bright@example.com) and 2 guests : £3.00",
				"Table Hire for 2: £5.00",
				"Tea: £1.00",
				"Gold member - 50% discount applied to total",
				"Total: £3.00",
				"Press enter to return to the previous menu."
				])
                .ThenInput("\n")
                .CheckOutputContains([
				"View Cafe Report",
				"1. Exit Menu",
				"2. Table for Sol Bright (sol.bright@example.com) and 2 guests : £3.00",
				"3. Table for Sterling Grey (sterling.grey@example.com) and 4 guests : £8.96",
				"Please enter a number between 1 and 3 inclusive."
				])
                .ThenInput("3\n")
                .CheckOutputContains([
				"Table for Sterling Grey (sterling.grey@example.com) and 4 guests : £8.96",
				"Table Hire for 4: £10.00",
				"Chocolate Bar: £1.20",
				"Silver member - 20% discount applied to total",
				"Total: £8.96",
				"Press enter to return to the previous menu."
				])
                .ThenInput("\n")
                .CheckOutputContains([
				"View Cafe Report",
				"1. Exit Menu",
				"2. Table for Sol Bright (sol.bright@example.com) and 2 guests : £3.00",
				"3. Table for Sterling Grey (sterling.grey@example.com) and 4 guests : £8.96",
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
        // In this test buy 5 copies of connect 4 from Dodgy Dave then allocate one copy to the cafe and ensure it is selectable
        public void Test09_UsingDefaultShopOrder5CopiesOfConnectFourFromDodgyDaveAllocateOneToTheCafeAndEnsureItIsSelectable()
        {
            new TestHelper("In this test buy 5 copies of connect 4 from Dodgy Dave then allocate one copy to the cafe and ensure it is selectable")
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
                .ThenInput("8\n")
                .CheckOutputContains([
				"How many copies of Connect Four would you like to add?",
				"Please enter a number between 1 and 25 inclusive."
				])
                .ThenInput("5\n")
                .CheckOutputContains([
				"Order From DodgyDavesGamesWarehouse.txt",
				"Current Order",
				"Connect Four 5 units £40.00",
				"Delivery £15.00",
				"Total £55.00",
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
				"28 Games in Stock.",
				"1. Exit Menu",
				"2. Catan                                                     5       £40.00",
				"3. Chess                                                     4       £25.00",
				"4. Connect Four                                              5      £150.00",
				"5. Monopoly                                                  5       £34.00",
				"6. Scrabble                                                  4       £22.00",
				"7. Sushi Go!                                                 5       £12.00",
				"Please enter a number between 1 and 7 inclusive."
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
                .ThenInput("6\n")
                .CheckOutputContains([
				"Cafe Table Management",
				"1. Exit Menu",
				"2. Allocate Game Copy to Cafe",
				"3. Hire Table : [2 seats][2 seats][4 seats][6 seats]",
				"4. Manage Open Tab",
				"Please enter a number between 1 and 4 inclusive."
				])
                .ThenInput("2\n")
                .CheckOutputContains([
				"Allocate Game Copy to Cafe",
				"1. Exit Menu",
				"2. Catan (5 stock 1 cafe copies)",
				"3. Chess (4 stock 2 cafe copies)",
				"4. Connect Four (5 stock 0 cafe copies)",
				"5. Monopoly (5 stock 1 cafe copies)",
				"6. Scrabble (4 stock 2 cafe copies)",
				"7. Sushi Go! (5 stock 1 cafe copies)",
				"Please enter a number between 1 and 7 inclusive."
				])
                .ThenInput("4\n")
                .CheckOutputContains([
				"Allocate Game Copy to Cafe",
				"1. Exit Menu",
				"2. Catan (5 stock 1 cafe copies)",
				"3. Chess (4 stock 2 cafe copies)",
				"4. Connect Four (4 stock 1 cafe copies)",
				"5. Monopoly (5 stock 1 cafe copies)",
				"6. Scrabble (4 stock 2 cafe copies)",
				"7. Sushi Go! (5 stock 1 cafe copies)",
				"Please enter a number between 1 and 7 inclusive."
				])
                .ThenInput("1\n")
                .CheckOutputContains([
				"Cafe Table Management",
				"1. Exit Menu",
				"2. Allocate Game Copy to Cafe",
				"3. Hire Table : [2 seats][2 seats][4 seats][6 seats]",
				"4. Manage Open Tab",
				"Please enter a number between 1 and 4 inclusive."
				])
                .ThenInput("3\n")
                .CheckOutputContains(["Please enter member email address."])
                .ThenInput("amber.autumn@example.com\n")
                .CheckOutputContains([
				"Found member Amber Autumn",
				"How many players are there in your group?"
				])
                .ThenInput("2\n")
                .CheckOutputContains([
				"Select Game",
				"1. Exit Menu",
				"2. Chess (40 minutes for 2 players)",
				"3. Connect Four (10 minutes for 2 players)",
				"4. Monopoly (40 minutes for 2 players)",
				"5. Scrabble (30 minutes for 2 players)",
				"6. Sushi Go! (8 minutes for 2 players)",
				"Please enter a number between 1 and 6 inclusive."
				])
                .ThenInput("3\n")
                .CheckOutputContains([
				"Cafe Table Management",
				"1. Exit Menu",
				"2. Allocate Game Copy to Cafe",
				"3. Hire Table : [2 seats][4 seats][6 seats]",
				"4. Manage Open Tab",
				"Please enter a number between 1 and 4 inclusive."
				])
                .ThenInput("4\n")
                .CheckOutputContains([
				"Manage Open Tab",
				"1. Exit Menu",
				"2. Amber Autumn (amber.autumn@example.com)",
				"Please enter a number between 1 and 2 inclusive."
				])
                .ThenInput("2\n")
                .CheckOutputContains([
				"Amber Autumn (amber.autumn@example.com)",
				"Table for Amber Autumn (amber.autumn@example.com) and 2 guests : £5.00",
				"Table Hire for 2: £5.00",
				"Total: £5.00",
				"1. Exit Menu",
				"2. Coffee : £1.50",
				"3. Tea : £1.00",
				"4. Muffin : £2.50",
				"5. Chocolate Bar : £1.20",
				"6. Close tab for Amber Autumn (amber.autumn@example.com).",
				"Please enter a number between 1 and 6 inclusive."
				])
                .ThenInput("6\n")
                .CheckOutputContains([
				"Manage Open Tab",
				"1. Exit Menu",
				"Please enter a number between 1 and 1 inclusive."
				])
                .ThenInput("1\n")
                .CheckOutputContains([
				"Cafe Table Management",
				"1. Exit Menu",
				"2. Allocate Game Copy to Cafe",
				"3. Hire Table : [2 seats][2 seats][4 seats][6 seats]",
				"4. Manage Open Tab",
				"Please enter a number between 1 and 4 inclusive."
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
        // In this test two members both hire 3 player tables to ensure that tables offered are appropriate and that games that are already in use are not offered
        public void Test10_UsingDefaultShopSilverMemberHires3PlayerTableAndSelectsCatanGoldMemberHires3PlayerTableAndCatanShouldNotBeOffered()
        {
            new TestHelper("In this test two members both hire 3 player tables to ensure that tables offered are appropriate and that games that are already in use are not offered")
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
                .ThenInput("6\n")
                .CheckOutputContains([
				"Cafe Table Management",
				"1. Exit Menu",
				"2. Allocate Game Copy to Cafe",
				"3. Hire Table : [2 seats][2 seats][4 seats][6 seats]",
				"4. Manage Open Tab",
				"Please enter a number between 1 and 4 inclusive."
				])
                .ThenInput("2\n")
                .CheckOutputContains([
				"Allocate Game Copy to Cafe",
				"1. Exit Menu",
				"2. Catan (5 stock 1 cafe copies)",
				"3. Chess (4 stock 2 cafe copies)",
				"4. Monopoly (5 stock 1 cafe copies)",
				"5. Scrabble (4 stock 2 cafe copies)",
				"6. Sushi Go! (5 stock 1 cafe copies)",
				"Please enter a number between 1 and 6 inclusive."
				])
                .ThenInput("1\n")
                .CheckOutputContains([
				"Cafe Table Management",
				"1. Exit Menu",
				"2. Allocate Game Copy to Cafe",
				"3. Hire Table : [2 seats][2 seats][4 seats][6 seats]",
				"4. Manage Open Tab",
				"Please enter a number between 1 and 4 inclusive."
				])
                .ThenInput("3\n")
                .CheckOutputContains(["Please enter member email address."])
                .ThenInput("sterling.grey@example.com\n")
                .CheckOutputContains([
				"Found member Sterling Grey",
				"How many players are there in your group?"
				])
                .ThenInput("3\n")
                .CheckOutputContains([
				"Select Game",
				"1. Exit Menu",
				"2. Catan (45 minutes for 3 players)",
				"3. Monopoly (60 minutes for 3 players)",
				"4. Scrabble (45 minutes for 3 players)",
				"5. Sushi Go! (12 minutes for 3 players)",
				"Please enter a number between 1 and 5 inclusive."
				])
                .ThenInput("2\n")
                .CheckOutputContains([
				"Cafe Table Management",
				"1. Exit Menu",
				"2. Allocate Game Copy to Cafe",
				"3. Hire Table : [2 seats][2 seats][6 seats]",
				"4. Manage Open Tab",
				"Please enter a number between 1 and 4 inclusive."
				])
                .ThenInput("3\n")
                .CheckOutputContains(["Please enter member email address."])
                .ThenInput("sol.bright@example.com\n")
                .CheckOutputContains([
				"Found member Sol Bright",
				"How many players are there in your group?"
				])
                .ThenInput("3\n")
                .CheckOutputContains([
				"Select Game",
				"1. Exit Menu",
				"2. Monopoly (60 minutes for 3 players)",
				"3. Scrabble (45 minutes for 3 players)",
				"4. Sushi Go! (12 minutes for 3 players)",
				"Please enter a number between 1 and 4 inclusive."
				])
                .ThenInput("2\n")
                .CheckOutputContains([
				"Cafe Table Management",
				"1. Exit Menu",
				"2. Allocate Game Copy to Cafe",
				"3. Hire Table : [2 seats][2 seats]",
				"4. Manage Open Tab",
				"Please enter a number between 1 and 4 inclusive."
				])
                .ThenInput("4\n")
                .CheckOutputContains([
				"Manage Open Tab",
				"1. Exit Menu",
				"2. Sterling Grey (sterling.grey@example.com)",
				"3. Sol Bright (sol.bright@example.com)",
				"Please enter a number between 1 and 3 inclusive."
				])
                .ThenInput("2\n")
                .CheckOutputContains([
				"Sterling Grey (sterling.grey@example.com)",
				"Table for Sterling Grey (sterling.grey@example.com) and 3 guests : £6.00",
				"Table Hire for 3: £7.50",
				"Silver member - 20% discount applied to total",
				"Total: £6.00",
				"1. Exit Menu",
				"2. Coffee : £1.50",
				"3. Tea : £1.00",
				"4. Muffin : £2.50",
				"5. Chocolate Bar : £1.20",
				"6. Close tab for Sterling Grey (sterling.grey@example.com).",
				"Please enter a number between 1 and 6 inclusive."
				])
                .ThenInput("6\n")
                .CheckOutputContains([
				"Manage Open Tab",
				"1. Exit Menu",
				"2. Sol Bright (sol.bright@example.com)",
				"Please enter a number between 1 and 2 inclusive."
				])
                .ThenInput("2\n")
                .CheckOutputContains([
				"Sol Bright (sol.bright@example.com)",
				"Table for Sol Bright (sol.bright@example.com) and 3 guests : £3.75",
				"Table Hire for 3: £7.50",
				"Gold member - 50% discount applied to total",
				"Total: £3.75",
				"1. Exit Menu",
				"2. Coffee : £1.50",
				"3. Tea : £1.00",
				"4. Muffin : £2.50",
				"5. Chocolate Bar : £1.20",
				"6. Close tab for Sol Bright (sol.bright@example.com).",
				"Please enter a number between 1 and 6 inclusive."
				])
                .ThenInput("6\n")
                .CheckOutputContains([
				"Manage Open Tab",
				"1. Exit Menu",
				"Please enter a number between 1 and 1 inclusive."
				])
                .ThenInput("1\n")
                .CheckOutputContains([
				"Cafe Table Management",
				"1. Exit Menu",
				"2. Allocate Game Copy to Cafe",
				"3. Hire Table : [2 seats][2 seats][4 seats][6 seats]",
				"4. Manage Open Tab",
				"Please enter a number between 1 and 4 inclusive."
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
