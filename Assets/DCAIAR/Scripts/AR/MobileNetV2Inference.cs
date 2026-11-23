using System.Collections;
using UnityEngine;
using Unity.InferenceEngine;
using UnityEngine.UI;

public class MobileNetV2Inference : MonoBehaviour

{
    [Header("Model")]
    [SerializeField] private ModelAsset modelAsset;

    [Header("Camera")]
    [SerializeField] private int cameraIndex = 0;
    [SerializeField] private float inferenceInterval = 2f;
    [SerializeField] private RawImage cameraPreview;

    private const int ImageSize = 224;

    private Worker worker;
    private WebCamTexture webcam;
    private bool ready;

    private void Start()
    {
        if (modelAsset == null)
        {
            Debug.LogError("MobileNetV2 model is not assigned.");
            return;
        }

        Model model = ModelLoader.Load(modelAsset);
        worker = new Worker(model, BackendType.GPUCompute);

        Debug.Log("MobileNetV2 loaded successfully.");

        WebCamDevice[] devices = WebCamTexture.devices;

        if (devices.Length == 0)
        {
            Debug.LogError("No camera detected.");
            return;
        }

        webcam = new WebCamTexture(
            devices[Mathf.Clamp(cameraIndex, 0, devices.Length - 1)].name,
            640,
            480
        );

        webcam.Play();
        cameraPreview.texture = webcam;
        StartCoroutine(WaitForCamera());
    }

    private IEnumerator WaitForCamera()
    {
        while (webcam == null || !webcam.didUpdateThisFrame)
            yield return null;

        ready = true;
        Debug.Log("Camera ready. Starting MobileNetV2 inference.");

        while (ready)
        {
            RunInference();
            yield return new WaitForSeconds(inferenceInterval);
        }
    }

    private void RunInference()
    {
        if (webcam == null || !webcam.isPlaying)
            return;

        Color32[] pixels = webcam.GetPixels32();

        int sourceWidth = webcam.width;
        int sourceHeight = webcam.height;

        float scale = 256f /
            Mathf.Min(sourceWidth, sourceHeight);

        int resizedWidth = Mathf.RoundToInt(sourceWidth * scale);
        int resizedHeight = Mathf.RoundToInt(sourceHeight * scale);

        int cropX = (resizedWidth - ImageSize) / 2;
        int cropY = (resizedHeight - ImageSize) / 2;

        float[] inputData = new float[1 * 3 * ImageSize * ImageSize];

        for (int y = 0; y < ImageSize; y++)
        {
            for (int x = 0; x < ImageSize; x++)
            {
                int sourceX = Mathf.Clamp(
                    Mathf.FloorToInt((x + cropX) / scale),
                    0,
                    sourceWidth - 1
                );

                int sourceY = Mathf.Clamp(
                    Mathf.FloorToInt((y + cropY) / scale),
                    0,
                    sourceHeight - 1
                );

                Color32 pixel =
                    pixels[sourceY * sourceWidth + sourceX];

                int index = y * ImageSize + x;

                inputData[index] = pixel.r / 127.5f - 1f;
                inputData[ImageSize * ImageSize + index] =
                    pixel.g / 127.5f - 1f;
                inputData[2 * ImageSize * ImageSize + index] =
                    pixel.b / 127.5f - 1f;
            }
        }

        using Tensor<float> inputTensor = new Tensor<float>(
            new TensorShape(1, 3, ImageSize, ImageSize),
            inputData
        );

        worker.SetInput("pixel_values", inputTensor);
        worker.Schedule();

        Tensor<float> output = worker.PeekOutput(0) as Tensor<float>;

        if (output == null)
        {
            Debug.LogError("Model output is not a float tensor.");
            return;
        }

        using Tensor<float> cpuOutput = output.ReadbackAndClone();

        float[] results = cpuOutput.DownloadToArray();

        Debug.Log(
            $"MobileNetV2 inference successful. " +
            $"Output shape: {cpuOutput.shape}. " +
            $"Output values: {results.Length}"
        );

        PrintTopPredictions(results);
    }

    private void PrintTopPredictions(float[] results)
    {
        int topCount = Mathf.Min(5, results.Length);

        float maxValue = float.NegativeInfinity;

        foreach (float value in results)
            maxValue = Mathf.Max(maxValue, value);

        float expSum = 0f;

        foreach (float value in results)
            expSum += Mathf.Exp(value - maxValue);

        for (int rank = 0; rank < topCount; rank++)
        {
            int bestIndex = -1;
            float bestValue = float.NegativeInfinity;

            for (int i = 0; i < results.Length; i++)
            {
                bool alreadyUsed = false;

                for (int previous = 0; previous < rank; previous++)
                {
                    if (previous == -1)
                        continue;
                }

                if (results[i] > bestValue)
                {
                    bestValue = results[i];
                    bestIndex = i;
                }
            }

            if (bestIndex < 0)
                break;

            float confidence =
                Mathf.Exp(bestValue - maxValue) / expSum;

            Debug.Log(
                $"Prediction {rank + 1}: " +
                $"Class index {bestIndex}, " +
                $"Score {confidence:P2}"
            );

            results[bestIndex] = float.NegativeInfinity;
        }
    }

    private void OnDestroy()
    {
        ready = false;

        if (webcam != null && webcam.isPlaying)
            webcam.Stop();

        worker?.Dispose();
    }
}
