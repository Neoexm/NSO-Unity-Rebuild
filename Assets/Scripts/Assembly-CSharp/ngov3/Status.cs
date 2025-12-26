using System;
using UniRx;

namespace ngov3
{
	[Serializable]
	public struct Status
	{
		public StatusType statusType;

		public ReactiveProperty<int> currentValue;

		public ReactiveProperty<int> todaysDelta;

		public ReactiveProperty<int> delta;

		public ReactiveProperty<int> maxValue;

		public int minValue;

		public bool dispAsPercent;

		public Status(StatusType type, int startValue, int max, int min = 0, bool dispAsPercent = false)
		{
			statusType = type;
			currentValue = new ReactiveProperty<int>(startValue);
			todaysDelta = new ReactiveProperty<int>(0);
			delta = new ReactiveProperty<int>(0);
			maxValue = new ReactiveProperty<int>(max);
			minValue = min;
			this.dispAsPercent = dispAsPercent;
		}
	}
}
