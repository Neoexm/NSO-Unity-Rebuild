using UniRx;
using UnityEngine;
using UnityEngine.EventSystems;

namespace ngov3
{
	[RequireComponent(typeof(RectSizeChangerFromCursorPostion))]
	[RequireComponent(typeof(RectSizeSyncSpriteRendererSizeExtensions))]
	public class ScalableObject2D : MovableObject2D
	{
		public int _firstWidth = 600;

		public int _firstHeight = 600;

		public const float MINHEIGHT = 60f;

		public const float MINWIDTH = 120f;

		[SerializeField]
		protected DraggableObject _leftBottomPoint;

		[SerializeField]
		protected DraggableObject _rightBottomPoint;

		[SerializeField]
		protected DraggableObject _rightTopPoint;

		[SerializeField]
		protected DraggableObject _leftTopPoint;

		[SerializeField]
		protected DraggableObject _BottomEdge;

		[SerializeField]
		protected DraggableObject _RightEdge;

		[SerializeField]
		protected DraggableObject _LeftEdge;

		[SerializeField]
		protected DraggableObject _TopEdge;

		protected override void Awake()
		{
			base.Awake();
			RectSizeChangerFromCursorPostion rectSizeChangerFromCursorPostion = GetComponent<RectSizeChangerFromCursorPostion>();
			rect.sizeDelta = new Vector2(_firstWidth, _firstHeight);
			
			// Setup merged observable for end drag if all points are available
			var endDragObservable = Observable.Empty<Unit>();
			if (_leftBottomPoint != null) endDragObservable = endDragObservable.Merge(_leftBottomPoint.OnEndDragAsObservable2D.Select(_ => Unit.Default));
			if (_rightBottomPoint != null) endDragObservable = endDragObservable.Merge(_rightBottomPoint.OnEndDragAsObservable2D.Select(_ => Unit.Default));
			if (_rightTopPoint != null) endDragObservable = endDragObservable.Merge(_rightTopPoint.OnEndDragAsObservable2D.Select(_ => Unit.Default));
			if (_leftTopPoint != null) endDragObservable = endDragObservable.Merge(_leftTopPoint.OnEndDragAsObservable2D.Select(_ => Unit.Default));
			if (_BottomEdge != null) endDragObservable = endDragObservable.Merge(_BottomEdge.OnEndDragAsObservable2D.Select(_ => Unit.Default));
			if (_RightEdge != null) endDragObservable = endDragObservable.Merge(_RightEdge.OnEndDragAsObservable2D.Select(_ => Unit.Default));
			if (_LeftEdge != null) endDragObservable = endDragObservable.Merge(_LeftEdge.OnEndDragAsObservable2D.Select(_ => Unit.Default));
			if (_TopEdge != null) endDragObservable = endDragObservable.Merge(_TopEdge.OnEndDragAsObservable2D.Select(_ => Unit.Default));
			
			endDragObservable.Subscribe(delegate
			{
				rectSizeChangerFromCursorPostion.RestCursorPostion();
			}).AddTo(this);

			if (_BottomEdge != null)
			{
				(from _ in _BottomEdge.OnBeginDragAsObservable2D.SelectMany(_BottomEdge.OnDragAsObservable2D).TakeUntil(_BottomEdge.OnEndDragAsObservable2D).TakeWhile((PointerEventData e) => _BottomEdge)
					select SingletonMonoBehaviour<CursorManager>.Instance.CursorPosition).RepeatUntilDestroy(this).Subscribe(delegate(Vector3 p)
				{
					rectSizeChangerFromCursorPostion.ChageRectSizeFromCursorPostion(p, RectSizeSyncPivot.TOP);
				}).AddTo(_BottomEdge);
			}

			if (_TopEdge != null)
			{
				(from _ in _TopEdge.OnBeginDragAsObservable2D.SelectMany(_TopEdge.OnDragAsObservable2D).TakeUntil(_TopEdge.OnEndDragAsObservable2D).TakeWhile((PointerEventData e) => _TopEdge)
					select SingletonMonoBehaviour<CursorManager>.Instance.CursorPosition).RepeatUntilDestroy(this).Subscribe(delegate(Vector3 p)
				{
					rectSizeChangerFromCursorPostion.ChageRectSizeFromCursorPostion(p, RectSizeSyncPivot.BOTTOM);
				}).AddTo(_TopEdge);
			}

			if (_RightEdge != null)
			{
				(from _ in _RightEdge.OnBeginDragAsObservable2D.SelectMany(_RightEdge.OnDragAsObservable2D).TakeUntil(_RightEdge.OnEndDragAsObservable2D).TakeWhile((PointerEventData e) => _RightEdge)
					select SingletonMonoBehaviour<CursorManager>.Instance.CursorPosition).RepeatUntilDestroy(this).Subscribe(delegate(Vector3 p)
				{
					rectSizeChangerFromCursorPostion.ChageRectSizeFromCursorPostion(p, RectSizeSyncPivot.LEFT);
				}).AddTo(_RightEdge);
			}

			if (_LeftEdge != null)
			{
				(from _ in _LeftEdge.OnBeginDragAsObservable2D.SelectMany(_LeftEdge.OnDragAsObservable2D).TakeUntil(_LeftEdge.OnEndDragAsObservable2D).TakeWhile((PointerEventData e) => _LeftEdge)
					select SingletonMonoBehaviour<CursorManager>.Instance.CursorPosition).RepeatUntilDestroy(this).Subscribe(delegate(Vector3 p)
				{
					rectSizeChangerFromCursorPostion.ChageRectSizeFromCursorPostion(p, RectSizeSyncPivot.RIGHT);
				}).AddTo(_LeftEdge);
			}

			if (_rightBottomPoint != null)
			{
				(from _ in _rightBottomPoint.OnBeginDragAsObservable2D.SelectMany(_rightBottomPoint.OnDragAsObservable2D).TakeUntil(_rightBottomPoint.OnEndDragAsObservable2D).TakeWhile((PointerEventData e) => _rightBottomPoint)
					select SingletonMonoBehaviour<CursorManager>.Instance.CursorPosition).RepeatUntilDestroy(this).Subscribe(delegate(Vector3 p)
				{
					rectSizeChangerFromCursorPostion.ChageRectSizeFromCursorPostion(p, RectSizeSyncPivot.TOP_LEFT);
				}).AddTo(_rightBottomPoint);
			}

			if (_leftBottomPoint != null)
			{
				(from _ in _leftBottomPoint.OnBeginDragAsObservable2D.SelectMany(_leftBottomPoint.OnDragAsObservable2D).TakeUntil(_leftBottomPoint.OnEndDragAsObservable2D).TakeWhile((PointerEventData e) => _leftBottomPoint)
					select SingletonMonoBehaviour<CursorManager>.Instance.CursorPosition).RepeatUntilDestroy(this).Subscribe(delegate(Vector3 p)
				{
					rectSizeChangerFromCursorPostion.ChageRectSizeFromCursorPostion(p, RectSizeSyncPivot.TOP_RIGHT);
				}).AddTo(_leftBottomPoint);
			}

			if (_rightTopPoint != null)
			{
				(from _ in _rightTopPoint.OnBeginDragAsObservable2D.SelectMany(_rightTopPoint.OnDragAsObservable2D).TakeUntil(_rightTopPoint.OnEndDragAsObservable2D).TakeWhile((PointerEventData e) => _rightTopPoint)
					select SingletonMonoBehaviour<CursorManager>.Instance.CursorPosition).RepeatUntilDestroy(this).Subscribe(delegate(Vector3 p)
				{
					rectSizeChangerFromCursorPostion.ChageRectSizeFromCursorPostion(p, RectSizeSyncPivot.BOTTOM_LEFT);
				}).AddTo(_rightTopPoint);
			}

			if (_leftTopPoint != null)
			{
				(from _ in _leftTopPoint.OnBeginDragAsObservable2D.SelectMany(_leftTopPoint.OnDragAsObservable2D).TakeUntil(_leftTopPoint.OnEndDragAsObservable2D).TakeWhile((PointerEventData e) => _leftTopPoint)
					select SingletonMonoBehaviour<CursorManager>.Instance.CursorPosition).RepeatUntilDestroy(this).Subscribe(delegate(Vector3 p)
				{
					rectSizeChangerFromCursorPostion.ChageRectSizeFromCursorPostion(p, RectSizeSyncPivot.BOTTOM_RIGHT);
				}).AddTo(_leftTopPoint);
			}
		}
	}
}
