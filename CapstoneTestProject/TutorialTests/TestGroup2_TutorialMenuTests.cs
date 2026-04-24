namespace CapstoneTestProject.TutorialTests
{
	[TestFixture]
	[NonParallelizable]
	internal class TestGroup2_TutorialMenuTests
	{
		[Test]
		[Category("Test Can Enter and Exit Start Menu")]
		public void Test1_CanEnterAndExitStartMenu()
		{
			new TestHelper()
			.CheckOutputContains(["Capstone Start Menu", "1. Exit Menu"], "Test start menu is available")
				.ThenInput("1\n")
				.ThenCheckFinished();
		}

		[Test]
		[Category("Test For Invalid Input in Start Menu")]
		public void Test2_InvalidInputInStartMenu()
		{
			new TestHelper()
				.TestInvalidMenuInput(1, 3)
				.ThenInput("1\n")
				.ThenCheckFinished();
		}

		[Test]
		[Category("Test Can Enter and Exit Tutorial Menu")]
		public void Test3_CanEnterAndExitTutorialMenu()
		{
			new TestHelper()
			.CheckOutputContains(["Capstone Start Menu", "2. Tutorial Menu"], "Test tutorial menu is available")
				.ThenInput("2\n")
				.ThenCheckOutputContains(["1. Exit Menu", "2. Example Menu That Adds Numbers", "3. Echo File Contents"], "Test can enter tutorial menu")
				.ThenInput("1\n")
				.ThenCheckOutputContains(["Capstone Start Menu", "1. Exit Menu", "2. Tutorial Menu"], "Test can exit tutorial menu")
				.ThenInput("1\n")
				.ThenCheckFinished();
		}

        [Test]
		[Category("Test For Invalid Input in Tutorial Menu")]
		public void Test4_InvalidInputInTutorialMenu()
        {
			new TestHelper()
			.GoToTutorialMenu()
			.TestInvalidMenuInput(1, 3)
			.ExitFromTutorialMenu();
		}
    }
}
