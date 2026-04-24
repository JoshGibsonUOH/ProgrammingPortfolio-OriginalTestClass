namespace CapstoneTestProject.CapstoneTests.DetailedMarkingWorkflows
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
                .ThenInput("5\n")
                .CheckOutputContains([
				"Membership Management",
				"1. Exit Menu",
				"2. List All Members",
				"3. Add New Member",
				"4. Upgrade Existing Member",
				"Please enter a number between 1 and 4 inclusive."
				])
                .ThenInput("2\n")
                .CheckOutputContains([
				"No members found.",
				"Press enter to return to the previous menu."
				])
                .ThenInput("\n")
                .CheckOutputContains([
				"Membership Management",
				"1. Exit Menu",
				"2. List All Members",
				"3. Add New Member",
				"4. Upgrade Existing Member",
				"Please enter a number between 1 and 4 inclusive."
				])
                .ThenInput("3\n")
                .CheckOutputContains(["Please enter customer email"])
                .ThenInput("Test@Example.Com\n")
                .CheckOutputContains(["Please enter customer first name"])
                .ThenInput("Testy\n")
                .CheckOutputContains(["Please enter customer last name"])
                .ThenInput("McTestFace\n")
                .CheckOutputContains([
				"Member Testy McTestFace added successfully",
				"Membership Management",
				"1. Exit Menu",
				"2. List All Members",
				"3. Add New Member",
				"4. Upgrade Existing Member",
				"Please enter a number between 1 and 4 inclusive."
				])
                .ThenInput("2\n")
                .CheckOutputContains([
				"Members:",
				"McTestFace, Testy (test@example.com - Bronze member)",
				"Press enter to return to the previous menu."
				])
                .ThenInput("\n")
                .CheckOutputContains([
				"Membership Management",
				"1. Exit Menu",
				"2. List All Members",
				"3. Add New Member",
				"4. Upgrade Existing Member",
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
        // In this test using the empty shop check there are no members, then create a new member, check the members list, then upgrade membership, then check members list again
        public void Test02_UsingEmptyShopCreateNewBronzeMemberThenUpgradeToSilverMember()
        {
            new TestHelper("In this test using the empty shop check there are no members, then create a new member, check the members list, then upgrade membership, then check members list again")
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
                .ThenInput("5\n")
                .CheckOutputContains([
				"Membership Management",
				"1. Exit Menu",
				"2. List All Members",
				"3. Add New Member",
				"4. Upgrade Existing Member",
				"Please enter a number between 1 and 4 inclusive."
				])
                .ThenInput("2\n")
                .CheckOutputContains([
				"No members found.",
				"Press enter to return to the previous menu."
				])
                .ThenInput("\n")
                .CheckOutputContains([
				"Membership Management",
				"1. Exit Menu",
				"2. List All Members",
				"3. Add New Member",
				"4. Upgrade Existing Member",
				"Please enter a number between 1 and 4 inclusive."
				])
                .ThenInput("3\n")
                .CheckOutputContains(["Please enter customer email"])
                .ThenInput("Test@Example.Com\n")
                .CheckOutputContains(["Please enter customer first name"])
                .ThenInput("Testy\n")
                .CheckOutputContains(["Please enter customer last name"])
                .ThenInput("McTestFace\n")
                .CheckOutputContains([
				"Member Testy McTestFace added successfully",
				"Membership Management",
				"1. Exit Menu",
				"2. List All Members",
				"3. Add New Member",
				"4. Upgrade Existing Member",
				"Please enter a number between 1 and 4 inclusive."
				])
                .ThenInput("2\n")
                .CheckOutputContains([
				"Members:",
				"McTestFace, Testy (test@example.com - Bronze member)",
				"Press enter to return to the previous menu."
				])
                .ThenInput("\n")
                .CheckOutputContains([
				"Membership Management",
				"1. Exit Menu",
				"2. List All Members",
				"3. Add New Member",
				"4. Upgrade Existing Member",
				"Please enter a number between 1 and 4 inclusive."
				])
                .ThenInput("4\n")
                .CheckOutputContains(["Enter membership email"])
                .ThenInput("Test@Example.Com\n")
                .CheckOutputContains([
				"Upgrade Existing Member",
				"1. Exit Menu",
				"2. Upgrade Membership to Silver - £25.00",
				"3. Upgrade Membership to Gold - £50.00",
				"Please enter a number between 1 and 3 inclusive."
				])
                .ThenInput("2\n")
                .CheckOutputContains([
				"Membership Management",
				"1. Exit Menu",
				"2. List All Members",
				"3. Add New Member",
				"4. Upgrade Existing Member",
				"Please enter a number between 1 and 4 inclusive."
				])
                .ThenInput("2\n")
                .CheckOutputContains([
				"Members:",
				"McTestFace, Testy (test@example.com - Silver member)",
				"Press enter to return to the previous menu."
				])
                .ThenInput("\n")
                .CheckOutputContains([
				"Membership Management",
				"1. Exit Menu",
				"2. List All Members",
				"3. Add New Member",
				"4. Upgrade Existing Member",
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
        // In this test using the empty shop check there are no members, then create a member and check it exists in the members list, then upgrade member to gold and check in the list the upgrade worked
        public void Test03_UsingEmptyShopCreateMemberAndUpgradeFromBronzeToGold()
        {
            new TestHelper("In this test using the empty shop check there are no members, then create a member and check it exists in the members list, then upgrade member to gold and check in the list the upgrade worked")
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
                .ThenInput("5\n")
                .CheckOutputContains([
				"Membership Management",
				"1. Exit Menu",
				"2. List All Members",
				"3. Add New Member",
				"4. Upgrade Existing Member",
				"Please enter a number between 1 and 4 inclusive."
				])
                .ThenInput("2\n")
                .CheckOutputContains([
				"No members found.",
				"Press enter to return to the previous menu."
				])
                .ThenInput("\n")
                .CheckOutputContains([
				"Membership Management",
				"1. Exit Menu",
				"2. List All Members",
				"3. Add New Member",
				"4. Upgrade Existing Member",
				"Please enter a number between 1 and 4 inclusive."
				])
                .ThenInput("3\n")
                .CheckOutputContains(["Please enter customer email"])
                .ThenInput("Test@Example.Com\n")
                .CheckOutputContains(["Please enter customer first name"])
                .ThenInput("Testy\n")
                .CheckOutputContains(["Please enter customer last name"])
                .ThenInput("McTestFace\n")
                .CheckOutputContains([
				"Member Testy McTestFace added successfully",
				"Membership Management",
				"1. Exit Menu",
				"2. List All Members",
				"3. Add New Member",
				"4. Upgrade Existing Member",
				"Please enter a number between 1 and 4 inclusive."
				])
                .ThenInput("2\n")
                .CheckOutputContains([
				"Members:",
				"McTestFace, Testy (test@example.com - Bronze member)",
				"Press enter to return to the previous menu."
				])
                .ThenInput("\n")
                .CheckOutputContains([
				"Membership Management",
				"1. Exit Menu",
				"2. List All Members",
				"3. Add New Member",
				"4. Upgrade Existing Member",
				"Please enter a number between 1 and 4 inclusive."
				])
                .ThenInput("4\n")
                .CheckOutputContains(["Enter membership email"])
                .ThenInput("Test@Example.Com\n")
                .CheckOutputContains([
				"Upgrade Existing Member",
				"1. Exit Menu",
				"2. Upgrade Membership to Silver - £25.00",
				"3. Upgrade Membership to Gold - £50.00",
				"Please enter a number between 1 and 3 inclusive."
				])
                .ThenInput("3\n")
                .CheckOutputContains([
				"Membership Management",
				"1. Exit Menu",
				"2. List All Members",
				"3. Add New Member",
				"4. Upgrade Existing Member",
				"Please enter a number between 1 and 4 inclusive."
				])
                .ThenInput("2\n")
                .CheckOutputContains([
				"Members:",
				"McTestFace, Testy (test@example.com - Gold member)",
				"Press enter to return to the previous menu."
				])
                .ThenInput("\n")
                .CheckOutputContains([
				"Membership Management",
				"1. Exit Menu",
				"2. List All Members",
				"3. Add New Member",
				"4. Upgrade Existing Member",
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
        // In this test from the empty shop check members, then create a new member and check members, then upgrade member to gold, check members and check summary report
        public void Test04_UsingEmptyShopCreateMemberUpgradeToSilverThenCheckSummaryReport()
        {
            new TestHelper("In this test from the empty shop check members, then create a new member and check members, then upgrade member to gold, check members and check summary report")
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
                .ThenInput("5\n")
                .CheckOutputContains([
				"Membership Management",
				"1. Exit Menu",
				"2. List All Members",
				"3. Add New Member",
				"4. Upgrade Existing Member",
				"Please enter a number between 1 and 4 inclusive."
				])
                .ThenInput("2\n")
                .CheckOutputContains([
				"No members found.",
				"Press enter to return to the previous menu."
				])
                .ThenInput("\n")
                .CheckOutputContains([
				"Membership Management",
				"1. Exit Menu",
				"2. List All Members",
				"3. Add New Member",
				"4. Upgrade Existing Member",
				"Please enter a number between 1 and 4 inclusive."
				])
                .ThenInput("3\n")
                .CheckOutputContains(["Please enter customer email"])
                .ThenInput("Test@Example.Com\n")
                .CheckOutputContains(["Please enter customer first name"])
                .ThenInput("Testy\n")
                .CheckOutputContains(["Please enter customer last name"])
                .ThenInput("McTestFace\n")
                .CheckOutputContains([
				"Member Testy McTestFace added successfully",
				"Membership Management",
				"1. Exit Menu",
				"2. List All Members",
				"3. Add New Member",
				"4. Upgrade Existing Member",
				"Please enter a number between 1 and 4 inclusive."
				])
                .ThenInput("2\n")
                .CheckOutputContains([
				"Members:",
				"McTestFace, Testy (test@example.com - Bronze member)",
				"Press enter to return to the previous menu."
				])
                .ThenInput("\n")
                .CheckOutputContains([
				"Membership Management",
				"1. Exit Menu",
				"2. List All Members",
				"3. Add New Member",
				"4. Upgrade Existing Member",
				"Please enter a number between 1 and 4 inclusive."
				])
                .ThenInput("4\n")
                .CheckOutputContains(["Enter membership email"])
                .ThenInput("Test@Example.Com\n")
                .CheckOutputContains([
				"Upgrade Existing Member",
				"1. Exit Menu",
				"2. Upgrade Membership to Silver - £25.00",
				"3. Upgrade Membership to Gold - £50.00",
				"Please enter a number between 1 and 3 inclusive."
				])
                .ThenInput("3\n")
                .CheckOutputContains([
				"Membership Management",
				"1. Exit Menu",
				"2. List All Members",
				"3. Add New Member",
				"4. Upgrade Existing Member",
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
        // Using default stock check members, then create order for 1 Copy of Chess and 1 Copy of Scrabble, assign to silver member and check member discount is applied
        public void Test05_UsingDefaultShopCreateOrderAndAssignToSilverMember()
        {
            new TestHelper("Using default stock check members, then create order for 1 Copy of Chess and 1 Copy of Scrabble, assign to silver member and check member discount is applied")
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
                .ThenInput("5\n")
                .CheckOutputContains([
				"Membership Management",
				"1. Exit Menu",
				"2. List All Members",
				"3. Add New Member",
				"4. Upgrade Existing Member",
				"Please enter a number between 1 and 4 inclusive."
				])
                .ThenInput("2\n")
                .CheckOutputContains([
				"Members:",
				"Autumn, Amber (amber.autumn@example.com - Bronze member)",
				"Bright, Sol (sol.bright@example.com - Gold member)",
				"Grey, Sterling (sterling.grey@example.com - Silver member)",
				"Press enter to return to the previous menu."
				])
                .ThenInput("\n")
                .CheckOutputContains([
				"Membership Management",
				"1. Exit Menu",
				"2. List All Members",
				"3. Add New Member",
				"4. Upgrade Existing Member",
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
                .ThenInput("7\n")
                .CheckOutputContains(["Please enter member email address."])
                .ThenInput("Sterling.Grey@Example.Com\n")
                .CheckOutputContains([
				"Found member Sterling Grey",
				"Sell Games To Customer",
				"Order for Sterling Grey: Total = £44.65",
				"Games in Order:",
				"Chess                                              :       £25.00",
				"Scrabble                                           :       £22.00",
				"Silver member - 5% discount applied to total",
				"Total: £44.65",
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
        // Using the default shop check members, then create an order for gold member, adding games to ensure that multiple game discount and member discounts are applied correctly.
        public void Test06_UsingDefaultShopCreateOrderForGoldMemberContaining5Games()
        {
            new TestHelper("Using the default shop check members, then create an order for gold member, adding games to ensure that multiple game discount and member discounts are applied correctly.")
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
                .ThenInput("5\n")
                .CheckOutputContains([
				"Membership Management",
				"1. Exit Menu",
				"2. List All Members",
				"3. Add New Member",
				"4. Upgrade Existing Member",
				"Please enter a number between 1 and 4 inclusive."
				])
                .ThenInput("2\n")
                .CheckOutputContains([
				"Members:",
				"Autumn, Amber (amber.autumn@example.com - Bronze member)",
				"Bright, Sol (sol.bright@example.com - Gold member)",
				"Grey, Sterling (sterling.grey@example.com - Silver member)",
				"Press enter to return to the previous menu."
				])
                .ThenInput("\n")
                .CheckOutputContains([
				"Membership Management",
				"1. Exit Menu",
				"2. List All Members",
				"3. Add New Member",
				"4. Upgrade Existing Member",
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
                .ThenInput("7\n")
                .CheckOutputContains(["Please enter member email address."])
                .ThenInput("Sol.Bright@example.com\n")
                .CheckOutputContains([
				"Found member Sol Bright",
				"Sell Games To Customer",
				"Order for Sol Bright: Total = £0.00",
				"Games in Order:",
				"Gold member - 10% discount applied to total",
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
				"Order for Sol Bright: Total = £36.00",
				"Games in Order:",
				"Catan                                              :       £40.00",
				"Gold member - 10% discount applied to total",
				"Total: £36.00",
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
				"Order for Sol Bright: Total = £58.50",
				"Games in Order:",
				"Catan                                              :       £40.00",
				"Chess                                              :       £25.00",
				"Gold member - 10% discount applied to total",
				"Total: £58.50",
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
				"Order for Sol Bright: Total = £87.30",
				"Games in Order:",
				"Catan                                              :       £40.00",
				"Chess                                              :       £25.00",
				"Monopoly                                           :       £34.00",
				"3 or more games - £2.00 discount",
				"Gold member - 10% discount applied to total",
				"Total: £87.30",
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
				"Order for Sol Bright: Total = £107.10",
				"Games in Order:",
				"Catan                                              :       £40.00",
				"Chess                                              :       £25.00",
				"Monopoly                                           :       £34.00",
				"Scrabble                                           :       £22.00",
				"3 or more games - £2.00 discount",
				"Gold member - 10% discount applied to total",
				"Total: £107.10",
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
				"Order for Sol Bright: Total = £115.20",
				"Games in Order:",
				"Catan                                              :       £40.00",
				"Chess                                              :       £25.00",
				"Monopoly                                           :       £34.00",
				"Scrabble                                           :       £22.00",
				"Sushi Go!                                          :       £12.00",
				"5 or more games - £5.00 discount",
				"Gold member - 10% discount applied to total",
				"Total: £115.20",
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
        // In this test from the default shop check members, then create a sale of chess, sushi go! and Catan for bronze member, then check summary report and sales report
        public void Test07_UsingDefaultShopSellGamesToBronzeMemberThenCheckSalesSummary()
        {
            new TestHelper("In this test from the default shop check members, then create a sale of chess, sushi go! and Catan for bronze member, then check summary report and sales report")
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
                .ThenInput("5\n")
                .CheckOutputContains([
				"Membership Management",
				"1. Exit Menu",
				"2. List All Members",
				"3. Add New Member",
				"4. Upgrade Existing Member",
				"Please enter a number between 1 and 4 inclusive."
				])
                .ThenInput("2\n")
                .CheckOutputContains([
				"Members:",
				"Autumn, Amber (amber.autumn@example.com - Bronze member)",
				"Bright, Sol (sol.bright@example.com - Gold member)",
				"Grey, Sterling (sterling.grey@example.com - Silver member)",
				"Press enter to return to the previous menu."
				])
                .ThenInput("\n")
                .CheckOutputContains([
				"Membership Management",
				"1. Exit Menu",
				"2. List All Members",
				"3. Add New Member",
				"4. Upgrade Existing Member",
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
                .ThenInput("7\n")
                .CheckOutputContains(["Please enter member email address."])
                .ThenInput("amber.autumn@example.com\n")
                .CheckOutputContains([
				"Found member Amber Autumn",
				"Sell Games To Customer",
				"Order for Amber Autumn: Total = £0.00",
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
				"Order for Amber Autumn: Total = £25.00",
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
                .ThenInput("6\n")
                .CheckOutputContains([
				"Sushi Go! added to order",
				"Sell Games To Customer",
				"Order for Amber Autumn: Total = £37.00",
				"Games in Order:",
				"Chess                                              :       £25.00",
				"Sushi Go!                                          :       £12.00",
				"Total: £37.00",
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
				"Order for Amber Autumn: Total = £75.00",
				"Games in Order:",
				"Chess                                              :       £25.00",
				"Sushi Go!                                          :       £12.00",
				"Catan                                              :       £40.00",
				"3 or more games - £2.00 discount",
				"Total: £75.00",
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
				"2. Order for Amber Autumn: Total = £75.00",
				"Please enter a number between 1 and 2 inclusive."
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
				"1. Exit Menu",
				"2. Order for Amber Autumn: Total = £75.00",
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
        // In this test check members, then create sale for silver member of catan, chess and sushi go, then check summary report and sales report
        public void Test08_UsingDefaultShopSellGamesToSilverMemberThenCheckSummaryAndSalesReports()
        {
            new TestHelper("In this test check members, then create sale for silver member of catan, chess and sushi go, then check summary report and sales report")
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
                .ThenInput("5\n")
                .CheckOutputContains([
				"Membership Management",
				"1. Exit Menu",
				"2. List All Members",
				"3. Add New Member",
				"4. Upgrade Existing Member",
				"Please enter a number between 1 and 4 inclusive."
				])
                .ThenInput("2\n")
                .CheckOutputContains([
				"Members:",
				"Autumn, Amber (amber.autumn@example.com - Bronze member)",
				"Bright, Sol (sol.bright@example.com - Gold member)",
				"Grey, Sterling (sterling.grey@example.com - Silver member)",
				"Press enter to return to the previous menu."
				])
                .ThenInput("\n")
                .CheckOutputContains([
				"Membership Management",
				"1. Exit Menu",
				"2. List All Members",
				"3. Add New Member",
				"4. Upgrade Existing Member",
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
                .ThenInput("7\n")
                .CheckOutputContains(["Please enter member email address."])
                .ThenInput("sterling.grey@example.com\n")
                .CheckOutputContains([
				"Found member Sterling Grey",
				"Sell Games To Customer",
				"Order for Sterling Grey: Total = £0.00",
				"Games in Order:",
				"Silver member - 5% discount applied to total",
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
				"Order for Sterling Grey: Total = £38.00",
				"Games in Order:",
				"Catan                                              :       £40.00",
				"Silver member - 5% discount applied to total",
				"Total: £38.00",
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
				"Order for Sterling Grey: Total = £61.75",
				"Games in Order:",
				"Catan                                              :       £40.00",
				"Chess                                              :       £25.00",
				"Silver member - 5% discount applied to total",
				"Total: £61.75",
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
				"Order for Sterling Grey: Total = £71.25",
				"Games in Order:",
				"Catan                                              :       £40.00",
				"Chess                                              :       £25.00",
				"Sushi Go!                                          :       £12.00",
				"3 or more games - £2.00 discount",
				"Silver member - 5% discount applied to total",
				"Total: £71.25",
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
				"2. Order for Sterling Grey: Total = £71.25",
				"Please enter a number between 1 and 2 inclusive."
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
				"1. Exit Menu",
				"2. Order for Sterling Grey: Total = £71.25",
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
        // In this test from the default shop check members, then create a sale for gold member of chess, catan and sushi, go! then check summary report and sales report
        public void Test09_UsingDefaultShopCreateOrderForGoldMemberThenCheckSummaryAndSalesReports()
        {
            new TestHelper("In this test from the default shop check members, then create a sale for gold member of chess, catan and sushi, go! then check summary report and sales report")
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
                .ThenInput("5\n")
                .CheckOutputContains([
				"Membership Management",
				"1. Exit Menu",
				"2. List All Members",
				"3. Add New Member",
				"4. Upgrade Existing Member",
				"Please enter a number between 1 and 4 inclusive."
				])
                .ThenInput("2\n")
                .CheckOutputContains([
				"Members:",
				"Autumn, Amber (amber.autumn@example.com - Bronze member)",
				"Bright, Sol (sol.bright@example.com - Gold member)",
				"Grey, Sterling (sterling.grey@example.com - Silver member)",
				"Press enter to return to the previous menu."
				])
                .ThenInput("\n")
                .CheckOutputContains([
				"Membership Management",
				"1. Exit Menu",
				"2. List All Members",
				"3. Add New Member",
				"4. Upgrade Existing Member",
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
                .ThenInput("7\n")
                .CheckOutputContains(["Please enter member email address."])
                .ThenInput("sol.bright@example.com\n")
                .CheckOutputContains([
				"Found member Sol Bright",
				"Sell Games To Customer",
				"Order for Sol Bright: Total = £0.00",
				"Games in Order:",
				"Gold member - 10% discount applied to total",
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
				"Order for Sol Bright: Total = £36.00",
				"Games in Order:",
				"Catan                                              :       £40.00",
				"Gold member - 10% discount applied to total",
				"Total: £36.00",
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
				"Order for Sol Bright: Total = £58.50",
				"Games in Order:",
				"Catan                                              :       £40.00",
				"Chess                                              :       £25.00",
				"Gold member - 10% discount applied to total",
				"Total: £58.50",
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
				"Order for Sol Bright: Total = £67.50",
				"Games in Order:",
				"Catan                                              :       £40.00",
				"Chess                                              :       £25.00",
				"Sushi Go!                                          :       £12.00",
				"3 or more games - £2.00 discount",
				"Gold member - 10% discount applied to total",
				"Total: £67.50",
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
				"2. Order for Sol Bright: Total = £67.50",
				"Please enter a number between 1 and 2 inclusive."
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
				"1. Exit Menu",
				"2. Order for Sol Bright: Total = £67.50",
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
        // Using the default shop create a new member and upgrade to gold, then create a variety of sales for members of each leveland check summary report and sales report 
        public void Test10_UsingDefaultShopCreateSalesForMultipleCustomersThenCheckSalesSummaries()
        {
            new TestHelper("Using the default shop create a new member and upgrade to gold, then create a variety of sales for members of each leveland check summary report and sales report ")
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
                .ThenInput("5\n")
                .CheckOutputContains([
				"Membership Management",
				"1. Exit Menu",
				"2. List All Members",
				"3. Add New Member",
				"4. Upgrade Existing Member",
				"Please enter a number between 1 and 4 inclusive."
				])
                .ThenInput("2\n")
                .CheckOutputContains([
				"Members:",
				"Autumn, Amber (amber.autumn@example.com - Bronze member)",
				"Bright, Sol (sol.bright@example.com - Gold member)",
				"Grey, Sterling (sterling.grey@example.com - Silver member)",
				"Press enter to return to the previous menu."
				])
                .ThenInput("\n")
                .CheckOutputContains([
				"Membership Management",
				"1. Exit Menu",
				"2. List All Members",
				"3. Add New Member",
				"4. Upgrade Existing Member",
				"Please enter a number between 1 and 4 inclusive."
				])
                .ThenInput("3\n")
                .CheckOutputContains(["Please enter customer email"])
                .ThenInput("test.mctestyface@test.com\n")
                .CheckOutputContains(["Please enter customer first name"])
                .ThenInput("Testy\n")
                .CheckOutputContains(["Please enter customer last name"])
                .ThenInput("McTestFace\n")
                .CheckOutputContains([
				"Member Testy McTestFace added successfully",
				"Membership Management",
				"1. Exit Menu",
				"2. List All Members",
				"3. Add New Member",
				"4. Upgrade Existing Member",
				"Please enter a number between 1 and 4 inclusive."
				])
                .ThenInput("2\n")
                .CheckOutputContains([
				"Members:",
				"Autumn, Amber (amber.autumn@example.com - Bronze member)",
				"Bright, Sol (sol.bright@example.com - Gold member)",
				"Grey, Sterling (sterling.grey@example.com - Silver member)",
				"McTestFace, Testy (test.mctestyface@test.com - Bronze member)",
				"Press enter to return to the previous menu."
				])
                .ThenInput("\n")
                .CheckOutputContains([
				"Membership Management",
				"1. Exit Menu",
				"2. List All Members",
				"3. Add New Member",
				"4. Upgrade Existing Member",
				"Please enter a number between 1 and 4 inclusive."
				])
                .ThenInput("4\n")
                .CheckOutputContains(["Enter membership email"])
                .ThenInput("test.mctestyface@test.com\n")
                .CheckOutputContains([
				"Upgrade Existing Member",
				"1. Exit Menu",
				"2. Upgrade Membership to Silver - £25.00",
				"3. Upgrade Membership to Gold - £50.00",
				"Please enter a number between 1 and 3 inclusive."
				])
                .ThenInput("3\n")
                .CheckOutputContains([
				"Membership Management",
				"1. Exit Menu",
				"2. List All Members",
				"3. Add New Member",
				"4. Upgrade Existing Member",
				"Please enter a number between 1 and 4 inclusive."
				])
                .ThenInput("2\n")
                .CheckOutputContains([
				"Members:",
				"Autumn, Amber (amber.autumn@example.com - Bronze member)",
				"Bright, Sol (sol.bright@example.com - Gold member)",
				"Grey, Sterling (sterling.grey@example.com - Silver member)",
				"McTestFace, Testy (test.mctestyface@test.com - Gold member)",
				"Press enter to return to the previous menu."
				])
                .ThenInput("\n")
                .CheckOutputContains([
				"Membership Management",
				"1. Exit Menu",
				"2. List All Members",
				"3. Add New Member",
				"4. Upgrade Existing Member",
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
                .ThenInput("6\n")
                .CheckOutputContains([
				"Sushi Go! added to order",
				"Sell Games To Customer",
				"Order for Unknown Customer: Total = £37.00",
				"Games in Order:",
				"Chess                                              :       £25.00",
				"Sushi Go!                                          :       £12.00",
				"Total: £37.00",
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
                .ThenInput("7\n")
                .CheckOutputContains(["Please enter member email address."])
                .ThenInput("amber.autumn@example.com\n")
                .CheckOutputContains([
				"Found member Amber Autumn",
				"Sell Games To Customer",
				"Order for Amber Autumn: Total = £40.00",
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
                .ThenInput("6\n")
                .CheckOutputContains([
				"Sushi Go! added to order",
				"Sell Games To Customer",
				"Order for Amber Autumn: Total = £52.00",
				"Games in Order:",
				"Catan                                              :       £40.00",
				"Sushi Go!                                          :       £12.00",
				"Total: £52.00",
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
                .ThenInput("5\n")
                .CheckOutputContains([
				"Scrabble added to order",
				"Sell Games To Customer",
				"Order for Unknown Customer: Total = £56.00",
				"Games in Order:",
				"Monopoly                                           :       £34.00",
				"Scrabble                                           :       £22.00",
				"Total: £56.00",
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
				"Order for Unknown Customer: Total = £66.00",
				"Games in Order:",
				"Monopoly                                           :       £34.00",
				"Scrabble                                           :       £22.00",
				"Sushi Go!                                          :       £12.00",
				"3 or more games - £2.00 discount",
				"Total: £66.00",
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
                .ThenInput("7\n")
                .CheckOutputContains(["Please enter member email address."])
                .ThenInput("sterling.grey@example.com\n")
                .CheckOutputContains([
				"Found member Sterling Grey",
				"Sell Games To Customer",
				"Order for Sterling Grey: Total = £62.70",
				"Games in Order:",
				"Monopoly                                           :       £34.00",
				"Scrabble                                           :       £22.00",
				"Sushi Go!                                          :       £12.00",
				"3 or more games - £2.00 discount",
				"Silver member - 5% discount applied to total",
				"Total: £62.70",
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
                .ThenInput("5\n")
                .CheckOutputContains([
				"Scrabble added to order",
				"Sell Games To Customer",
				"Order for Unknown Customer: Total = £62.00",
				"Games in Order:",
				"Catan                                              :       £40.00",
				"Scrabble                                           :       £22.00",
				"Total: £62.00",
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
                .ThenInput("7\n")
                .CheckOutputContains(["Please enter member email address."])
                .ThenInput("test.mctestyface@test.com\n")
                .CheckOutputContains([
				"Found member Testy McTestFace",
				"Sell Games To Customer",
				"Order for Testy McTestFace: Total = £55.80",
				"Games in Order:",
				"Catan                                              :       £40.00",
				"Scrabble                                           :       £22.00",
				"Gold member - 10% discount applied to total",
				"Total: £55.80",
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
				"Order for Testy McTestFace: Total = £90.00",
				"Games in Order:",
				"Catan                                              :       £40.00",
				"Scrabble                                           :       £22.00",
				"Catan                                              :       £40.00",
				"3 or more games - £2.00 discount",
				"Gold member - 10% discount applied to total",
				"Total: £90.00",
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
				"2. Order for Unknown Customer: Total = £37.00",
				"3. Order for Amber Autumn: Total = £52.00",
				"4. Order for Sterling Grey: Total = £62.70",
				"5. Order for Testy McTestFace: Total = £90.00",
				"Please enter a number between 1 and 5 inclusive."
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
				"1. Exit Menu",
				"2. Order for Unknown Customer: Total = £37.00",
				"3. Order for Amber Autumn: Total = £52.00",
				"4. Order for Sterling Grey: Total = £62.70",
				"5. Order for Testy McTestFace: Total = £90.00",
				"Please enter a number between 1 and 5 inclusive."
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
				"1. Exit Menu",
				"2. Order for Unknown Customer: Total = £37.00",
				"3. Order for Amber Autumn: Total = £52.00",
				"4. Order for Sterling Grey: Total = £62.70",
				"5. Order for Testy McTestFace: Total = £90.00",
				"Please enter a number between 1 and 5 inclusive."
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
				"1. Exit Menu",
				"2. Order for Unknown Customer: Total = £37.00",
				"3. Order for Amber Autumn: Total = £52.00",
				"4. Order for Sterling Grey: Total = £62.70",
				"5. Order for Testy McTestFace: Total = £90.00",
				"Please enter a number between 1 and 5 inclusive."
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
				"1. Exit Menu",
				"2. Order for Unknown Customer: Total = £37.00",
				"3. Order for Amber Autumn: Total = £52.00",
				"4. Order for Sterling Grey: Total = £62.70",
				"5. Order for Testy McTestFace: Total = £90.00",
				"Please enter a number between 1 and 5 inclusive."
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
