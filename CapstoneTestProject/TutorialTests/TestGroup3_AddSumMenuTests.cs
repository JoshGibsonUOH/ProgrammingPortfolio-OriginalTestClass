namespace CapstoneTestProject.TutorialTests
{
	[TestFixture]
	[NonParallelizable]
	internal class TestGroup3_AddSumMenuTests
    {
        [Test]
        [Category("Test Can Enter and Exit Sum Menu")]
        public void Test1_CanEnterAndExitSumMenu()
        {
            new TestHelper()
                .GoToTutorialMenu()
                .ThenCheckOutputContains([""])
                .ExitFromTutorialMenu();
        }

        [Test]
		[Category("Test For Invalid Input in Sum Menu")]
		public void Test2_InvalidInputInSumMenu()
		{
            new TestHelper()
                .GoToSumMenu()
                .TestInvalidMenuInput(1, 4)
                .ExitFromSumMenu();
		}

        [Test]
        [Category("Test For Invalid Input in Add Numbers 1 To 10")]
        public void Test3_InvalidInputInAddNumbers1To10()
        {
            new TestHelper()
                .GoToSumMenu()
                .ThenCheckOutputContains(["2. Get Number In Range 1 to 10"])
                .ThenInput("2\n")
                .TestInvalidMenuInput(1, 10)
                .ExitFromSumMenu();
		}

		[Test]
		[Category("Test Can Add Numbers 1 To 10")]
		public void Test4_CanAddNumbers1To10()
        {
            new TestHelper()
                .GoToSumMenu()
                .ThenCheckOutputContains(["2. Get Number In Range 1 to 10"])
                .ThenInput("2\n")
                .ThenCheckOutputContains(["Enter number to add", "Please enter a number between 1 and 10 inclusive."])
                .ThenInput("1\n")
                .ThenCheckOutputContains(["Current Sum: 1", "2. Get Number In Range 1 to 10"])
                .ThenInput("2\n")
                .ThenCheckOutputContains(["Enter number to add", "Please enter a number between 1 and 10 inclusive."])
                .ThenInput("9\n")
                .ThenCheckOutputContains(["Current Sum: 10"])
                .ExitFromSumMenu();
		}

        [Test]
		[Category("Test For Invalid Input in Numbers 21 To 30")]
		public void Test5_InvalidInputAddNumbers21To30()
        {
			new TestHelper()
                .GoToSumMenu()
                .ThenCheckOutputContains(["3. Get Number In Range 21 to 30"])
                .ThenInput("3\n")
                .TestInvalidMenuInput(21, 30)
                .ThenInput("21\n")
				.ExitFromSumMenu();
		}

        [Test]
		[Category("Test Can Add Numbers 21 To 30")]
		public void Test6_CanAddNumbers21To30()
        {
            new TestHelper()
                .GoToSumMenu()
				.ThenCheckOutputContains(["3. Get Number In Range 21 to 30"], "Test can enter Sum Numbers menu")
                .ThenInput("3\n")
                .ThenCheckOutputContains(["Enter number to add", "Please enter a number between 21 and 30 inclusive."])
                .ThenInput("21\n")
                .ThenCheckOutputContains(["Current Sum: 21", "3. Get Number In Range 21 to 30"])
                .ThenInput("3\n")
                .ThenCheckOutputContains(["Enter number to add", "Please enter a number between 21 and 30 inclusive."])
                .ThenInput("30\n")
                .ThenCheckOutputContains(["Current Sum: 51"])
				.ExitFromSumMenu();
		}

        [Test]
		[Category("Test For Invalid Input in Numbers 100 To 150")]
		public void Test7_InvalidInputAndNumbers100To150()
        {
			new TestHelper()
				.GoToSumMenu()
				.ThenCheckOutputContains(["4. Get Number In Range 100 to 150"])
				.ThenInput("4\n")
				.TestInvalidMenuInput(100, 150)
                .ThenInput("100\n")
                .ExitFromSumMenu();
		}

        [Test]
        [Category("Test Can Add Numbers 100 To 150")]
        public void Test8_CanAddNumbers100To150()
        {
            new TestHelper()
                .GoToSumMenu()
                .ThenCheckOutput(contains: [  "Current Sum: 0",
                                            "1. Exit Menu",
                                            "2. Get Number In Range 1 to 10",
                                            "3. Get Number In Range 21 to 30",
                                            "4. Get Number In Range 100 to 150"], description: "Test can enter Sum Numbers menu")
                .ThenInput("4\n")
                .ThenCheckOutputContains(["Enter number to add", "Please enter a number between 100 and 150 inclusive."])
                .ThenInput("99\n")
                .ThenCheckOutputContains(["99 is not between 100 and 150 inclusive.", "Enter number to add", "Please enter a number between 100 and 150 inclusive."])
                .ThenInput("151\n")
                .ThenCheckOutputContains(["151 is not between 100 and 150 inclusive.", "Enter number to add", "Please enter a number between 100 and 150 inclusive."])
                .ThenInput("100\n")
                .ThenCheckOutputContains(["Current Sum: 100"])
                .ThenInput("4\n")
                .ThenCheckOutputContains(["Enter number to add", "Please enter a number between 100 and 150 inclusive."])
                .ThenInput("150\n")
                .ThenCheckOutputContains(["Current Sum: 250"])
                .ExitFromSumMenu();
		}

		[Test]
		[Category("Test Sum Resets On Menu Exit and ReEnter")]
		public void Test9_SumResetsOnMenuExitAndReEnter()
        {
            new TestHelper()
                .GoToSumMenu()
                .ThenCheckOutputContains([  "Current Sum: 0",
                                            "1. Exit Menu",
                                            "2. Get Number In Range 1 to 10",
                                            "3. Get Number In Range 21 to 30",
                                            "4. Get Number In Range 100 to 150"], "Test can enter Sum Numbers menu")
                .ThenInput("2\n")
                .ThenCheckOutputContains(["Enter number to add", "Please enter a number between 1 and 10 inclusive."])
                .ThenInput("5\n")
                .ThenCheckOutputContains(["Current Sum: 5"])
                .ThenInput("2\n")
                .ThenCheckOutputContains(["Enter number to add", "Please enter a number between 1 and 10 inclusive."])
                .ThenInput("7\n")
                .ThenCheckOutputContains(["Current Sum: 12"])
                .ThenInput("1\n")
                .ThenInput("2\n")
                .ThenCheckOutputContains(["Current Sum: 0"])
                .ExitFromSumMenu();
		}

		[Test]
		[Category("Test Can Add Numbers From All Ranges")]
		public void Test10_CanAddNumbersFromAllRanges()
		{
            new TestHelper()
                .GoToSumMenu()
                .ThenCheckOutputContains([  "Current Sum: 0",
                                            "2. Get Number In Range 1 to 10"], "Test can enter Sum Numbers menu")
                .ThenInput("2\n")
                .ThenCheckOutputContains(["Enter number to add", "Please enter a number between 1 and 10 inclusive."])
                .ThenInput("5\n")
                .ThenCheckOutputContains(["Current Sum: 5", "3. Get Number In Range 21 to 30"])
                .ThenInput("3\n")
                .ThenInput("25\n")
                .ThenCheckOutputContains(["Current Sum: 30", "4. Get Number In Range 100 to 150"])
                .ThenInput("4\n")
                .ThenInput("125\n")
                .ThenCheckOutputContains(["Current Sum: 155"])
			.ExitFromSumMenu();
		}
	}
}

