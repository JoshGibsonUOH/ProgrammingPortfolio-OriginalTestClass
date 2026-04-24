using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CapstoneTestProject.TutorialTests
{
	internal static class HelperTutorialMenuTests
	{
		internal static TestHelper TestInvalidMenuInput(this TestHelper t, int validMinimum, int validMaximum)
		{
			return t.Input($"{validMinimum - 1}\n")
				.ThenCheckOutputContains([$"{validMinimum - 1} is not between {validMinimum} and {validMaximum} inclusive."])
				.Input($"{validMaximum + 1}\n")
				.ThenCheckOutputContains([$"{validMaximum + 1} is not between {validMinimum} and {validMaximum} inclusive."])
				.Input("one\n")
				.ThenCheckOutputContains(["one is not a number."]);
		}
		internal static void ThenCheckExitStartMenu(this TestHelper t)
		{
			t.CheckOutputContains(["1. Exit Menu"], "Exiting start menu")
				.ThenInput("1\n")
				.ThenCheckFinished();
		}

		internal static TestHelper GoToTutorialMenu(this TestHelper t)
		{
			return t.CheckOutputContains(["2. Tutorial Menu"], "Going to tutorial menu")
				.ThenInput("2\n");
		}

		internal static void ExitFromTutorialMenu(this TestHelper t)
		{
			t.ThenInput("1\n")
				.CheckOutputContains(["1. Exit Menu"], "Exiting tutorial menu")
				.ThenInput("1\n")
				.ThenCheckFinished();
		}

		internal static TestHelper GoToSumMenu(this TestHelper t)
		{
			return t.GoToTutorialMenu()
				.ThenCheckOutputContains(["2. Example Menu That Adds Numbers"], "Going to sum menu")
				.ThenInput("2\n");
		}

		internal static void ExitFromSumMenu(this TestHelper t)
		{
			t.ThenInput("1\n")
				.ThenCheckOutputContains(["1. Exit Menu"], "Exiting sum menu")
				.ThenInput("1\n")
				.ExitFromTutorialMenu();

		}

		internal static void ExitFromAddNumbersMenu(this TestHelper t)
		{
			t.ThenInput("1\n")
				.ThenCheckOutputContains(["1. Exit Menu"], "Exiting add numbers menu")
				.ExitFromSumMenu();
		}


		internal static TestHelper GoToEchoFilesMenu(this TestHelper t)
		{
			return t
				.GoToTutorialMenu()
				.ThenCheckOutputContains(["3. Echo File Contents"], "Going to echo files menu")
				.ThenInput("3\n");
		}

		internal static void ExitFromEchoFilesMenu(this TestHelper t)
		{
			t.ThenInput("1\n")
					.ThenCheckOutputContains(["1. Exit Menu"])
					.ThenInput("1\n")
				.ThenCheckOutputContains(["1. Exit Menu"])
				.ThenInput("1\n")
			.ThenCheckFinished();
		}
	}
}
