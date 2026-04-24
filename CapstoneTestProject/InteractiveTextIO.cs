using System.Collections.Concurrent;
using System.Text;

namespace CapstoneTestProject
{
	public class InteractiveTextReader : TextReader
	{
		private readonly BlockingCollection<char> _inputQueue = new();

		public void AddInput(string input)
		{
			foreach (var c in input)
				_inputQueue.Add(c);
		}

		public override int Read()
		{
			return _inputQueue.Take();
		}

		public override string ReadLine()
		{
			var sb = new StringBuilder();
			int ch;
			while ((ch = Read()) != '\n' && ch != -1)
			{
				if (ch != '\r') sb.Append((char)ch);
			}
			return sb.ToString();
		}
	}

	public class CapturingTextWriter : TextWriter
	{
		private readonly StringBuilder _output = new();
		public override Encoding Encoding => Encoding.UTF8;

		private int currentOutputLength = 0;

		public string GetNewOutput()
		{
			string currentOutput = GetOutput();
			string newOutput = currentOutput.Substring(currentOutputLength);
			currentOutputLength = currentOutput.Length;
			return newOutput;
		}

		public override void Write(char value)
		{
			_output.Append(value);
		}

		public string GetOutput() => _output.ToString();
	}
}