
namespace CapstoneTestProject.CapstoneTests.SeenWorkflows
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
                .ThenSelect("3. Capstone Menu")
                .ThenSelect("3. Default Shop")
                .ThenSelect("6. Cafe Table Management")
                .ThenSelect("3. Hire Table : [2 seats][2 seats][4 seats][6 seats]")
                .CheckOutputContains(["Please enter member email address."])
                .ThenInput("amber.autumn@example.com\n")
                .CheckOutputContains([
				"Found member Amber Autumn",
				"How many players are there in your group?"
				])
                .ThenInput("2\n")
                .ThenSelect("3. Monopoly (40 minutes for 2 players)")
                .CheckOutputContains([
				"3. Hire Table : [2 seats][4 seats][6 seats]",
				"4. Manage Open Tab"
				])
                .ThenInput("4\n")
                .ThenSelect("2. Amber Autumn (amber.autumn@example.com)")
                .CheckOutputContains([
				"Table for Amber Autumn (amber.autumn@example.com) and 2 guests : £5.00",
				"Table Hire for 2: £5.00",
				"Total: £5.00",
				"2. Coffee : £1.50"
				])
				.ThenInput("2\n")
                .CheckOutputContains([
				"Table for Amber Autumn (amber.autumn@example.com) and 2 guests : £6.50",
				"Table Hire for 2: £5.00",
				"Coffee: £1.50",
				"Total: £6.50",
				"2. Coffee : £1.50"
				])
				.ThenInput("2\n")
                .CheckOutputContains([
				"Table for Amber Autumn (amber.autumn@example.com) and 2 guests : £8.00",
				"Table Hire for 2: £5.00",
				"Coffee: £1.50",
				"Coffee: £1.50",
				"Total: £8.00",
				"6. Close tab for Amber Autumn (amber.autumn@example.com)."
				])
				.ThenInput("6\n")
                .ThenSelect("1. Exit Menu")
                .CheckOutputContains([
				"1. Exit Menu",
				"3. Hire Table : [2 seats][2 seats][4 seats][6 seats]",
				])
                .ThenInput("1\n")
                .ThenSelect("7. View Business Reports")
                .ThenSelect("2. View Business Summary Report")
                .CheckOutputContains([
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
                .ThenSelect("5. View Cafe Report")
                .ThenSelect("2. Table for Amber Autumn (amber.autumn@example.com) and 2 guests : £8.00")
                .CheckOutputContains([
				"Table for Amber Autumn (amber.autumn@example.com) and 2 guests : £8.00",
				"Table Hire for 2: £5.00",
				"Coffee: £1.50",
				"Coffee: £1.50",
				"Total: £8.00",
				"Press enter to return to the previous menu."
				])
                .ThenInput("\n")
                .ThenExitApplication();
        }


        [Test]
        // In this test using the default shop bronze member hires a table for 3, orders refreshments, then checks summary report and cafe sales report
        public void Test02_UsingDefaultShopBronzeMemberHiresATableFor3People()
        {
            new TestHelper("In this test using the default shop bronze member hires a table for 3, orders refreshments, then checks summary report and cafe sales report")
                .ThenSelect("3. Capstone Menu")
                .ThenSelect("3. Default Shop")
                .ThenSelect("6. Cafe Table Management")
                .ThenSelect("3. Hire Table : [2 seats][2 seats][4 seats][6 seats]")
                .CheckOutputContains(["Please enter member email address."])
                .ThenInput("amber.autumn@example.com\n")
                .CheckOutputContains([
				"Found member Amber Autumn",
				"How many players are there in your group?"
				])
                .ThenInput("3\n")
                .ThenSelect("5. Sushi Go! (12 minutes for 3 players)")
                .CheckOutputContains([
				"3. Hire Table : [2 seats][2 seats][6 seats]",
				"4. Manage Open Tab",
				])
                .ThenInput("4\n")
                .ThenSelect("2. Amber Autumn (amber.autumn@example.com)")
                .CheckOutputContains([
				"Table for Amber Autumn (amber.autumn@example.com) and 3 guests : £7.50",
				"Table Hire for 3: £7.50",
				"Total: £7.50",
				"3. Tea : £1.00"
				])
				.ThenInput("3\n")
                .CheckOutputContains([
				"Table for Amber Autumn (amber.autumn@example.com) and 3 guests : £8.50",
				"Table Hire for 3: £7.50",
				"Tea: £1.00",
				"Total: £8.50",
				"4. Muffin : £2.50"
				])
				.ThenInput("4\n")
                .CheckOutputContains([
				"Table for Amber Autumn (amber.autumn@example.com) and 3 guests : £11.00",
				"Table Hire for 3: £7.50",
				"Tea: £1.00",
				"Muffin: £2.50",
				"Total: £11.00",
				"6. Close tab for Amber Autumn (amber.autumn@example.com)."
				])
				.ThenInput("6\n")
                .ThenSelect("1. Exit Menu")
                .CheckOutputContains([
				"1. Exit Menu",
				"3. Hire Table : [2 seats][2 seats][4 seats][6 seats]",
				])
                .ThenInput("1\n")
                .ThenSelect("7. View Business Reports")
                .ThenSelect("2. View Business Summary Report")
                .CheckOutputContains([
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
                .ThenSelect("5. View Cafe Report")
                .CheckOutputContains([
				"View Cafe Report",
				"2. Table for Amber Autumn (amber.autumn@example.com) and 3 guests : £11.00"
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
                .ThenExitApplication();
        }
        [Test]
        // In this test using the default shop bronze member hires a table for 5 players, orders refreshment then check summary report and cafe sales report
        public void Test03_UsingDefaultShopBronzeMemberCanHireATableFor5Players()
        {
            new TestHelper("In this test using the default shop bronze member hires a table for 5 players, orders refreshment then check summary report and cafe sales report")
                .ThenSelect("3. Capstone Menu")
                .ThenSelect("3. Default Shop")
                .ThenSelect("6. Cafe Table Management")
                .ThenSelect("3. Hire Table : [2 seats][2 seats][4 seats][6 seats]")
                .CheckOutputContains(["Please enter member email address."])
                .ThenInput("amber.autumn@example.com\n")
                .CheckOutputContains([
				"Found member Amber Autumn",
				"How many players are there in your group?"
				])
                .ThenInput("5\n")
                .ThenSelect("3. Sushi Go! (20 minutes for 5 players)")
                .CheckOutputContains([
				"3. Hire Table : [2 seats][2 seats][4 seats]",
				"4. Manage Open Tab",
				])
                .ThenInput("4\n")
                .ThenSelect("2. Amber Autumn (amber.autumn@example.com)")
                .CheckOutputContains([
				"Table for Amber Autumn (amber.autumn@example.com) and 5 guests : £12.50",
				"Table Hire for 5: £12.50",
				"Total: £12.50",
				"4. Muffin : £2.50"
				])
				.ThenInput("4\n")
                .CheckOutputContains([
				"Table for Amber Autumn (amber.autumn@example.com) and 5 guests : £15.00",
				"Table Hire for 5: £12.50",
				"Muffin: £2.50",
				"Total: £15.00",
				"6. Close tab for Amber Autumn (amber.autumn@example.com)."
				])
				.ThenInput("6\n")
                .ThenSelect("1. Exit Menu")
                .CheckOutputContains([
				"1. Exit Menu",
				"3. Hire Table : [2 seats][2 seats][4 seats][6 seats]",
				])
                .ThenInput("1\n")
                .ThenSelect("7. View Business Reports")
                .ThenSelect("2. View Business Summary Report")
                .CheckOutputContains([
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
                .ThenSelect("5. View Cafe Report")
                .ThenSelect("2. Table for Amber Autumn (amber.autumn@example.com) and 5 guests : £15.00")
                .CheckOutputContains([
				"Table for Amber Autumn (amber.autumn@example.com) and 5 guests : £15.00",
				"Table Hire for 5: £12.50",
				"Muffin: £2.50",
				"Total: £15.00",
				"Press enter to return to the previous menu."
				])
                .ThenInput("\n")
                .ThenExitApplication();
        }


        [Test]
        // In this test using the default shop bronze member hires room 6 times to ensure 6th visit is free
        public void Test04_UsingDefaultShopBronzeMemberHiresTable6TimesToEnsure6thVisitIsFree()
        {
            new TestHelper("In this test using the default shop bronze member hires room 6 times to ensure 6th visit is free")
                .ThenSelect("3. Capstone Menu")
                .ThenSelect("3. Default Shop")
                .ThenSelect("6. Cafe Table Management")
                .ThenSelect("3. Hire Table : [2 seats][2 seats][4 seats][6 seats]")
                .CheckOutputContains(["Please enter member email address."])
                .ThenInput("amber.autumn@example.com\n")
                .CheckOutputContains([
				"Found member Amber Autumn",
				"How many players are there in your group?"
				])
                .ThenInput("2\n")
                .ThenSelect("2. Chess (40 minutes for 2 players)")
                .CheckOutputContains([
				"3. Hire Table : [2 seats][4 seats][6 seats]",
				"4. Manage Open Tab",
				])
                .ThenInput("4\n")
                .ThenSelect("2. Amber Autumn (amber.autumn@example.com)")
                .CheckOutputContains([
				"Table for Amber Autumn (amber.autumn@example.com) and 2 guests : £5.00",
				"Table Hire for 2: £5.00",
				"Total: £5.00",
				"6. Close tab for Amber Autumn (amber.autumn@example.com)."
				])
				.ThenInput("6\n")
                .ThenSelect("1. Exit Menu")
                .ThenSelect("3. Hire Table : [2 seats][2 seats][4 seats][6 seats]")
                .CheckOutputContains(["Please enter member email address."])
                .ThenInput("amber.autumn@example.com\n")
                .CheckOutputContains([
				"Found member Amber Autumn",
				"How many players are there in your group?"
				])
                .ThenInput("4\n")
                .CheckOutputContains([
				"Select Game",
				"4. Scrabble (60 minutes for 4 players)"
				])
				.ThenInput("4\n")
                .CheckOutputContains([
				"3. Hire Table : [2 seats][2 seats][6 seats]",
				"4. Manage Open Tab",
				])
                .ThenInput("4\n")
                .ThenSelect("2. Amber Autumn (amber.autumn@example.com)")
                .CheckOutputContains([
				"Amber Autumn (amber.autumn@example.com)",
				"Table for Amber Autumn (amber.autumn@example.com) and 4 guests : £10.00",
				"Table Hire for 4: £10.00",
				"Total: £10.00",
				"6. Close tab for Amber Autumn (amber.autumn@example.com)."
				])
				.ThenInput("6\n")
                .ThenSelect("1. Exit Menu")
				.ThenSelect("3. Hire Table : [2 seats][2 seats][4 seats][6 seats]")
				.CheckOutputContains(["Please enter member email address."])
                .ThenInput("amber.autumn@example.com\n")
                .CheckOutputContains([
				"Found member Amber Autumn",
				"How many players are there in your group?"
				])
                .ThenInput("6\n")
                .CheckOutputContains([
				"Select Game",
				"2. Monopoly (120 minutes for 6 players)"
				])
				.ThenInput("2\n")
                .CheckOutputContains([
				"3. Hire Table : [2 seats][2 seats][4 seats]",
				"4. Manage Open Tab",
				])
                .ThenInput("4\n")
                .ThenSelect("2. Amber Autumn (amber.autumn@example.com)")
                .CheckOutputContains([
				"Amber Autumn (amber.autumn@example.com)",
				"Table for Amber Autumn (amber.autumn@example.com) and 6 guests : £15.00",
				"Table Hire for 6: £15.00",
				"Total: £15.00",
				"6. Close tab for Amber Autumn (amber.autumn@example.com)."
				])
				.ThenInput("6\n")
                .ThenSelect("1. Exit Menu")
				.ThenSelect("3. Hire Table : [2 seats][2 seats][4 seats][6 seats]")
				.CheckOutputContains(["Please enter member email address."])
                .ThenInput("amber.autumn@example.com\n")
                .CheckOutputContains([
				"Found member Amber Autumn",
				"How many players are there in your group?"
				])
                .ThenInput("3\n")
                .ThenSelect("2. Catan (45 minutes for 3 players)")
                .CheckOutputContains([
				"3. Hire Table : [2 seats][2 seats][6 seats]",
				"4. Manage Open Tab",
				])
                .ThenInput("4\n")
                .ThenSelect("2. Amber Autumn (amber.autumn@example.com)")
                .CheckOutputContains([
				"Amber Autumn (amber.autumn@example.com)",
				"Table for Amber Autumn (amber.autumn@example.com) and 3 guests : £7.50",
				"Table Hire for 3: £7.50",
				"Total: £7.50",
				"6. Close tab for Amber Autumn (amber.autumn@example.com)."
				])
				.ThenInput("6\n")
                .ThenSelect("1. Exit Menu")
				.ThenSelect("3. Hire Table : [2 seats][2 seats][4 seats][6 seats]")
				.CheckOutputContains(["Please enter member email address."])
                .ThenInput("amber.autumn@example.com\n")
                .CheckOutputContains([
				"Found member Amber Autumn",
				"How many players are there in your group?"
				])
                .ThenInput("4\n")
                .ThenSelect("4. Scrabble (60 minutes for 4 players)")
                .CheckOutputContains([
				"3. Hire Table : [2 seats][2 seats][6 seats]",
				"4. Manage Open Tab",
				])
                .ThenInput("4\n")
                .ThenSelect("2. Amber Autumn (amber.autumn@example.com)")
                .CheckOutputContains([
				"Amber Autumn (amber.autumn@example.com)",
				"Table for Amber Autumn (amber.autumn@example.com) and 4 guests : £10.00",
				"Table Hire for 4: £10.00",
				"Total: £10.00",
				"6. Close tab for Amber Autumn (amber.autumn@example.com)."
				])
				.ThenInput("6\n")
                .ThenSelect("1. Exit Menu")
				.ThenSelect("3. Hire Table : [2 seats][2 seats][4 seats][6 seats]")
				.CheckOutputContains(["Please enter member email address."])
                .ThenInput("amber.autumn@example.com\n")
                .CheckOutputContains([
				"Found member Amber Autumn",
				"How many players are there in your group?"
				])
                .ThenInput("2\n")
                .ThenSelect("2. Chess (40 minutes for 2 players)")
                .CheckOutputContains([
				"3. Hire Table : [2 seats][4 seats][6 seats]",
				"4. Manage Open Tab",
				])
                .ThenInput("4\n")
                .ThenSelect("2. Amber Autumn (amber.autumn@example.com)")
                .CheckOutputContains([
				"Amber Autumn (amber.autumn@example.com)",
				"Table for Amber Autumn (amber.autumn@example.com) and 2 guests : £0.00",
				"Free Table Hire (Loyalty Reward): £0.00",
				"Total: £0.00",
				"6. Close tab for Amber Autumn (amber.autumn@example.com)."
				])
				.ThenInput("6\n")
                .ThenSelect("1. Exit Menu")
				.ThenSelect("3. Hire Table : [2 seats][2 seats][4 seats][6 seats]")
				.CheckOutputContains(["Please enter member email address."])
                .ThenInput("amber.autumn@example.com\n")
                .CheckOutputContains([
				"Found member Amber Autumn",
				"How many players are there in your group?"
				])
                .ThenInput("2\n")
                .ThenSelect("2. Chess (40 minutes for 2 players)")
                .CheckOutputContains([
				"3. Hire Table : [2 seats][4 seats][6 seats]",
				"4. Manage Open Tab",
				])
                .ThenInput("4\n")
                .ThenSelect("2. Amber Autumn (amber.autumn@example.com)")
                .CheckOutputContains([
				"Amber Autumn (amber.autumn@example.com)",
				"Table for Amber Autumn (amber.autumn@example.com) and 2 guests : £5.00",
				"Table Hire for 2: £5.00",
				"Total: £5.00",
				"6. Close tab for Amber Autumn (amber.autumn@example.com)."
				])
				.ThenInput("6\n")
                .ThenSelect("1. Exit Menu")
                .CheckOutputContains([
				"1. Exit Menu",
				"3. Hire Table : [2 seats][2 seats][4 seats][6 seats]",
				])
                .ThenInput("1\n")
                .ThenExitApplication();
        }


        [Test]
        // In this test silver member hires table from default shop to check discount applied
        public void Test05_UsingDefaultShopSilverMemberHiresTableToCheckDiscountApplied()
        {
            new TestHelper("In this test silver member hires table from default shop to check discount applied")
                .ThenSelect("3. Capstone Menu")
                .ThenSelect("3. Default Shop")
                .ThenSelect("6. Cafe Table Management")
                .ThenSelect("3. Hire Table : [2 seats][2 seats][4 seats][6 seats]")
                .CheckOutputContains(["Please enter member email address."])
                .ThenInput("sterling.grey@example.com\n")
                .CheckOutputContains([
				"Found member Sterling Grey",
				"How many players are there in your group?"
				])
                .ThenInput("3\n")
                .ThenSelect("4. Scrabble (45 minutes for 3 players)")
                .CheckOutputContains([
				"3. Hire Table : [2 seats][2 seats][6 seats]",
				"4. Manage Open Tab",
				])
                .ThenInput("4\n")
                .ThenSelect("2. Sterling Grey (sterling.grey@example.com)")
                .CheckOutputContains([
				"Table for Sterling Grey (sterling.grey@example.com) and 3 guests : £6.00",
				"Table Hire for 3: £7.50",
				"Silver member - 20% discount applied to total",
				"Total: £6.00",
				"6. Close tab for Sterling Grey (sterling.grey@example.com)."
				])
				.ThenInput("6\n")
                .ThenSelect("1. Exit Menu")
                .CheckOutputContains([
				"1. Exit Menu",
				"3. Hire Table : [2 seats][2 seats][4 seats][6 seats]",
				])
                .ThenInput("1\n")
                .ThenSelect("7. View Business Reports")
                .ThenSelect("5. View Cafe Report")
                .ThenSelect("2. Table for Sterling Grey (sterling.grey@example.com) and 3 guests : £6.00")
                .CheckOutputContains([
				"Table for Sterling Grey (sterling.grey@example.com) and 3 guests : £6.00",
				"Table Hire for 3: £7.50",
				"Silver member - 20% discount applied to total",
				"Total: £6.00",
				"Press enter to return to the previous menu."
				])
                .ThenInput("\n")
                .ThenExitApplication();
        }


        [Test]
        // In this test gold member hires table from default shop to check discount
        public void Test06_UsingDefaultShopGoldMemberHiresTableToCheckDiscount()
		{
			new TestHelper("In this test gold member hires table from default shop to check discount")
                .ThenSelect("3. Capstone Menu")
                .ThenSelect("3. Default Shop")
                .ThenSelect("6. Cafe Table Management")
                .ThenSelect("3. Hire Table : [2 seats][2 seats][4 seats][6 seats]")
                .CheckOutputContains(["Please enter member email address."])
                .ThenInput("sol.bright@example.com\n")
                .CheckOutputContains([
				"Found member Sol Bright",
				"How many players are there in your group?"
				])
                .ThenInput("5\n")
                .ThenSelect("3. Sushi Go! (20 minutes for 5 players)")
                .CheckOutputContains([
				"3. Hire Table : [2 seats][2 seats][4 seats]",
				"4. Manage Open Tab",
				])
                .ThenInput("4\n")
                .ThenSelect("2. Sol Bright (sol.bright@example.com)")
                .CheckOutputContains([                  
				"Table for Sol Bright (sol.bright@example.com) and 5 guests : £6.25",
				"Table Hire for 5: £12.50",
				"Gold member - 50% discount applied to total",
				"Total: £6.25",
				"6. Close tab for Sol Bright (sol.bright@example.com)."
				])
				.ThenInput("6\n")
                .ThenSelect("1. Exit Menu")
                .ThenSelect("1. Exit Menu")
                .ThenSelect("7. View Business Reports")
                .ThenSelect("5. View Cafe Report")
                .ThenSelect("2. Table for Sol Bright (sol.bright@example.com) and 5 guests : £6.25")
                .CheckOutputContains([
				"Table for Sol Bright (sol.bright@example.com) and 5 guests : £6.25",
				"Table Hire for 5: £12.50",
				"Gold member - 50% discount applied to total",
				"Total: £6.25",
				"Press enter to return to the previous menu."
				])
                .ThenExitApplication();
        }


        [Test]
        // In this test gold member hires table and orders refreshments to ensure appropriate discount is applied
        public void Test07_UsingDefaultShopGoldMemberHiresTableAndOrdersRefreshmentsToEnsureDiscountApplied()
		{
			new TestHelper("In this test gold member hires table and orders refreshments to ensure appropriate discount is applied")
                .ThenSelect("3. Capstone Menu")
                .ThenSelect("3. Default Shop")
                .ThenSelect("6. Cafe Table Management")
                .ThenSelect("3. Hire Table : [2 seats][2 seats][4 seats][6 seats]")
                .CheckOutputContains(["Please enter member email address."])
                .ThenInput("sol.bright@example.com\n")
                .CheckOutputContains([
				"Found member Sol Bright",
				"How many players are there in your group?"
				])
                .ThenInput("3\n")
                .ThenSelect("2. Catan (45 minutes for 3 players)")
                .CheckOutputContains([
				"3. Hire Table : [2 seats][2 seats][6 seats]",
				"4. Manage Open Tab",
				])
                .ThenInput("4\n")
                .ThenSelect("2. Sol Bright (sol.bright@example.com)")
                .CheckOutputContains([
				"Table for Sol Bright (sol.bright@example.com) and 3 guests : £3.75",
				"Table Hire for 3: £7.50",
				"Gold member - 50% discount applied to total",
				"Total: £3.75",
				"2. Coffee : £1.50"
				])
				.ThenInput("2\n")
                .CheckOutputContains([
				"Table for Sol Bright (sol.bright@example.com) and 3 guests : £4.50",
				"Table Hire for 3: £7.50",
				"Coffee: £1.50",
				"Gold member - 50% discount applied to total",
				"Total: £4.50",
				"5. Chocolate Bar : £1.20"
				])
				.ThenInput("5\n")
                .CheckOutputContains([
				"Table for Sol Bright (sol.bright@example.com) and 3 guests : £5.10",
				"Table Hire for 3: £7.50",
				"Coffee: £1.50",
				"Chocolate Bar: £1.20",
				"Gold member - 50% discount applied to total",
				"Total: £5.10",
				"6. Close tab for Sol Bright (sol.bright@example.com)."
				])
				.ThenInput("6\n")
                .ThenSelect("1. Exit Menu")
                .CheckOutputContains([
				"3. Hire Table : [2 seats][2 seats][4 seats][6 seats]",
				"4. Manage Open Tab"
				])
                .ThenInput("1\n")
                .ThenSelect("7. View Business Reports")
                .ThenSelect("5. View Cafe Report")
                .ThenSelect("2. Table for Sol Bright (sol.bright@example.com) and 3 guests : £5.10")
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
                .ThenExitApplication();
        }


        [Test]
        // In this test using the default shop gold and silver members hire a table at the same time, ordering refreshements at both
        public void Test08_UsingDefaultShopGoldAndSilverMembersHireTablesAtTheSameTime()
		{
			new TestHelper("In this test using the default shop gold and silver members hire a table at the same time, ordering refreshements at both")
                .ThenSelect("3. Capstone Menu")
                .ThenSelect("3. Default Shop")
                .ThenSelect("6. Cafe Table Management")
                .ThenSelect("3. Hire Table : [2 seats][2 seats][4 seats][6 seats]")
                .CheckOutputContains(["Please enter member email address."])
                .ThenInput("sterling.grey@example.com\n")
                .CheckOutputContains([
				"Found member Sterling Grey",
				"How many players are there in your group?"
				])
                .ThenInput("4\n")
                .ThenSelect("4. Scrabble (60 minutes for 4 players)")
                .ThenSelect("3. Hire Table : [2 seats][2 seats][6 seats]")
                .CheckOutputContains(["Please enter member email address."])
                .ThenInput("sol.bright@example.com\n")
                .CheckOutputContains([
				"Found member Sol Bright",
				"How many players are there in your group?"
				])
                .ThenInput("2\n")
                .ThenSelect("2. Chess (40 minutes for 2 players)")
                .CheckOutputContains([
				"3. Hire Table : [2 seats][6 seats]",
				"4. Manage Open Tab",
				])
                .ThenInput("4\n")
                .ThenSelect("3. Sol Bright (sol.bright@example.com)")
                .CheckOutputContains([
				"Table for Sol Bright (sol.bright@example.com) and 2 guests : £2.50",
				"Table Hire for 2: £5.00",
				"Gold member - 50% discount applied to total",
				"Total: £2.50",
				"3. Tea : £1.00"
				])
				.ThenInput("3\n")
                .CheckOutputContains([
				"Table for Sol Bright (sol.bright@example.com) and 2 guests : £3.00",
				"Table Hire for 2: £5.00",
				"Tea: £1.00",
				"Gold member - 50% discount applied to total",
				"Total: £3.00",
				"1. Exit Menu"
				])
				.ThenInput("1\n")
                .ThenSelect("2. Sterling Grey (sterling.grey@example.com)")
                .CheckOutputContains([
				"Table for Sterling Grey (sterling.grey@example.com) and 4 guests : £8.00",
				"Table Hire for 4: £10.00",
				"Silver member - 20% discount applied to total",
				"Total: £8.00",
				"5. Chocolate Bar : £1.20"
				])
				.ThenInput("5\n")
                .CheckOutputContains([
				"Sterling Grey (sterling.grey@example.com)",
				"Table for Sterling Grey (sterling.grey@example.com) and 4 guests : £8.96",
				"Table Hire for 4: £10.00",
				"Chocolate Bar: £1.20",
				"Silver member - 20% discount applied to total",
				"Total: £8.96",
				"1. Exit Menu"
				])
				.ThenInput("1\n")
                .ThenSelect("3. Sol Bright (sol.bright@example.com)")
                .CheckOutputContains([
				"Table for Sol Bright (sol.bright@example.com) and 2 guests : £3.00",
				"Table Hire for 2: £5.00",
				"Tea: £1.00",
				"Gold member - 50% discount applied to total",
				"Total: £3.00",
				"6. Close tab for Sol Bright (sol.bright@example.com)."
				])
				.ThenInput("6\n")
                .ThenSelect("2. Sterling Grey (sterling.grey@example.com)")
                .CheckOutputContains([
				"Table for Sterling Grey (sterling.grey@example.com) and 4 guests : £8.96",
				"Table Hire for 4: £10.00",
				"Chocolate Bar: £1.20",
				"Silver member - 20% discount applied to total",
				"Total: £8.96",
				"6. Close tab for Sterling Grey (sterling.grey@example.com)."
				])
				.ThenInput("6\n")
                .ThenSelect("1. Exit Menu")
                .CheckOutputContains([
				"1. Exit Menu",
				"3. Hire Table : [2 seats][2 seats][4 seats][6 seats]",
				])
                .ThenInput("1\n")
                .ThenSelect("7. View Business Reports")
                .ThenSelect("5. View Cafe Report")
                .ThenSelect("2. Table for Sol Bright (sol.bright@example.com) and 2 guests : £3.00")
                .CheckOutputContains([
				"Table for Sol Bright (sol.bright@example.com) and 2 guests : £3.00",
				"Table Hire for 2: £5.00",
				"Tea: £1.00",
				"Gold member - 50% discount applied to total",
				"Total: £3.00",
				"Press enter to return to the previous menu."
				])
                .ThenInput("\n")
                .ThenSelect("3. Table for Sterling Grey (sterling.grey@example.com) and 4 guests : £8.96")
                .CheckOutputContains([
				"Table for Sterling Grey (sterling.grey@example.com) and 4 guests : £8.96",
				"Table Hire for 4: £10.00",
				"Chocolate Bar: £1.20",
				"Silver member - 20% discount applied to total",
				"Total: £8.96",
				"Press enter to return to the previous menu."
				])
                .ThenInput("\n")
                .ThenExitApplication();
        }


        [Test]
        // In this test buy 5 copies of connect 4 from Dodgy Dave then allocate one copy to the cafe and ensure it is selectable
        public void Test09_UsingDefaultShopOrder5CopiesOfConnectFourFromDodgyDaveAllocateOneToTheCafeAndEnsureItIsSelectable()
		{
			new TestHelper("In this test buy 5 copies of connect 4 from Dodgy Dave then allocate one copy to the cafe and ensure it is selectable")
                .ThenSelect("3. Capstone Menu")
                .ThenSelect("3. Default Shop")
                .ThenSelect("3. Order Games From Supplier")
                .ThenSelect("3. Order From DodgyDavesGamesWarehouse.txt")
                .CheckOutputContains([
				"Delivery £0.00",
				"Total £0.00",
				"8. Add Connect Four £8.00 to Order"
				])
				.ThenInput("8\n")
                .CheckOutputContains([
				"How many copies of Connect Four would you like to add?"
				])
				.ThenInput("5\n")
                .CheckOutputContains([
				"Connect Four 5 units £40.00",
				"Delivery £15.00",
				"Total £55.00",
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
				"28 Games in Stock.",
				"4. Connect Four                                              5      £150.00"
				])
				.ThenInput("1\n")
                .ThenSelect("6. Cafe Table Management")
                .ThenSelect("2. Allocate Game Copy to Cafe")
                .ThenSelect("4. Connect Four (5 stock 0 cafe copies)")
				.ThenSelect("1. Exit Menu")
                .ThenSelect("3. Hire Table : [2 seats][2 seats][4 seats][6 seats]")
                .CheckOutputContains(["Please enter member email address."])
                .ThenInput("amber.autumn@example.com\n")
                .CheckOutputContains([
				"Found member Amber Autumn",
				"How many players are there in your group?"
				])
                .ThenInput("2\n")
                .ThenSelect("3. Connect Four (10 minutes for 2 players)")
                .CheckOutputContains([
				"3. Hire Table : [2 seats][4 seats][6 seats]",
				"4. Manage Open Tab",
				])
                .ThenInput("4\n")
                .ThenSelect("2. Amber Autumn (amber.autumn@example.com)")
                .CheckOutputContains([
				"Table for Amber Autumn (amber.autumn@example.com) and 2 guests : £5.00",
				"Table Hire for 2: £5.00",
				"Total: £5.00",
				"6. Close tab for Amber Autumn (amber.autumn@example.com)."
				])
				.ThenInput("6\n")
                .ThenSelect("1. Exit Menu")
                .CheckOutputContains([
				"1. Exit Menu",
				"3. Hire Table : [2 seats][2 seats][4 seats][6 seats]",
				])
                .ThenInput("1\n")
                .ThenExitApplication();
        }


        [Test]
        // In this test two members both hire 3 player tables to ensure that tables offered are appropriate and that games that are already in use are not offered
        public void Test10_UsingDefaultShopSilverMemberHires3PlayerTableAndSelectsCatanGoldMemberHires3PlayerTableAndCatanShouldNotBeOffered()
		{
			new TestHelper("In this test two members both hire 3 player tables to ensure that tables offered are appropriate and that games that are already in use are not offered")
                .ThenSelect("3. Capstone Menu")
                .ThenSelect("3. Default Shop")
                .ThenSelect("6. Cafe Table Management")
                .ThenSelect("2. Allocate Game Copy to Cafe")
                .CheckOutputContains([
				"1. Exit Menu",
				"2. Catan (5 stock 1 cafe copies)", // note only 1 cafe copy of Catan
				"3. Chess (4 stock 2 cafe copies)",
				"4. Monopoly (5 stock 1 cafe copies)",
				"5. Scrabble (4 stock 2 cafe copies)",
				"6. Sushi Go! (5 stock 1 cafe copies)"])
				.ThenInput("1\n")
                .ThenSelect("3. Hire Table : [2 seats][2 seats][4 seats][6 seats]")
                .CheckOutputContains(["Please enter member email address."])
                .ThenInput("sterling.grey@example.com\n")
                .CheckOutputContains([
				"Found member Sterling Grey",
				"How many players are there in your group?"
				])
                .ThenInput("3\n")
                .ThenSelect("2. Catan (45 minutes for 3 players)") // use the cafe copy of Catan
                .ThenSelect("3. Hire Table : [2 seats][2 seats][6 seats]")
                .CheckOutputContains(["Please enter member email address."])
                .ThenInput("sol.bright@example.com\n")
                .CheckOutputContains([
				"Found member Sol Bright",
				"How many players are there in your group?"
				])
                .ThenInput("3\n")
                .ThenSelect("2. Monopoly (60 minutes for 3 players)") // Catan is not available so now Scrabble should be option 2
                .CheckOutputContains([
				"3. Hire Table : [2 seats][2 seats]",
				"4. Manage Open Tab",
				])
                .ThenInput("4\n")
                .ThenSelect("2. Sterling Grey (sterling.grey@example.com)")
                .CheckOutputContains([
				"Sterling Grey (sterling.grey@example.com)",
				"Table for Sterling Grey (sterling.grey@example.com) and 3 guests : £6.00",
				"Table Hire for 3: £7.50",
				"Silver member - 20% discount applied to total",
				"Total: £6.00",
				"6. Close tab for Sterling Grey (sterling.grey@example.com)."
				])
				.ThenInput("6\n")
                .ThenSelect("2. Sol Bright (sol.bright@example.com)")
                .CheckOutputContains([
				"Sol Bright (sol.bright@example.com)",
				"Table for Sol Bright (sol.bright@example.com) and 3 guests : £3.75",
				"Table Hire for 3: £7.50",
				"Gold member - 50% discount applied to total",
				"Total: £3.75",
				"6. Close tab for Sol Bright (sol.bright@example.com)."
				])
				.ThenInput("6\n")
                .ThenExitApplication();
        }


	}
}
