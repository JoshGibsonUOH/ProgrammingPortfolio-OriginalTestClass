using _441101Capstone.Menus;
using System.Diagnostics;
using System.Reflection;

namespace CapstoneTestProject
{
	internal class TestHelper : IDisposable
	{
		private const int SLEEP_DURATION = 50;

		private Task _program;
		private InteractiveTextReader _input;
		private CapturingTextWriter _output;

		// Save the original standard I/O to restore later
		private TextReader _originalIn;
		private TextWriter _originalOut;

		public bool TaskRunning => !_program.IsCompleted;

		public TestHelper(string description)
		{
			StackTrace stackTrace = new StackTrace();
			// Get the calling method (1 frame up the stack)
			MethodBase? callingMethod = stackTrace.GetFrame(1)?.GetMethod();
			string? callingMethodName = callingMethod?.Name;

			TestContext.WriteLine($"Running test: {callingMethodName}");
			TestContext.WriteLine($"Description: {description}");

			_originalIn = Console.In;
			_originalOut = Console.Out;

			_input = new();
			_output = new();

			Console.SetIn(_input);
			Console.SetOut(_output);

			StartMenu menu = new StartMenu();
			_program = Task.Run(() => menu.Select());
			Thread.Sleep(SLEEP_DURATION);
		}

		public TestHelper() : this ("")
		{}

		public TestHelper Input(string inputString)
		{
			return ThenInput(inputString);
        }

        public TestHelper ThenInput(string inputString)
		{
			TestContext.WriteLine($"INPUT:\n{inputString}");
			_input.AddInput(inputString);
			Thread.Sleep(SLEEP_DURATION);
			return this;
        }

		public TestHelper CheckOutputContains(string[]? outputStrings, string? description = null)
		{
			return ThenCheckOutputContains(outputStrings, description);
        }


        private static string ProcessString(string input)
        {
            string result = input;
            result = result.Trim();
            result = System.Text.RegularExpressions.Regex.Replace(result, @"\s+", " ");
            result = result.ToLowerInvariant();
            return result;
        }

        public TestHelper ThenCheckOutput(string[]? contains = null, string[]? doesNotContain = null, string? description = null)
		{
			if (description != null) { TestContext.WriteLine($"TEST:{description}"); }

			bool result = true;
			string newOutput = _output.GetNewOutput();

			TestContext.WriteLine($"OUTPUT:\n{newOutput}");

			foreach (string output in contains)
			{
				if (newOutput.Contains(output))
				{
					TestContext.WriteLine($"PASS: Output contains \"{output}\"");
				}
				else
				{
					TestContext.WriteLine($"FAIL: Output should contain \"{output}\"");
					result = false;
				}
			}

			if(doesNotContain!=null)
			{
				foreach (string output in doesNotContain)
				{
					if (!newOutput.Contains(output))
					{
						TestContext.WriteLine($"PASS: Output does not contain \"{output}\"");
					}
					else
					{
						TestContext.WriteLine($"FAIL: Output should not contain \"{output}\"");
						result = false;
					}
				}
			}

			Assert.That(result, Is.True);

			return this;
		}

		public TestHelper ThenCheckOutputContains(string[]? outputStrings, string? description = null)
		{
			if (description != null) { TestContext.WriteLine($"TEST:{description}"); }

            bool result = true;
            string newOutput = _output.GetNewOutput();

			TestContext.WriteLine($"OUTPUT:\n{newOutput}");
			
			string processedOutput = ProcessString(newOutput);

            foreach (string output in outputStrings)
            {
				string processedExpectedOutput = ProcessString(output);
                if (processedOutput.Contains(processedExpectedOutput))
                {
					TestContext.WriteLine($"PASS: Output contains \"{processedExpectedOutput}\"");
                }
                else
                {
					TestContext.WriteLine($"FAIL: Output should contain \"{processedExpectedOutput}\"");
                    result = false;
                }
            }

            Assert.That(result, Is.True, description);

            return this;
		}

		public TestHelper Select(string selection)
		{
			return ThenSelect(selection);
		}
		public TestHelper ThenSelect(string selection)
		{
			CheckOutputContains(new string[] { selection });

			// get number from selection string (assumes format "n. description")
			string[] parts = selection.Split('.');
			string numberPart = parts[0].Trim();

			ThenInput(numberPart + "\n");

			return this;
		}

		public void ThenCheckFinished()
		{
            bool completed = _program.Wait(TimeSpan.FromMilliseconds(SLEEP_DURATION));
            Assert.IsTrue(completed && _program.IsCompleted, "Menu did not exit.");
			TestContext.WriteLine("Program Closed Cleanly");
		}

		public void Dispose()
		{
			// Restore standard console streams so tests don't pollute each other
			Console.SetIn(_originalIn);
			Console.SetOut(_originalOut);

			_input.Dispose();
			_output.Dispose();
		}
	}
}
