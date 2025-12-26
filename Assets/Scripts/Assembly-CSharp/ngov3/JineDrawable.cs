namespace ngov3
{
	public struct JineDrawable
	{
		public JineUserType JineUserType;

		public string BodyJp;

		public string BodyEn;

		public string BodyCn;

		public string BodyKo;

		public string BodyTw;

		public string BodyVn;

		public string BodyFr;

		public string BodyIt;

		public string BodyGe;

		public string BodySp;

		public string BodyRu;

		public string ImageId;

		public StampType StampType;

		public int Day;

		public int kidokumillisecond;

		public bool isAmeHead;

		public JineDrawable(JineUserType jineUserType, string bodyJp, string bodyEn, string bodyCn, string bodyKo, string bodyTw, string bodyVn, string bodyFr, string bodyIt, string bodyGe, string bodySp, string bodyRu, string imageId, StampType stampType, bool isAmeHead = false, int day = 0, int kidokumillisecond = 1000)
		{
			JineUserType = jineUserType;
			BodyJp = bodyJp;
			BodyEn = bodyEn;
			BodyCn = bodyCn;
			BodyKo = bodyKo;
			BodyTw = bodyTw;
			BodyVn = bodyVn;
			BodyFr = bodyFr;
			BodyIt = bodyIt;
			BodyGe = bodyGe;
			BodySp = bodySp;
			BodyRu = bodyRu;
			ImageId = imageId;
			StampType = stampType;
			this.isAmeHead = isAmeHead;
			Day = day;
			this.kidokumillisecond = kidokumillisecond;
		}
	}
}
