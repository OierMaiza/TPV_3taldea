namespace TPV.Modeloak
{
    public class ApiResponse<T>
    {
        public string Status { get; set; } = string.Empty;
        public int Code { get; set; }
        public string Message { get; set; } = string.Empty;
        public string Type { get; set; } = string.Empty;
        public T? Data { get; set; }
        public List<T>? DataList { get; set; }
    }
}
