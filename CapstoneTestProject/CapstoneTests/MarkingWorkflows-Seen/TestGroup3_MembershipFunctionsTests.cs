namespace CapstoneTestProject.CapstoneTests.SeenWorkflows
{
	[TestFixture]
	[NonParallelizable]
	internal class TestGroup3_MembershipFunctionsTests
	{
        [Test]
        // In this test using the empty shop check that there are no members and then create a new member
        public void Test01_UsingEmptyShopCreateNewMember()
        {
            new TestHelper("In this test using the empty shop check that there are no members and then create a new member")
                .ThenSelect("3. Capstone Menu")
                .ThenSelect("2. Empty Shop")
                .ThenSelect("5. Membership Management")
                .ThenSelect("2. List All Members")
                .CheckOutputContains([
				"No members found.",
				"Press enter to return to the previous menu."
				])
                .ThenInput("\n")
                .ThenSelect("3. Add New Member")
                .CheckOutputContains(["Please enter customer email"])
                .ThenInput("Test@Example.Com\n")
                .CheckOutputContains(["Please enter customer first name"])
                .ThenInput("Testy\n")
                .CheckOutputContains(["Please enter customer last name"])
                .ThenInput("McTestFace\n")
                .CheckOutputContains([
				"Member Testy McTestFace added successfully",
				"2. List All Members"
				])
				.ThenInput("2\n")
                .CheckOutputContains([
				"McTestFace, Testy (test@example.com - Bronze member)",
				"Press enter to return to the previous menu."
				])
                .ThenInput("\n")
                .ThenExitApplication();
        }


        [Test]
        // In this test using the empty shop check there are no members, then create a new member, check the members list, then upgrade membership, then check members list again
        public void Test02_UsingEmptyShopCreateNewBronzeMemberThenUpgradeToSilverMember()
        {
            new TestHelper("In this test using the empty shop check there are no members, then create a new member, check the members list, then upgrade membership, then check members list again")
                .ThenSelect("3. Capstone Menu")
                .ThenSelect("2. Empty Shop")
                .ThenSelect("5. Membership Management")
                .ThenSelect("2. List All Members")
                .CheckOutputContains([
				"No members found.",
				"Press enter to return to the previous menu."
				])
                .ThenInput("\n")
                .ThenSelect("3. Add New Member")
                .CheckOutputContains(["Please enter customer email"])
                .ThenInput("Test@Example.Com\n")
                .CheckOutputContains(["Please enter customer first name"])
                .ThenInput("Testy\n")
                .CheckOutputContains(["Please enter customer last name"])
                .ThenInput("McTestFace\n")
                .CheckOutputContains([
				"Member Testy McTestFace added successfully",
				"2. List All Members"
				])
				.ThenInput("2\n")
                .CheckOutputContains([
				"McTestFace, Testy (test@example.com - Bronze member)",
				"Press enter to return to the previous menu."
				])
                .ThenInput("\n")
                .ThenSelect("4. Upgrade Existing Member")
                .CheckOutputContains(["Enter membership email"])
                .ThenInput("Test@Example.Com\n")
                .ThenSelect("2. Upgrade Membership to Silver - £25.00")
                .ThenSelect("2. List All Members")
                .CheckOutputContains([
				"McTestFace, Testy (test@example.com - Silver member)",
				"Press enter to return to the previous menu."
				])
                .ThenInput("\n")
                .ThenExitApplication();
        }


        [Test]
        // In this test using the empty shop check there are no members, then create a member and check it exists in the members list, then upgrade member to gold and check in the list the upgrade worked
        public void Test03_UsingEmptyShopCreateMemberAndUpgradeFromBronzeToGold()
        {
            new TestHelper("In this test using the empty shop check there are no members, then create a member and check it exists in the members list, then upgrade member to gold and check in the list the upgrade worked")
                .ThenSelect("3. Capstone Menu")
                .ThenSelect("2. Empty Shop")
                .ThenSelect("5. Membership Management")
                .ThenSelect("2. List All Members")
                .CheckOutputContains([
				"No members found.",
				"Press enter to return to the previous menu."
				])
                .ThenInput("\n")
                .ThenSelect("3. Add New Member")
                .CheckOutputContains(["Please enter customer email"])
                .ThenInput("Test@Example.Com\n")
                .CheckOutputContains(["Please enter customer first name"])
                .ThenInput("Testy\n")
                .CheckOutputContains(["Please enter customer last name"])
                .ThenInput("McTestFace\n")
                .CheckOutputContains([
				"Member Testy McTestFace added successfully",
				"2. List All Members"
				])
				.ThenInput("2\n")
                .CheckOutputContains([
				"McTestFace, Testy (test@example.com - Bronze member)",
				"Press enter to return to the previous menu."
				])
                .ThenInput("\n")
                .ThenSelect("4. Upgrade Existing Member")
                .CheckOutputContains(["Enter membership email"])
                .ThenInput("Test@Example.Com\n")
                .ThenSelect("3. Upgrade Membership to Gold - £50.00")
                .ThenSelect("2. List All Members")
                .CheckOutputContains([
				"McTestFace, Testy (test@example.com - Gold member)",
				"Press enter to return to the previous menu."
				])
                .ThenInput("\n")
                .ThenExitApplication();
        }


        [Test]
        // In this test from the empty shop check members, then create a new member and check members, then upgrade member to gold, check members and check summary report
        public void Test04_UsingEmptyShopCreateMemberUpgradeToSilverThenCheckSummaryReport()
        {
            new TestHelper("In this test from the empty shop check members, then create a new member and check members, then upgrade member to gold, check members and check summary report")
                .ThenSelect("3. Capstone Menu")
                .ThenSelect("2. Empty Shop")
                .ThenSelect("5. Membership Management")
                .ThenSelect("2. List All Members")
                .CheckOutputContains([
				"No members found.",
				"Press enter to return to the previous menu."
				])
                .ThenInput("\n")
                .ThenSelect("3. Add New Member")
                .CheckOutputContains(["Please enter customer email"])
                .ThenInput("Test@Example.Com\n")
                .CheckOutputContains(["Please enter customer first name"])
                .ThenInput("Testy\n")
                .CheckOutputContains(["Please enter customer last name"])
                .ThenInput("McTestFace\n")
                .CheckOutputContains([
				"Member Testy McTestFace added successfully",
				"2. List All Members"
				])
				.ThenInput("2\n")
                .CheckOutputContains([
				"McTestFace, Testy (test@example.com - Bronze member)",
				"Press enter to return to the previous menu."
				])
                .ThenInput("\n")
                .ThenSelect("4. Upgrade Existing Member")
                .CheckOutputContains(["Enter membership email"])
                .ThenInput("Test@Example.Com\n")
                .ThenSelect("3. Upgrade Membership to Gold - £50.00")
                .ThenSelect("1. Exit Menu")
                .ThenSelect("7. View Business Reports")
                .ThenSelect("2. View Business Summary Report")
                .CheckOutputContains([
				"Total Cost of Purchases: £0.00",
				"Total Value of Game Sales: £0.00",
				"Total Value of Cafe Sales: £50.00",
				"Total Profit: £50.00",
				"Total Current Stock Cost: £0.00",
				"Total Stock Value: £0.00",
				"Total Potential Revenue: £50.00",
				"Total Potential Profit: £50.00",
				"Press enter to return to the previous menu."
				])
                .ThenInput("\n")
                .ThenExitApplication();
        }


        [Test]
        // Using default stock check members, then create order for 1 Copy of Chess and 1 Copy of Scrabble, assign to silver member and check member discount is applied
        public void Test05_UsingDefaultShopCreateOrderAndAssignToSilverMember()
        {
            new TestHelper("Using default stock check members, then create order for 1 Copy of Chess and 1 Copy of Scrabble, assign to silver member and check member discount is applied")
                .ThenSelect("3. Capstone Menu")
                .ThenSelect("3. Default Shop")
                .ThenSelect("5. Membership Management")
                .ThenSelect("2. List All Members")
                .CheckOutputContains([
				"Autumn, Amber (amber.autumn@example.com - Bronze member)",
				"Bright, Sol (sol.bright@example.com - Gold member)",
				"Grey, Sterling (sterling.grey@example.com - Silver member)",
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
				"5. Add Scrabble £22.00 to Order"
				])
				.ThenInput("5\n")
                .CheckOutputContains([
				"Scrabble added to order",
				"Order for Unknown Customer: Total = £47.00",
				"Chess                                              :       £25.00",
				"Scrabble                                           :       £22.00",
				"Total: £47.00",
				"7. Add Member To Order"
				])
				.ThenInput("7\n")
                .CheckOutputContains(["Please enter member email address."])
                .ThenInput("Sterling.Grey@Example.Com\n")
                .CheckOutputContains([
				"Found member Sterling Grey",
				"Order for Sterling Grey: Total = £44.65",
				"Chess                                              :       £25.00",
				"Scrabble                                           :       £22.00",
				"Silver member - 5% discount applied to total",
				"Total: £44.65",
				"8. Complete Order"
				])
				.ThenInput("8\n")
                .CheckOutputContains([
				"Order completed. Games removed from stock",
				"1. Exit Menu"
				])
				.ThenInput("1\n")
                .ThenExitApplication();
        }


        [Test]
        // Using the default shop check members, then create an order for gold member, adding games to ensure that multiple game discount and member discounts are applied correctly.
        public void Test06_UsingDefaultShopCreateOrderForGoldMemberContaining5Games()
        {
            new TestHelper("Using the default shop check members, then create an order for gold member, adding games to ensure that multiple game discount and member discounts are applied correctly.")
                .ThenSelect("3. Capstone Menu")
                .ThenSelect("3. Default Shop")
                .ThenSelect("5. Membership Management")
                .ThenSelect("2. List All Members")
                .CheckOutputContains([
				"Autumn, Amber (amber.autumn@example.com - Bronze member)",
				"Bright, Sol (sol.bright@example.com - Gold member)",
				"Grey, Sterling (sterling.grey@example.com - Silver member)",
				"Press enter to return to the previous menu."
				])
                .ThenInput("\n")
                .ThenSelect("1. Exit Menu")
                .ThenSelect("4. Sell Games To Customer")
                .CheckOutputContains([
				"Order for Unknown Customer: Total = £0.00",
				"Total: £0.00",
				"7. Add Member To Order"
				])
				.ThenInput("7\n")
                .CheckOutputContains(["Please enter member email address."])
                .ThenInput("Sol.Bright@example.com\n")
                .CheckOutputContains([
				"Found member Sol Bright",
				"Order for Sol Bright: Total = £0.00",
				"Gold member - 10% discount applied to total",
				"Total: £0.00",
				"2. Add Catan £40.00 to Order"
				])
				.ThenInput("2\n")
                .CheckOutputContains([
				"Catan added to order",
				"Order for Sol Bright: Total = £36.00",
				"Catan                                              :       £40.00",
				"Gold member - 10% discount applied to total",
				"Total: £36.00",
				"3. Add Chess £25.00 to Order"
				])
				.ThenInput("3\n")
                .CheckOutputContains([
				"Chess added to order",
				"Order for Sol Bright: Total = £58.50",
				"Catan                                              :       £40.00",
				"Chess                                              :       £25.00",
				"Gold member - 10% discount applied to total",
				"Total: £58.50",
				"4. Add Monopoly £34.00 to Order"
				])
				.ThenInput("4\n")
                .CheckOutputContains([
				"Monopoly added to order",
				"Order for Sol Bright: Total = £87.30",
				"Catan                                              :       £40.00",
				"Chess                                              :       £25.00",
				"Monopoly                                           :       £34.00",
				"3 or more games - £2.00 discount",
				"Gold member - 10% discount applied to total",
				"Total: £87.30",
				"5. Add Scrabble £22.00 to Order"
				])
				.ThenInput("5\n")
                .CheckOutputContains([
				"Scrabble added to order",
				"Order for Sol Bright: Total = £107.10",
				"Catan                                              :       £40.00",
				"Chess                                              :       £25.00",
				"Monopoly                                           :       £34.00",
				"Scrabble                                           :       £22.00",
				"3 or more games - £2.00 discount",
				"Gold member - 10% discount applied to total",
				"Total: £107.10",
				"6. Add Sushi Go! £12.00 to Order"
				])
				.ThenInput("6\n")
                .CheckOutputContains([
				"Sushi Go! added to order",
				"Order for Sol Bright: Total = £115.20",
				"Catan                                              :       £40.00",
				"Chess                                              :       £25.00",
				"Monopoly                                           :       £34.00",
				"Scrabble                                           :       £22.00",
				"Sushi Go!                                          :       £12.00",
				"5 or more games - £5.00 discount",
				"Gold member - 10% discount applied to total",
				"Total: £115.20",
				"8. Complete Order"
				])
				.ThenInput("8\n")
                .CheckOutputContains([
				"Order completed. Games removed from stock",
				"1. Exit Menu"
				])
				.ThenInput("1\n")
                .ThenExitApplication();
        }


        [Test]
        // In this test from the default shop check members, then create a sale of chess, sushi go! and Catan for bronze member, then check summary report and sales report
        public void Test07_UsingDefaultShopSellGamesToBronzeMemberThenCheckSalesSummary()
        {
            new TestHelper("In this test from the default shop check members, then create a sale of chess, sushi go! and Catan for bronze member, then check summary report and sales report")
                .ThenSelect("3. Capstone Menu")
                .ThenSelect("3. Default Shop")
                .ThenSelect("5. Membership Management")
                .ThenSelect("2. List All Members")
                .CheckOutputContains([
				"Autumn, Amber (amber.autumn@example.com - Bronze member)",
				"Bright, Sol (sol.bright@example.com - Gold member)",
				"Grey, Sterling (sterling.grey@example.com - Silver member)",
				"Press enter to return to the previous menu."
				])
                .ThenInput("\n")
                .ThenSelect("1. Exit Menu")
                .ThenSelect("4. Sell Games To Customer")
                .CheckOutputContains([
				"Order for Unknown Customer: Total = £0.00",
				"Total: £0.00",
				"7. Add Member To Order"
				])
				.ThenInput("7\n")
                .CheckOutputContains(["Please enter member email address."])
                .ThenInput("amber.autumn@example.com\n")
                .CheckOutputContains([
				"Found member Amber Autumn",
				"Order for Amber Autumn: Total = £0.00",
				"Total: £0.00",
				"3. Add Chess £25.00 to Order"
				])
				.ThenInput("3\n")
                .CheckOutputContains([
				"Chess added to order",
				"Order for Amber Autumn: Total = £25.00",
				"Chess                                              :       £25.00",
				"Total: £25.00",
				"6. Add Sushi Go! £12.00 to Order"
				])
				.ThenInput("6\n")
                .CheckOutputContains([
				"Sushi Go! added to order",
				"Order for Amber Autumn: Total = £37.00",
				"Chess                                              :       £25.00",
				"Sushi Go!                                          :       £12.00",
				"Total: £37.00",
				"2. Add Catan £40.00 to Order"
				])
				.ThenInput("2\n")
                .CheckOutputContains([
				"Catan added to order",
				"Order for Amber Autumn: Total = £75.00",
				"Chess                                              :       £25.00",
				"Sushi Go!                                          :       £12.00",
				"Catan                                              :       £40.00",
				"3 or more games - £2.00 discount",
				"Total: £75.00",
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
				"Total Value of Game Sales: £75.00",
				"Total Value of Cafe Sales: £75.00",
				"Total Profit: -£701.00",
				"Total Current Stock Cost: £556.00",
				"Total Stock Value: £541.00",
				"Total Potential Revenue: £691.00",
				"Total Potential Profit: -£160.00",
				"Press enter to return to the previous menu."
				])
                .ThenInput("\n")
                .ThenSelect("4. View Sales Report")
                .CheckOutputContains([
				"View Sales Report",
				"2. Order for Amber Autumn: Total = £75.00"
				])
				.ThenInput("2\n")
                .CheckOutputContains([
				"Order for Amber Autumn: Total = £75.00",
				"Games in Order:",
				"Chess                                              :       £25.00",
				"Sushi Go!                                          :       £12.00",
				"Catan                                              :       £40.00",
				"3 or more games - £2.00 discount",
				"Total: £75.00",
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
        // In this test check members, then create sale for silver member of catan, chess and sushi go, then check summary report and sales report
        public void Test08_UsingDefaultShopSellGamesToSilverMemberThenCheckSummaryAndSalesReports()
        {
            new TestHelper("In this test check members, then create sale for silver member of catan, chess and sushi go, then check summary report and sales report")
                .ThenSelect("3. Capstone Menu")
                .ThenSelect("3. Default Shop")
                .ThenSelect("5. Membership Management")
                .ThenSelect("2. List All Members")
                .CheckOutputContains([
				"Autumn, Amber (amber.autumn@example.com - Bronze member)",
				"Bright, Sol (sol.bright@example.com - Gold member)",
				"Grey, Sterling (sterling.grey@example.com - Silver member)",
				"Press enter to return to the previous menu."
				])
                .ThenInput("\n")
                .ThenSelect("1. Exit Menu")
                .ThenSelect("4. Sell Games To Customer")
                .CheckOutputContains([
				"Order for Unknown Customer: Total = £0.00",
				"Total: £0.00",
				"7. Add Member To Order"
				])
				.ThenInput("7\n")
                .CheckOutputContains(["Please enter member email address."])
                .ThenInput("sterling.grey@example.com\n")
                .CheckOutputContains([
				"Found member Sterling Grey",
				"Order for Sterling Grey: Total = £0.00",
				"Silver member - 5% discount applied to total",
				"Total: £0.00",
				"2. Add Catan £40.00 to Order"
				])
				.ThenInput("2\n")
                .CheckOutputContains([
				"Catan added to order",
				"Order for Sterling Grey: Total = £38.00",
				"Catan                                              :       £40.00",
				"Silver member - 5% discount applied to total",
				"Total: £38.00",
				"3. Add Chess £25.00 to Order"
				])
				.ThenInput("3\n")
                .CheckOutputContains([
				"Chess added to order",
				"Order for Sterling Grey: Total = £61.75",
				"Catan                                              :       £40.00",
				"Chess                                              :       £25.00",
				"Silver member - 5% discount applied to total",
				"Total: £61.75",
				"6. Add Sushi Go! £12.00 to Order"
				])
				.ThenInput("6\n")
                .CheckOutputContains([
				"Sushi Go! added to order",
				"Order for Sterling Grey: Total = £71.25",
				"Catan                                              :       £40.00",
				"Chess                                              :       £25.00",
				"Sushi Go!                                          :       £12.00",
				"3 or more games - £2.00 discount",
				"Silver member - 5% discount applied to total",
				"Total: £71.25",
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
				"Total Value of Game Sales: £71.25",
				"Total Value of Cafe Sales: £75.00",
				"Total Profit: -£704.75",
				"Total Current Stock Cost: £556.00",
				"Total Stock Value: £541.00",
				"Total Potential Revenue: £687.25",
				"Total Potential Profit: -£163.75",
				"Press enter to return to the previous menu."
				])
                .ThenInput("\n")
                .ThenSelect("4. View Sales Report")
                .CheckOutputContains([
				"View Sales Report",
				"2. Order for Sterling Grey: Total = £71.25"
				])
				.ThenInput("2\n")
                .CheckOutputContains([
				"Order for Sterling Grey: Total = £71.25",
				"Games in Order:",
				"Catan                                              :       £40.00",
				"Chess                                              :       £25.00",
				"Sushi Go!                                          :       £12.00",
				"3 or more games - £2.00 discount",
				"Silver member - 5% discount applied to total",
				"Total: £71.25",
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
        // In this test from the default shop check members, then create a sale for gold member of chess, catan and sushi, go! then check summary report and sales report
        public void Test09_UsingDefaultShopCreateOrderForGoldMemberThenCheckSummaryAndSalesReports()
        {
            new TestHelper("In this test from the default shop check members, then create a sale for gold member of chess, catan and sushi, go! then check summary report and sales report")
                .ThenSelect("3. Capstone Menu")
                .ThenSelect("3. Default Shop")
                .ThenSelect("5. Membership Management")
                .ThenSelect("2. List All Members")
                .CheckOutputContains([
				"Autumn, Amber (amber.autumn@example.com - Bronze member)",
				"Bright, Sol (sol.bright@example.com - Gold member)",
				"Grey, Sterling (sterling.grey@example.com - Silver member)",
				"Press enter to return to the previous menu."
				])
                .ThenInput("\n")
                .ThenSelect("1. Exit Menu")
                .ThenSelect("4. Sell Games To Customer")
                .CheckOutputContains([
				"Order for Unknown Customer: Total = £0.00",
				"Total: £0.00",
				"7. Add Member To Order"
				])
				.ThenInput("7\n")
                .CheckOutputContains(["Please enter member email address."])
                .ThenInput("sol.bright@example.com\n")
                .CheckOutputContains([
				"Found member Sol Bright",
				"Order for Sol Bright: Total = £0.00",
				"Gold member - 10% discount applied to total",
				"Total: £0.00",
				"2. Add Catan £40.00 to Order"
				])
				.ThenInput("2\n")
                .CheckOutputContains([
				"Catan added to order",
				"Order for Sol Bright: Total = £36.00",
				"Catan                                              :       £40.00",
				"Gold member - 10% discount applied to total",
				"Total: £36.00",
				"3. Add Chess £25.00 to Order"
				])
				.ThenInput("3\n")
                .CheckOutputContains([
				"Chess added to order",
				"Order for Sol Bright: Total = £58.50",
				"Catan                                              :       £40.00",
				"Chess                                              :       £25.00",
				"Gold member - 10% discount applied to total",
				"Total: £58.50",
				"6. Add Sushi Go! £12.00 to Order"
				])
				.ThenInput("6\n")
                .CheckOutputContains([
				"Sushi Go! added to order",
				"Order for Sol Bright: Total = £67.50",
				"Catan                                              :       £40.00",
				"Chess                                              :       £25.00",
				"Sushi Go!                                          :       £12.00",
				"3 or more games - £2.00 discount",
				"Gold member - 10% discount applied to total",
				"Total: £67.50",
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
				"Total Value of Game Sales: £67.50",
				"Total Value of Cafe Sales: £75.00",
				"Total Profit: -£708.50",
				"Total Current Stock Cost: £556.00",
				"Total Stock Value: £541.00",
				"Total Potential Revenue: £683.50",
				"Total Potential Profit: -£167.50",
				"Press enter to return to the previous menu."
				])
                .ThenInput("\n")
                .ThenSelect("4. View Sales Report")
                .CheckOutputContains([
				"View Sales Report",
				"2. Order for Sol Bright: Total = £67.50"
				])
				.ThenInput("2\n")
                .CheckOutputContains([
				"Order for Sol Bright: Total = £67.50",
				"Games in Order:",
				"Catan                                              :       £40.00",
				"Chess                                              :       £25.00",
				"Sushi Go!                                          :       £12.00",
				"3 or more games - £2.00 discount",
				"Gold member - 10% discount applied to total",
				"Total: £67.50",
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
        // Using the default shop create a new member and upgrade to gold, then create a variety of sales for members of each leveland check summary report and sales report 
        public void Test10_UsingDefaultShopCreateSalesForMultipleCustomersThenCheckSalesSummaries()
        {
            new TestHelper("Using the default shop create a new member and upgrade to gold, then create a variety of sales for members of each leveland check summary report and sales report ")
                .ThenSelect("3. Capstone Menu")
                .ThenSelect("3. Default Shop")
                .ThenSelect("5. Membership Management")
                .ThenSelect("2. List All Members")
                .CheckOutputContains([
				"Autumn, Amber (amber.autumn@example.com - Bronze member)",
				"Bright, Sol (sol.bright@example.com - Gold member)",
				"Grey, Sterling (sterling.grey@example.com - Silver member)",
				"Press enter to return to the previous menu."
				])
                .ThenInput("\n")
                .ThenSelect("3. Add New Member")
                .CheckOutputContains(["Please enter customer email"])
                .ThenInput("test.mctestyface@test.com\n")
                .CheckOutputContains(["Please enter customer first name"])
                .ThenInput("Testy\n")
                .CheckOutputContains(["Please enter customer last name"])
                .ThenInput("McTestFace\n")
                .CheckOutputContains([
				"Member Testy McTestFace added successfully",
				"2. List All Members"
				])
				.ThenInput("2\n")
                .CheckOutputContains([
				"Autumn, Amber (amber.autumn@example.com - Bronze member)",
				"Bright, Sol (sol.bright@example.com - Gold member)",
				"Grey, Sterling (sterling.grey@example.com - Silver member)",
				"McTestFace, Testy (test.mctestyface@test.com - Bronze member)",
				"Press enter to return to the previous menu."
				])
                .ThenInput("\n")
                .ThenSelect("4. Upgrade Existing Member")
                .CheckOutputContains(["Enter membership email"])
                .ThenInput("test.mctestyface@test.com\n")
                .ThenSelect("3. Upgrade Membership to Gold - £50.00")
                .ThenSelect("2. List All Members")
                .CheckOutputContains([
				"Autumn, Amber (amber.autumn@example.com - Bronze member)",
				"Bright, Sol (sol.bright@example.com - Gold member)",
				"Grey, Sterling (sterling.grey@example.com - Silver member)",
				"McTestFace, Testy (test.mctestyface@test.com - Gold member)",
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
				"6. Add Sushi Go! £12.00 to Order"
				])
				.ThenInput("6\n")
                .CheckOutputContains([
				"Sushi Go! added to order",
				"Order for Unknown Customer: Total = £37.00",
				"Chess                                              :       £25.00",
				"Sushi Go!                                          :       £12.00",
				"Total: £37.00",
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
				"7. Add Member To Order"
				])
				.ThenInput("7\n")
                .CheckOutputContains(["Please enter member email address."])
                .ThenInput("amber.autumn@example.com\n")
                .CheckOutputContains([
				"Found member Amber Autumn",
				"Order for Amber Autumn: Total = £40.00",
				"Catan                                              :       £40.00",
				"Total: £40.00",
				"6. Add Sushi Go! £12.00 to Order"
				])
				.ThenInput("6\n")
                .CheckOutputContains([
				"Sushi Go! added to order",
				"Order for Amber Autumn: Total = £52.00",
				"Catan                                              :       £40.00",
				"Sushi Go!                                          :       £12.00",
				"Total: £52.00",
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
				"4. Add Monopoly £34.00 to Order"
				])
				.ThenInput("4\n")
                .CheckOutputContains([
				"Monopoly added to order",
				"Order for Unknown Customer: Total = £34.00",
				"Monopoly                                           :       £34.00",
				"Total: £34.00",
				"5. Add Scrabble £22.00 to Order"
				])
				.ThenInput("5\n")
                .CheckOutputContains([
				"Scrabble added to order",
				"Order for Unknown Customer: Total = £56.00",
				"Monopoly                                           :       £34.00",
				"Scrabble                                           :       £22.00",
				"Total: £56.00",
				"6. Add Sushi Go! £12.00 to Order"
				])
				.ThenInput("6\n")
                .CheckOutputContains([
				"Sushi Go! added to order",
				"Order for Unknown Customer: Total = £66.00",
				"Monopoly                                           :       £34.00",
				"Scrabble                                           :       £22.00",
				"Sushi Go!                                          :       £12.00",
				"3 or more games - £2.00 discount",
				"Total: £66.00",
				"7. Add Member To Order"
				])
				.ThenInput("7\n")
                .CheckOutputContains(["Please enter member email address."])
                .ThenInput("sterling.grey@example.com\n")
                .CheckOutputContains([
				"Found member Sterling Grey",
				"Order for Sterling Grey: Total = £62.70",
				"Monopoly                                           :       £34.00",
				"Scrabble                                           :       £22.00",
				"Sushi Go!                                          :       £12.00",
				"3 or more games - £2.00 discount",
				"Silver member - 5% discount applied to total",
				"Total: £62.70",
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
				"5. Add Scrabble £22.00 to Order"
				])
				.ThenInput("5\n")
                .CheckOutputContains([
				"Scrabble added to order",
				"Order for Unknown Customer: Total = £62.00",
				"Catan                                              :       £40.00",
				"Scrabble                                           :       £22.00",
				"Total: £62.00",
				"7. Add Member To Order"
				])
				.ThenInput("7\n")
                .CheckOutputContains(["Please enter member email address."])
                .ThenInput("test.mctestyface@test.com\n")
                .CheckOutputContains([
				"Found member Testy McTestFace",
				"Order for Testy McTestFace: Total = £55.80",
				"Catan                                              :       £40.00",
				"Scrabble                                           :       £22.00",
				"Gold member - 10% discount applied to total",
				"Total: £55.80",
				"2. Add Catan £40.00 to Order"
				])
				.ThenInput("2\n")
                .CheckOutputContains([
				"Catan added to order",
				"Order for Testy McTestFace: Total = £90.00",
				"Catan                                              :       £40.00",
				"Scrabble                                           :       £22.00",
				"Catan                                              :       £40.00",
				"3 or more games - £2.00 discount",
				"Gold member - 10% discount applied to total",
				"Total: £90.00",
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
				"Total Value of Game Sales: £241.70",
				"Total Value of Cafe Sales: £125.00",
				"Total Profit: -£484.30",
				"Total Current Stock Cost: £368.00",
				"Total Stock Value: £359.00",
				"Total Potential Revenue: £725.70",
				"Total Potential Profit: -£125.30",
				"Press enter to return to the previous menu."
				])
                .ThenInput("\n")
                .ThenSelect("4. View Sales Report")
                .CheckOutputContains([
				"View Sales Report",
				"2. Order for Unknown Customer: Total = £37.00"
				])
				.ThenInput("2\n")
                .CheckOutputContains([
				"Order for Unknown Customer: Total = £37.00",
				"Games in Order:",
				"Chess                                              :       £25.00",
				"Sushi Go!                                          :       £12.00",
				"Total: £37.00",
				"Press enter to return to the previous menu."
				])
                .ThenInput("\n")
                .CheckOutputContains([
				"View Sales Report",
				"3. Order for Amber Autumn: Total = £52.00"
				])
				.ThenInput("3\n")
                .CheckOutputContains([
				"Order for Amber Autumn: Total = £52.00",
				"Games in Order:",
				"Catan                                              :       £40.00",
				"Sushi Go!                                          :       £12.00",
				"Total: £52.00",
				"Press enter to return to the previous menu."
				])
                .ThenInput("\n")
                .CheckOutputContains([
				"View Sales Report",
				"4. Order for Sterling Grey: Total = £62.70"
				])
				.ThenInput("4\n")
                .CheckOutputContains([
				"Order for Sterling Grey: Total = £62.70",
				"Games in Order:",
				"Monopoly                                           :       £34.00",
				"Scrabble                                           :       £22.00",
				"Sushi Go!                                          :       £12.00",
				"3 or more games - £2.00 discount",
				"Silver member - 5% discount applied to total",
				"Total: £62.70",
				"Press enter to return to the previous menu."
				])
                .ThenInput("\n")
                .CheckOutputContains([
				"View Sales Report",
				"5. Order for Testy McTestFace: Total = £90.00"
				])
				.ThenInput("5\n")
                .CheckOutputContains([
				"Order for Testy McTestFace: Total = £90.00",
				"Games in Order:",
				"Catan                                              :       £40.00",
				"Scrabble                                           :       £22.00",
				"Catan                                              :       £40.00",
				"3 or more games - £2.00 discount",
				"Gold member - 10% discount applied to total",
				"Total: £90.00",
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


	}
}
