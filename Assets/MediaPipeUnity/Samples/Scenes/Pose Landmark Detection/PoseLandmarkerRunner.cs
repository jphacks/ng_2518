using System.Collections;
using Mediapipe.Tasks.Vision.PoseLandmarker;
using UnityEngine;
using UnityEngine.Rendering;

namespace Mediapipe.Unity.Sample.PoseLandmarkDetection
{
    public class PoseLandmarkerRunner : VisionTaskApiRunner<PoseLandmarker>
    {
        [SerializeField] private PoseLandmarkerResultAnnotationController _poseLandmarkerResultAnnotationController;
        
        // ▼▼▼ 参照をSquatDetectorとPositionGuideのみにする ▼▼▼
        [SerializeField] public SquatDetector squatDetector;

        private Experimental.TextureFramePool _textureFramePool;
        public readonly PoseLandmarkDetectionConfig config = new PoseLandmarkDetectionConfig();

        public override void Stop()
        {
            base.Stop();
            _textureFramePool?.Dispose();
            _textureFramePool = null;
        }

        protected override IEnumerator Run()
        {
            // 元のシンプルな初期化処理に戻す
            yield return AssetLoader.PrepareAssetAsync(config.ModelPath);
            var options = config.GetPoseLandmarkerOptions(config.RunningMode == Tasks.Vision.Core.RunningMode.LIVE_STREAM ? OnPoseLandmarkDetectionOutput : null);
            taskApi = PoseLandmarker.CreateFromOptions(options, GpuManager.GpuResources);
            
            // ... (以下、元のサンプルコードと同じなので変更不要)
            var imageSource = ImageSourceProvider.ImageSource;
            yield return imageSource.Play();
            if (!imageSource.isPrepared) { yield break; }
            _textureFramePool = new Experimental.TextureFramePool(imageSource.textureWidth, imageSource.textureHeight, TextureFormat.RGBA32, 10);
            screen.Initialize(imageSource);
            SetupAnnotationController(_poseLandmarkerResultAnnotationController, imageSource);
            _poseLandmarkerResultAnnotationController.InitScreen(imageSource.textureWidth, imageSource.textureHeight);
            var transformationOptions = imageSource.GetTransformationOptions();
            var imageProcessingOptions = new Tasks.Vision.Core.ImageProcessingOptions(rotationDegrees: 0);
            AsyncGPUReadbackRequest req = default;
            var waitUntilReqDone = new WaitUntil(() => req.done);
            while (true)
            {
                if (isPaused) { yield return new WaitWhile(() => isPaused); }
                if (!_textureFramePool.TryGetTextureFrame(out var textureFrame)) { yield return new WaitForEndOfFrame(); continue; }
                req = textureFrame.ReadTextureAsync(imageSource.GetCurrentTexture(), transformationOptions.flipHorizontally, transformationOptions.flipVertically);
                yield return waitUntilReqDone;
                if (req.hasError) { continue; }
                var image = textureFrame.BuildCPUImage();
                textureFrame.Release();
                taskApi.DetectAsync(image, GetCurrentTimestampMillisec(), imageProcessingOptions);
            }
        }

        private void OnPoseLandmarkDetectionOutput(PoseLandmarkerResult result, Image image, long timestamp)
        {
            var landmarks = (result.poseLandmarks != null && result.poseLandmarks.Count > 0) ? result.poseLandmarks[0].landmarks : null;
            if (squatDetector != null) { squatDetector.Detect(landmarks); }
            _poseLandmarkerResultAnnotationController.DrawLater(result);
            DisposeAllMasks(result);
        }

        private void DisposeAllMasks(PoseLandmarkerResult result)
        {
            if (result.segmentationMasks != null)
            {
                foreach (var mask in result.segmentationMasks) { mask.Dispose(); }
            }
        }
    }
}