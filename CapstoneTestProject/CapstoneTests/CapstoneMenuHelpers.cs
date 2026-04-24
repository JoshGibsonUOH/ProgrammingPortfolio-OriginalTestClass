using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CapstoneTestProject.CapstoneTests
{
	internal static class CapstoneMenuHelpers
	{
		internal static void ThenExitApplication(this TestHelper t)
		{
			while(t.TaskRunning)
			{
				t.Input("1\n");
			}
			t.ThenCheckFinished();
		}

		internal static TestHelper GoToCapstoneMenu(this TestHelper t)
		{
			return t.CheckOutputContains(["3. Capstone Menu"], "Going to capstone menu")
				.ThenInput("3\n");
		}

		internal static void ExitFromCapstoneMenu(this TestHelper t)
		{
			t.ThenInput("1\n")
				.ThenCheckExitStartMenu();
		}

		internal static TestHelper GoToEmptyShop(this TestHelper t)
		{
			return t.GoToCapstoneMenu()
				.ThenCheckOutputContains(["2. Empty Shop"], "Entering Empty Shop")
				.ThenInput("2\n");

		}

		internal static TestHelper StockEmptyShopWithQuantityOfEachGame(this TestHelper t, int quantity)
		{
			return t.GoToEmptyShop()
			.ThenInput("3\n")
			.ThenInput("2\n")
			.ThenInput("2\n")
			.ThenInput($"{quantity}\n")
			.ThenInput("3\n")
			.ThenInput($"{quantity}\n")
			.ThenInput("4\n")
			.ThenInput($"{quantity}\n")
			.ThenInput("5\n")
			.ThenInput($"{quantity}\n")
			.ThenInput("6\n")
			.ThenInput($"{quantity}\n")
			.ThenInput("7\n")
			.ThenInput("1\n")
			.ThenInput("2\n")
			.ThenCheckOutputContains([$"{quantity * 5} Games in Stock.",
			"1. Exit Menu",
			$"2. Catan                                                    {quantity}      £150.00",
			$"3. Chess                                                    {quantity}      £150.00",
			$"4. Monopoly                                                 {quantity}      £150.00",
			$"5. Scrabble                                                 {quantity}      £150.00",
			$"6. Sushi Go!                                                {quantity}      £150.00"])
			.ThenInput("1\n");
		}

		internal static TestHelper GoToDefaultShop(this TestHelper t)
		{
			return t.GoToCapstoneMenu()
				.ThenCheckOutputContains(["3. Default Shop"], "Entering Default Shop")
				.ThenInput("3\n");
		}

		internal static TestHelper GoToAndrewsMeeplesCafe(this TestHelper t)
		{
			return t.GoToCapstoneMenu()
				.ThenCheckOutputContains(["4. Load Shop From AndrewsMeeplesCafe.txt"])
				.ThenInput("4\n");
		}
		internal static TestHelper GoToBritneysDiceAndDrinks(this TestHelper t)
		{
			return t.GoToCapstoneMenu()
				.ThenCheckOutputContains(["5. Load Shop From BritneysDiceAndDrinks.txt"])
				.ThenInput("5\n");
		}

		internal static TestHelper GoToCarolsTabletopTavern(this TestHelper t)
		{
			return t.GoToCapstoneMenu()
				.ThenCheckOutputContains(["6. Load Shop From CarolsTabletopTavern.txt"])
				.ThenInput("6\n");
		}

		internal static void ExitFromShopMenu(this TestHelper t)
		{
			t.Input("1\n")
				.ExitFromCapstoneMenu();
		}

		internal static void ThenCheckExitStartMenu(this TestHelper t)
		{
			t.CheckOutputContains(["1. Exit Menu"], "Exiting start menu")
				.ThenInput("1\n")
				.ThenCheckFinished();
		}
	}
}
