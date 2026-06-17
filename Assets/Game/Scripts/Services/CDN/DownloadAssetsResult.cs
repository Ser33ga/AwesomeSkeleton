public readonly struct DownloadAssetsResult
{
    public bool IsSuccess { get; }
    public bool IsRetryable { get; }
    public string FailedStage { get; }
    public string ErrorMessage { get; }
    public DownloadAssetsResult(
        bool isSuccess,
        bool isRetryable,
        string failedStage,
        string errorMessage)
    {
        IsSuccess = isSuccess;
        IsRetryable = isRetryable;
        FailedStage = failedStage;
        ErrorMessage = errorMessage;
    }
}