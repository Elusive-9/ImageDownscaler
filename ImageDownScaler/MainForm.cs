using System.Diagnostics;
using System.Drawing.Imaging;
using System.Runtime.InteropServices;
using System.Threading;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace ImageDownScaler;

public partial class MainForm : Form
{
    //TODO: Да направя всичката multi-threaded логика по чънкове и cancel бутона. Мога да имам array от всички чънкове.
    static bool cancellationRequested = false;
    static double downscaleFactor = 0.0, targetBmpWidth = 0.0, targetBmpHeight = 0.0;
    static string filePath, elapsedMSG = "Elapsed time to downscale (ms): ";
    static Bitmap bitmap, targetBmp;
    Stopwatch sw;
    class DownscalerWorkerParams
    {
        public int Index { get; set; }
        public byte[] DataBuffer { get; set; }
        public byte[] TargetBuffer { get; set; }
        public int StartRow { get; set; }
        public int EndRow { get; set; }
        public BitmapData Data { get; set; }
        public BitmapData TargetData { get; set; }
    }
    static DownscalerWorkerParams workerParams;
    public MainForm()
    {
        InitializeComponent();
        numericFactor.Minimum = 5;
        numericFactor.Maximum = 95;
        numericFactor.Increment = 5;
        numericCoreCount.Minimum = 2;
        numericCoreCount.Maximum = 16;
        numericCoreCount.Increment = 2;

        SaveImgBtn.Visible = false;
        LinearStartBtn.Visible = false;
        StartMultiDownscaling.Visible = false;
        MultiCancelBtn.Visible = false;
        SaveImgLbl.Visible = false;
        MultiCancelBtn.Visible = false;

        numericFactor.Enabled = false;
        numericCoreCount.Enabled = false;
    }
    private static void RefactorDimensions(double factor)
    {
        targetBmpWidth = bitmap.Width * (factor / 100.0);
        targetBmpHeight = bitmap.Height * (factor / 100.0);
    }
    private void SaveImage(Bitmap image, string filePath)
    {
        string directory = Path.GetDirectoryName(filePath) + "\\resized_" + downscaleFactor.ToString() + "_" + filePath.Split('\\').Last();
        SaveImgLbl.Text = $"Image was saved in: {directory}";
        image.Save(directory, ImageFormat.Jpeg);
    }
    private void OpenDialog(object objParam)
    {
        this.Invoke(() =>
        {
            LinearStartBtn.Visible = false;
            StartMultiDownscaling.Visible = false;
            MultiCancelBtn.Visible = false;
            browseImageBtn.Visible = false;

            numericFactor.Enabled = false;
            numericCoreCount.Enabled = false;
        });

        Image myImage = Image.FromFile(filePath);
        bitmap = myImage as Bitmap;

        this.Invoke(() =>
        {
            LinearStartBtn.Visible = true;
            StartMultiDownscaling.Visible = true;
            browseImageBtn.Visible = true;
            MultiCancelBtn.Visible = true;

            numericFactor.Enabled = true;
            numericCoreCount.Enabled = true;
            browsedImageLbl.Text = "Image loaded from: " + filePath;
        });
    }
    private Bitmap DownScale(Bitmap origBitmap, int width, int height)
    {
        Bitmap targetBmp = new Bitmap(width, height);
        BitmapData data = null, targetData = null;
        Rectangle bmpRect = new Rectangle(0, 0, origBitmap.Width, origBitmap.Height);
        Rectangle targetRect = new Rectangle(0, 0, targetBmp.Width, targetBmp.Height);

        try
        {
            data = origBitmap.LockBits(bmpRect, ImageLockMode.ReadOnly, PixelFormat.Format24bppRgb);
            targetData = targetBmp.LockBits(targetRect, ImageLockMode.WriteOnly, PixelFormat.Format24bppRgb);

            byte[] dataBuffer = new byte[Math.Abs(data.Stride) * data.Height];
            byte[] targetBuffer = new byte[Math.Abs(targetData.Stride) * targetData.Height];

            Marshal.Copy(data.Scan0, dataBuffer, 0, Math.Abs(data.Stride) * data.Height);

            for (int y = 0; y < targetBmp.Height; y++)
            {
                int downscaledY = y * origBitmap.Height / targetBmp.Height;

                for (int x = 0; x < targetBmp.Width; x++)
                {
                    int downscaledX = x * origBitmap.Width / targetBmp.Width;
                    int calculatedDataIndex = downscaledY * data.Stride + downscaledX * 3;
                    int calculatedTargetIndex = y * targetData.Stride + x * 3;

                    targetBuffer[calculatedTargetIndex + 0] = dataBuffer[calculatedDataIndex + 0];
                    targetBuffer[calculatedTargetIndex + 1] = dataBuffer[calculatedDataIndex + 1];
                    targetBuffer[calculatedTargetIndex + 2] = dataBuffer[calculatedDataIndex + 2];
                }
            }

            Marshal.Copy(targetBuffer, 0, targetData.Scan0, Math.Abs(targetData.Stride) * targetData.Height);
        }
        finally
        {
            if (data != null)
                origBitmap.UnlockBits(data);

            if (targetData != null)
                targetBmp.UnlockBits(targetData);
        }

        return targetBmp;
    }
    private void ProcessChunks(object objParam)
    {
        workerParams = (DownscalerWorkerParams)objParam;

        for (int y = workerParams.StartRow; y < workerParams.EndRow; y++)
        {
            if (cancellationRequested)
                break;

            int downscaledY = y * workerParams.Data.Height / workerParams.TargetData.Height;
            int sourceYIndex = downscaledY * workerParams.Data.Stride;
            int targetYIndex = y * workerParams.TargetData.Stride;

            for (int x = 0; x < workerParams.TargetData.Width; x++)
            {
                int downscaledX = x * workerParams.Data.Width / workerParams.TargetData.Width;
                int calculatedDataIndex = sourceYIndex + downscaledX * 3;
                int calculatedTargetIndex = targetYIndex + x * 3;

                workerParams.TargetBuffer[calculatedTargetIndex] = workerParams.DataBuffer[calculatedDataIndex];
                workerParams.TargetBuffer[calculatedTargetIndex + 1] = workerParams.DataBuffer[calculatedDataIndex + 1];
                workerParams.TargetBuffer[calculatedTargetIndex + 2] = workerParams.DataBuffer[calculatedDataIndex + 2];
            }
        }
    }
    private Bitmap DownScaleParallel(Bitmap origBitmap, int width, int height, int chunks)
    {
        Bitmap targetBmp = new Bitmap(width, height);
        Rectangle bmpRect = new Rectangle(0, 0, origBitmap.Width, origBitmap.Height);
        Rectangle targetRect = new Rectangle(0, 0, targetBmp.Width, targetBmp.Height);
        BitmapData data = origBitmap.LockBits(bmpRect, ImageLockMode.ReadOnly, PixelFormat.Format24bppRgb);
        BitmapData targetData = targetBmp.LockBits(targetRect, ImageLockMode.WriteOnly, PixelFormat.Format24bppRgb);

        Thread[] threads = new Thread[chunks];
        int chunkSize = (int)Math.Round(height / chunks * 1.0);
        ManualResetEventSlim makeSignal = new ManualResetEventSlim(false);
        int threadsCompleted = 0;

        try
        {
            byte[] dataBuffer = new byte[Math.Abs(data.Stride) * data.Height];
            byte[] targetBuffer = new byte[Math.Abs(targetData.Stride) * targetData.Height];

            Marshal.Copy(data.Scan0, dataBuffer, 0, dataBuffer.Length);

            for (int i = 0; i < chunks; i++)
            {
                int startRow = i * chunkSize;

                DownscalerWorkerParams threadParams = new DownscalerWorkerParams()
                {
                    Index = i,
                    DataBuffer = dataBuffer,
                    TargetBuffer = targetBuffer,
                    StartRow = startRow,
                    EndRow = startRow + chunkSize,
                    Data = data,
                    TargetData = targetData,
                };

                object lockObject = new object();

                threads[i] = new Thread(() =>
                {
                    ProcessChunks(threadParams);

                    lock (lockObject)
                    {
                        threadsCompleted++;
                        if (threadsCompleted == chunks)
                        {
                            makeSignal.Set();
                        }
                    }
                });

                threads[i].Start();
            }

            makeSignal.Wait();
            Marshal.Copy(targetBuffer, 0, targetData.Scan0, targetBuffer.Length);
        }
        finally
        {
            if (data != null)
                origBitmap.UnlockBits(data);

            if (targetData != null)
                targetBmp.UnlockBits(targetData);
        }

        return targetBmp;
    }
    private void SetButtonStates(bool state = false, bool multithreadedUsage = false)
    {
        if (state)
        {
            progressBar1.Style = ProgressBarStyle.Blocks;

            browseImageBtn.Visible = true;
            LinearStartBtn.Visible = true;
            StartMultiDownscaling.Visible = true;
            SaveImgBtn.Visible = true;

            numericFactor.Enabled = true;
            numericCoreCount.Enabled = true;
            if (!multithreadedUsage)
                MultiCancelBtn.Visible = false;
            else
                MultiCancelBtn.Visible = true;
        }
        else
        {
            progressBar1.Style = ProgressBarStyle.Marquee;

            browseImageBtn.Visible = false;
            LinearStartBtn.Visible = false;
            StartMultiDownscaling.Visible = false;
            SaveImgBtn.Visible = false;
            SaveImgLbl.Visible = false;

            numericFactor.Enabled = false;
            numericCoreCount.Enabled = false;
            if (!multithreadedUsage)
                MultiCancelBtn.Visible = true;
            else
                MultiCancelBtn.Visible = false;
        }
    }
    private void LinearDownscale()
    {
        this.Invoke(() =>
        {
            SetButtonStates();
            MultiCancelBtn.Visible = false;
            LinearElapsedLbl.Text = elapsedMSG;
        });

        sw = Stopwatch.StartNew();
        targetBmp = DownScale(bitmap, (int)targetBmpWidth, (int)targetBmpHeight);
        sw.Stop();

        this.Invoke(() =>
        {
            SetButtonStates(true);
            string elapsed = elapsedMSG + $" {sw.ElapsedMilliseconds}";
            LinearElapsedLbl.Text = elapsed;
        });
    }
    private void ParallelWorker()
    {
        this.Invoke(() =>
        {
            SetButtonStates();
            MultiElapsedLbl.Text = elapsedMSG;
        });

        sw = Stopwatch.StartNew();
        targetBmp = DownScaleParallel(bitmap, (int)targetBmpWidth, (int)targetBmpHeight, (int)numericCoreCount.Value);
        sw.Stop();

        this.Invoke(() =>
        {
            SetButtonStates(true);
            if (cancellationRequested)
            {
                SaveImgBtn.Visible = false;
                cancellationRequested = false;
            }
            else
            {
                string elapsed = elapsedMSG + $" {sw.ElapsedMilliseconds}";
                MultiElapsedLbl.Text = elapsed;
            }
        });
    }
    private void browseImageBtn_Click(object sender, EventArgs e)
    {
        if (openFileDialog1.ShowDialog() is not DialogResult.OK)
        {
            return;
        }

        filePath = openFileDialog1.FileName;
        Thread thread = new Thread(OpenDialog);
        thread.Start(filePath);
    }
    private void LinearStartBtn_Click(object sender, EventArgs e)
    {
        downscaleFactor = (double)numericFactor.Value;
        RefactorDimensions(downscaleFactor);

        Thread thread = new Thread(LinearDownscale);
        thread.Start();
    }
    private void StartMultiDownscaling_Click(object sender, EventArgs e)
    {
        downscaleFactor = (double)numericFactor.Value;
        RefactorDimensions(downscaleFactor);
        MultiCancelBtn.Visible = true;

        Thread thread = new Thread(ParallelWorker);
        thread.Start();
    }
    private void MultiCancelBtn_Click(object sender, EventArgs e)
    {
        cancellationRequested = true;
        MultiCancelBtn.Visible = false;
    }
    private void SaveImgBtn_Click(object sender, EventArgs e)
    {
        SaveImage(targetBmp, filePath);
        SaveImgBtn.Visible = false;
        SaveImgLbl.Visible = true;
    }


    private void groupBox3_Enter(object sender, EventArgs e)
    {

    }
    private void progressBar1_Click(object sender, EventArgs e)
    {

    }
    private void MainForm_Load(object sender, EventArgs e)
    {

    }
    private void MultiElapsedLbl_Click(object sender, EventArgs e)
    {

    }
}