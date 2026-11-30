namespace TPV.Modeloak
{
    /// <summary>APIaren Responses/ApiResponse.cs-ren ispilua (JSONa camelCase-n dator).</summary>
    public class ApiResponse<T>
    {
        public string Status { get; set; } = string.Empty;
        public int Code { get; set; }
        public string Message { get; set; } = string.Empty;
        public string Type { get; set; } = string.Empty;
        public T? Data { get; set; }
        public List<T>? DataList { get; set; }
    }

    /// <summary>APIaren Responses/ApiError.cs-ren ispilua.</summary>
    public class ApiError
    {
        public string Status { get; set; } = string.Empty;
        public string Type { get; set; } = string.Empty;
        public int Code { get; set; }
        public string Message { get; set; } = string.Empty;
        public string? Detail { get; set; }
    }
}
