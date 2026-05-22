using System.Collections;
using System.Collections.Generic;

namespace BD2MOD
{
    /// <summary>
    /// Generic batch processor để xử lý objects theo batches
    /// Tránh UI freeze và distribute work across frames
    /// </summary>
    public static class BatchProcessor
    {
        /// <summary>
        /// Xử lý danh sách objects theo batches, yield mỗi batch để tránh lag
        /// </summary>
        /// <typeparam name="T">Type của objects</typeparam>
        /// <param name="objects">Danh sách objects cần xử lý</param>
        /// <param name="batchSize">Số objects xử lý per frame</param>
        /// <param name="processAction">Action thực hiện trên mỗi object</param>
        /// <param name="onComplete">Callback khi hoàn thành (số lượng đã xử lý)</param>
        public static IEnumerator ProcessInBatches<T>(
            IEnumerable<T> objects,
            int batchSize,
            System.Action<T> processAction,
            System.Action<int> onComplete = null)
        {
            int processedCount = 0;
            int currentBatchCount = 0;

            foreach (var obj in objects)
            {
                if (obj != null)
                {
                    processAction(obj);
                    processedCount++;
                    currentBatchCount++;

                    // Yield sau mỗi batch để tránh lag
                    if (currentBatchCount >= batchSize)
                    {
                        currentBatchCount = 0;
                        yield return null;
                    }
                }
            }

            onComplete?.Invoke(processedCount);
        }

        /// <summary>
        /// Xử lý danh sách objects theo batches với validation
        /// </summary>
        public static IEnumerator ProcessValidObjectsInBatches<T>(
            IEnumerable<T> objects,
            int batchSize,
            System.Action<T> processAction,
            System.Predicate<T> isValid,
            System.Action<int> onComplete = null)
        {
            int processedCount = 0;
            int currentBatchCount = 0;

            foreach (var obj in objects)
            {
                if (obj != null && isValid(obj))
                {
                    processAction(obj);
                    processedCount++;
                    currentBatchCount++;

                    if (currentBatchCount >= batchSize)
                    {
                        currentBatchCount = 0;
                        yield return null;
                    }
                }
            }

            onComplete?.Invoke(processedCount);
        }

        /// <summary>
        /// Xử lý danh sách với progress callback
        /// </summary>
        public static IEnumerator ProcessWithProgress<T>(
            IList<T> objects,
            int batchSize,
            System.Action<T> processAction,
            System.Action<float> onProgress,
            System.Action<int> onComplete = null)
        {
            int total = objects.Count;
            int processedCount = 0;
            int currentBatchCount = 0;

            for (int i = 0; i < total; i++)
            {
                var obj = objects[i];
                if (obj != null)
                {
                    processAction(obj);
                    processedCount++;
                    currentBatchCount++;

                    // Update progress
                    onProgress?.Invoke((float)processedCount / total);

                    if (currentBatchCount >= batchSize)
                    {
                        currentBatchCount = 0;
                        yield return null;
                    }
                }
            }

            onComplete?.Invoke(processedCount);
        }
    }
}
