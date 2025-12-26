using System.Threading;
using Cysharp.Threading.Tasks;
using NGO;

namespace ngov3
{
	public class Action_OkusuriDaypassModerate : NgoEvent
	{
		protected override void Awake()
		{
			base.Awake();
		}

		public override async UniTask startEvent(CancellationToken cancellationToken = default(CancellationToken))
		{
			base.startEvent(cancellationToken);
			SingletonMonoBehaviour<WebCamManager>.Instance.PlayAnim(SingletonMonoBehaviour<EventManager>.Instance.PlatformDiffAnimationMaster.GetAnimationNameFromKey(PlatformDiffAnimationKey.DAYPASS));
			await NgoEvent.DelaySkippable(Constants.MIDDLE);
			SingletonMonoBehaviour<PoketterManager>.Instance.AddQueueWithKusoreps(TweetFetcher.CommandTweet(CommandType.Kusuri_shohou_normal, CommandResult.success));
			endEvent();
		}
	}
}
