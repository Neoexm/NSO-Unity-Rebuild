namespace ngov3
{
	public struct StatusDiff
	{
		public StatusType statusType;

		public int delta;

		public StatusDiff(StatusType type, int diff)
		{
			statusType = type;
			delta = diff;
		}
	}
}
