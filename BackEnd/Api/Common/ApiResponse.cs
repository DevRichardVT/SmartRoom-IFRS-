namespace Api.Common;

public sealed record ApiResponse(string Message);
public sealed record ApiResponse<T>(string Message, T Data);
