using _441101Capstone.Menus;

namespace CapstoneTestProject.TutorialTests
{
	[TestFixture]
	[NonParallelizable]
	internal class TestGroup1_ConsoleHelpersTests
	{
		[Test]
		[Category("Console Helpers Test Can Get Number In Range")]
		public void GetIntegerInRange_ReturnsValidInput()
		{
			var input = new StringReader("5\n");
			var output = new StringWriter();
			Console.SetIn(input);
			Console.SetOut(output);

			int result = ConsoleHelpers.GetIntegerInRange(1, 10, "Enter a number:");

			Assert.That(result, Is.EqualTo(5));
			StringAssert.Contains("Please enter a number between 1 and 10 inclusive.", output.ToString());
		}

		[Test]
		[Category("Console Helpers Test for Invalid Text then Valid Input")]
		public void GetIntegerInRange_InvalidThenValidInput()
		{
			var input = new StringReader("abc\n7\n");
			var output = new StringWriter();
			Console.SetIn(input);
			Console.SetOut(output);

			int result = ConsoleHelpers.GetIntegerInRange(1, 10, "Enter a number:");

			Assert.That(result, Is.EqualTo(7));
			StringAssert.Contains("abc is not a number", output.ToString());
		}

		[Test]
		[Category("Console Helpers Test for Exception if Min > Max")]
		public void GetIntegerInRange_ThrowsIfMinGreaterThanMax()
		{
			Assert.Throws<Exception>(() =>
			{
				ConsoleHelpers.GetIntegerInRange(10, 1, "Should throw");
			});
		}

		[Test]
		[Category("Console Helpers Test Out of Range Number Then Valid Number")]
		public void GetIntegerInRange_OutOfRangeThenValid()
		{
			var input = new StringReader("20\n3\n");
			var output = new StringWriter();
			Console.SetIn(input);
			Console.SetOut(output);

			int result = ConsoleHelpers.GetIntegerInRange(1, 5, "Enter a number:");

			Assert.That(result, Is.EqualTo(3));
			StringAssert.Contains("20 is not between 1 and 5 inclusive.", output.ToString());
		}

		[Test]
		[Category("Console Helpers Test Correct Selection From Menu")]
		public void GetSelectionFromMenu_ReturnsCorrectIndex()
		{
			var input = new StringReader("2\n");
			var output = new StringWriter();
			Console.SetIn(input);
			Console.SetOut(output);

			var items = new List<string> { "Apple", "Banana", "Cherry" };
			int index = ConsoleHelpers.GetSelectionFromMenu(items, "Pick a fruit:");

			Assert.That(index, Is.EqualTo(1)); // 0-based index
			StringAssert.Contains("1. Apple", output.ToString());
			StringAssert.Contains("2. Banana", output.ToString());
			StringAssert.Contains("3. Cherry", output.ToString());
		}
	}
}
