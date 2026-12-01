using StreamWriter.Web.Controllers;
namespace StreamWriter.Web
{
	public class FailingTextGenerator : IDailyChallengeTextGenerator
	{
		private readonly IDailyChallengeTextGenerator _inner;
		private readonly double _failureRatio;
		public FailingTextGenerator(double ratio, IDailyChallengeTextGenerator inner)
		{
			if (ratio < 0 || ratio > 1)
			{
				throw new ArgumentOutOfRangeException(
					nameof(ratio),
					"The ratio must be between 0 and 1");
			}

			_failureRatio = ratio;
			_inner = inner;
		}

		public Task<string> GetText()
		{
			if (Random.Shared.NextDouble() < _failureRatio)
			{
				return Task.FromException<string>(
					new InvalidOperationException("Text generation failed."));
			}

			return _inner.GetText();
		}

	}
}
