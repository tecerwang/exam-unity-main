using System;
using System.Collections;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using UnityEngine;
using Random = UnityEngine.Random;

/**
**该题目校招岗位可以不作答，社招需要作答。**

按照要求在 {@link Q3.onStartBtnClick} 中编写一段异步任务处理逻辑，具体执行步骤如下：
1. 调用 {@link Q3.loadConfig} 加载配置文件，获取资源列表
2. 根据资源列表调用 {@link Q3.loadFile} 加载资源文件
3. 资源列表中的所有文件加载完毕后，调用 {@link Q3.initSystem} 进行系统初始化
4. 系统初始化完成后，打印日志

附加要求
1. 加载文件时，需要做并发控制，最多并发 3 个文件
2. 加载文件时，需要添加超时控制，超时时间为 3 秒
3. 加载文件失败时，需要对单文件做 backoff retry 处理，重试次数为 3 次
4. 对错误进行捕获并打印输出
*/

public class Q3 : UnityEngine.MonoBehaviour
{
    private CancellationTokenSource cts = new CancellationTokenSource();
    private SemaphoreSlim semaphore = new SemaphoreSlim(3, 3);
    private const int timeoutMs = 3000;
    public async void OnStartBtnClick()
    {
        try
        {
            var configFiles = await LoadConfig();

            cts.Token.ThrowIfCancellationRequested();

            foreach (var file in configFiles)
            {
                cts.Token.ThrowIfCancellationRequested();
                await semaphore.WaitAsync(timeoutMs, cts.Token);
                // 由于 Random.value 只能在主线程调用，所以不能使用 Parallel 或者 Task.Run 来并行执行，否则会切换线程
                _ = FileDownloadTask(file, cts.Token , () => semaphore.Release());
            }

            cts.Token.ThrowIfCancellationRequested();
            await InitSystem();
        }
        catch(OperationCanceledException)
        {
            Debug.LogError("APP QUIT!!");
        }
        catch (Exception ex)
        {
            Debug.LogError($"[OnStartBtnClick] error: {ex.Message}");
        }
    }

    async Task FileDownloadTask(string file, CancellationToken cancellationToken, Action onComplete)
    {
        const int retryLimit = 3;
        for (int i = 0; i < retryLimit; i++)
        {
            // 防止闭包问题
            int retryTime = i + 1;
            try
            {
                var loadFileTask = LoadFile(file);
                var completedTask = await Task.WhenAny(loadFileTask, Task.Delay(timeoutMs, cancellationToken));
                // 如果完成的任务是文件加载任务，则文件加载成功
                if (completedTask == loadFileTask)
                {
                    await loadFileTask;
                    Debug.Log($"[FileDownloadTask] {file} completed, after attempt {retryTime} times");
                    break;
                }
                else
                {
                    throw new Exception($"[FileDownloadTask] {file} timeout");
                }
            }
            // 抛到外面统一处理
            catch (OperationCanceledException)
            {
                throw;
            }
            catch (Exception ex)
            {
                Debug.LogError($"[FileDownloadTask] {file} error, attempt {retryTime} times: {ex.Message}");
            }
        }
        onComplete?.Invoke();
    }

    private void OnApplicationQuit()
    {
        cts.Cancel();
    }

    private void OnDestroy()
    {
        cts.Cancel();
    }

    #region 以下是辅助测试题而写的一些 mock 函数，请勿修改
    /// <summary>
    /// 加载配置文件
    /// </summary>
    /// <returns>文件列表</returns>
    public async Task<string[]> LoadConfig()
    {
        Debug.Log("load config start");
        await Task.Delay(1000);
        if (Random.value > 0.01f)
        {
            Debug.Log("load config success");
            string[] files = new string[100];
            for (int i = 0; i < 100; i++)
            {
                files[i] = $"file-{i}";
            }
            return files;
        }
        else
        {
            Debug.Log("load config failed");
            throw new System.Exception("Load config failed");
        }
    }

    /// <summary>
    /// 加载文件
    /// </summary>
    /// <param name="file">文件名</param>
    /// <returns></returns>
    public async Task LoadFile(string file)
    {
        Debug.Log($"load file start: {file}");
        await Task.Delay(Random.Range(1000, 5000));
        if (Random.value > 0.01f)
        {
            Debug.Log($"load file success: {file}");
        }
        else
        {
            Debug.Log($"load file failed: {file}");
            throw new System.Exception($"Load file failed: {file}");
        }
    }

    /// <summary>
    /// 初始化系统
    /// </summary>
    /// <returns></returns>
    public async Task InitSystem()
    {
        Debug.Log("init system start");
        await Task.Delay(1000);
        Debug.Log("init system success");
    }

#endregion
}
