namespace CapstoneTestProject.TutorialTests
{
	[TestFixture]
	[NonParallelizable]
	internal class TestGroup4_EchoFileMenuTests
    {
        [Test]
        [Category("Enter and Exit Echo Files Menu")]
        public void Test1_TestCanEnterAndExitEchoFilesMenu()
        {
			new TestHelper()
					.GoToEchoFilesMenu()
						.ThenCheckOutputContains(["Echo File Contents", "1. Exit Menu"])
					.ExitFromEchoFilesMenu();
        }

        [Test]
		[Category("Test Invalid Input in Echo Files Menu")]
		public void Test2_InvalidInputInEchoFilesMenu()
        {
            new TestHelper()
                .GoToEchoFilesMenu()
                .TestInvalidMenuInput(1, 4)
				.ExitFromEchoFilesMenu();
		}

        [Test]
		[Category("Test Can Echo Contents of File1")]
		public void Test3_CanEchoFile1()
        {
            new TestHelper()
                .GoToEchoFilesMenu()
                .CheckOutputContains(["Echo File Contents", "2. Echo File: file1.txt"])
                .Input("2\n")
                    .ThenCheckOutputContains(["This is in file 1", "Press enter to continue..."], "Incorrect output when displaying file1.txt")
                    .ThenInput("\n")
					.ThenCheckOutputContains(["Echo File Contents"])
				.ExitFromEchoFilesMenu();
		}

		[Test]
		[Category("Test Can Echo Contents of File2")]
		public void Test4_CanEchoFile2()
        {
			new TestHelper()
				.GoToEchoFilesMenu()
				.CheckOutputContains(["Echo File Contents", "3. Echo File: file2.txt"])
				.Input("3\n")
					.ThenCheckOutputContains(["This\r\nIs In\r\nFile 2", "Press enter to continue..."], "Incorrect output when displaying file2.txt")
					.ThenInput("\n")
					.ThenCheckOutputContains(["Echo File Contents"])
				.ExitFromEchoFilesMenu();
		}

        [Test]
		[Category("Test Can Echo Contents of File3")]
		public void Test5_CanEchoFile3()
        {
			new TestHelper()
				.GoToEchoFilesMenu()
				.CheckOutputContains(["Echo File Contents", "4. Echo File: file3.txt"])
				.Input("4\n")
					.ThenCheckOutputContains(["T\r\nh\r\ni\r\ns\r\n\r\ni\r\ns\r\n\r\ni\r\nn\r\n\r\nf\r\ni\r\nl\r\ne\r\n\r\n3", "Press enter to continue..."], "Incorrect output when displaying file3.txt")
					.ThenInput("\n")
					.ThenCheckOutputContains(["Echo File Contents"])
				.ExitFromEchoFilesMenu();
		}
    }
}
