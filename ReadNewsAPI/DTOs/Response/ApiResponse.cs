namespace ReadNewsAPI.DTOs.Response;

public class ApiResponse<T>
{
    public bool Status { get; set; }       // Thành công hay không
    public required string Message { get; set; }       // Thông báo cho client
    public T? Data { get; set; }               // Dữ liệu trả về (nếu có)
    public List<string>? Errors { get; set; }  // Danh sách lỗi (nếu có)

    public static ApiResponse<T> Success(T data, string message = "")
    => new()
    {
        Status = true,
        Message = message,
        Data = data
    };


    public static ApiResponse<T> Fail(string message, List<string>? errors = null)
    => new()
    {
        Status = false,
        Message = message,
        Data = default!,
        Errors = errors
    };

}
